using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace EnemyEditor
{
    public partial class GameWindow : Window
    {
        private readonly CGame game;
        private readonly List<EnemyIcon> icons;

        public GameWindow(CEnemyTemplateList templates, List<EnemyIcon> icons)
        {
            InitializeComponent();
            this.icons = icons ?? new List<EnemyIcon>();
            game = new CGame(templates.GetEnemies());
            UpdateUI();
        }

        private void UpdateUI()
        {
            GoldText.Text = game.Player.Gold.ToString();
            DamageText.Text = game.Player.Damage.ToString();
            LevelText.Text = game.Player.UpgradeLevel.ToString();
            KilledText.Text = game.EnemiesKilled.ToString();
            UpgradeButton.Content = "Улучшить урон (" + game.Player.UpgradeCost + " з.)";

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

            var icon = icons.FirstOrDefault(i => i.Name == game.CurrentEnemy.IconName);
            EnemyIconImage.Source = icon != null ? new BitmapImage(new Uri(icon.ImagePath)) : null;
        }

        private void HitButton_Click(object sender, RoutedEventArgs e)
        {
            game.Hit();
            UpdateUI();
        }

        private void EnemyIconImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            game.Hit();
            UpdateUI();
        }

        private void UpgradeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!game.TryUpgrade())
                MessageBox.Show("Недостаточно золота для улучшения.");
            UpdateUI();
        }
    }
}
