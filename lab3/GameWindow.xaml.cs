using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace EnemyEditor
{
    public partial class GameWindow : Window
    {
        private const double TickSeconds = 0.05;

        private readonly CGame game;
        private readonly CBonusController bonuses;
        private readonly List<EnemyIcon> icons;
        private readonly DispatcherTimer timer;
        private string? shownIconName;

        public GameWindow(CEnemyTemplateList templates, List<EnemyIcon> icons)
        {
            InitializeComponent();
            this.icons = icons ?? new List<EnemyIcon>();
            game = new CGame(templates.GetEnemies());
            bonuses = new CBonusController(game, BonusScene, LogListBox);

            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(TickSeconds) };
            timer.Tick += Timer_Tick;
            timer.Start();
            Closed += (s, e) => timer.Stop();

            UpdateUI();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            game.Update(TickSeconds);
            bonuses.Update(TickSeconds);
            UpdateUI();
        }

        private void UpdateUI()
        {
            CPlayer player = game.Player;
            GoldText.Text = player.Gold.ToString();
            DamageText.Text = game.CurrentDamage.ToString();
            CooldownValueText.Text = (player.AttackCooldown * game.CooldownMultiplier).ToString("F2") + " с";
            KilledText.Text = game.EnemiesKilled.ToString();
            CooldownBar.Value = player.CooldownProgress;

            UpgradeButton.Content = "Улучшить урон (" + player.UpgradeCost + " з.)";
            UpgradeCooldownButton.Content = player.IsCooldownMaxed
                ? "Перезарядка максимальна"
                : "Улучшить перезарядку (" + player.CooldownUpgradeCost + " з.)";

            BonusesText.Text = game.ActiveBonuses.Count == 0
                ? "нет"
                : string.Join("\n", game.ActiveBonuses.Select(b => $"{b.Name}: {b.TimeLeft:F1} с"));

            if (game.CurrentEnemy == null)
            {
                EnemyNameText.Text = "Нет противников";
                EnemyHealthText.Text = "";
                EnemyGoldText.Text = "";
                EnemyHealthBar.Value = 0;
                EnemyIconImage.Source = null;
                return;
            }

            EnemyNameText.Text = game.CurrentEnemy.Name;
            EnemyHealthText.Text = "HP: " + game.EnemyHealth + " / " + game.EnemyMaxHealth;
            EnemyGoldText.Text = "Награда: " + game.EnemyGold + " з.";
            EnemyHealthBar.Value = game.EnemyHealth.ToDouble() / game.EnemyMaxHealth.ToDouble();

            if (shownIconName != game.CurrentEnemy.IconName)
            {
                shownIconName = game.CurrentEnemy.IconName;
                var icon = icons.FirstOrDefault(i => i.Name == shownIconName);
                EnemyIconImage.Source = icon != null ? new BitmapImage(new Uri(icon.ImagePath)) : null;
            }
        }

        private void TryHit()
        {
            if (!game.Hit() && game.CurrentEnemy != null)
                LogListBox.Items.Insert(0, $"перезарядка: ещё {game.Player.CooldownLeft:F2} с");
            UpdateUI();
        }

        private void HitButton_Click(object sender, RoutedEventArgs e) => TryHit();

        private void EnemyIconImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) => TryHit();

        private void BonusScene_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (bonuses.MouseClick(e.GetPosition(BonusScene)))
            {
                e.Handled = true;
                UpdateUI();
            }
        }

        private void UpgradeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!game.TryUpgrade())
                MessageBox.Show("Недостаточно золота для улучшения урона.");
            UpdateUI();
        }

        private void UpgradeCooldownButton_Click(object sender, RoutedEventArgs e)
        {
            if (game.Player.IsCooldownMaxed)
                MessageBox.Show("Перезарядка уже минимальная.");
            else if (!game.TryUpgradeCooldown())
                MessageBox.Show("Недостаточно золота для улучшения перезарядки.");
            UpdateUI();
        }
    }
}
