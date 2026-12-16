using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace EnemyEditor
{
    public partial class MainWindow : Window
    {
        private const int IconListSize = 64;

        private readonly List<EnemyIcon> enemyIcons = new List<EnemyIcon>();

        private readonly CEnemyTemplateList enemyTemplates = new CEnemyTemplateList();

        private string? selectedIconName = null;

        public MainWindow()
        {
            InitializeComponent();
            LoadDemoData();
        }

        private void LoadDemoData()
        {
            string iconsDir = Path.Combine(AppContext.BaseDirectory, "icons");
            if (Directory.Exists(iconsDir))
            {
                LoadIconsFromFolder(iconsDir);
                ShowIconsInListBox();
            }

            string demoJson = Path.Combine(AppContext.BaseDirectory, "enemies.json");
            if (File.Exists(demoJson))
            {
                try
                {
                    enemyTemplates.LoadFromJson(demoJson);
                    RefreshEnemiesList();
                }
                catch (Exception)
                {

                }
            }
        }

        private void LoadFolderButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "Выберите папку с иконками противников (.png)"
            };

            if (dialog.ShowDialog() == true)
            {
                LoadIconsFromFolder(dialog.FolderName);
                ShowIconsInListBox();
            }
        }

        public void LoadIconsFromFolder(string path)
        {
            enemyIcons.Clear();

            string[] files = Directory.GetFiles(path, "*.png");

            foreach (string file in files)
            {
                enemyIcons.Add(new EnemyIcon
                {
                    Name = Path.GetFileName(file),
                    ImagePath = file
                });
            }
        }

        private void ShowIconsInListBox()
        {
            IconsListBox.Items.Clear();

            foreach (EnemyIcon icon in enemyIcons)
            {
                var panel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(4),
                    Tag = icon
                };

                var image = new Image
                {
                    Source = new BitmapImage(new Uri(icon.ImagePath)),
                    Width = IconListSize,
                    Height = IconListSize,
                    Stretch = Stretch.Uniform
                };

                var label = new TextBlock
                {
                    Text = icon.Name,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(10, 0, 0, 0)
                };

                panel.Children.Add(image);
                panel.Children.Add(label);

                IconsListBox.Items.Add(panel);
            }
        }

        private void IconsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IconsListBox.SelectedItem is StackPanel panel && panel.Tag is EnemyIcon icon)
            {
                MainEnemyIcon.Source = new BitmapImage(new Uri(icon.ImagePath));
                selectedIconName = icon.Name;
                IconNameBox.Text = selectedIconName;
                Title = "Редактор противников - выбрана: " + selectedIconName;
            }
        }

        private bool TryReadForm(out int baseLife, out double lifeModifier, out int baseGold,
            out double goldModifier, out double spawnChance)
        {
            lifeModifier = goldModifier = spawnChance = 0;
            baseGold = 0;

            if (!int.TryParse(BaseLifeBox.Text, out baseLife))
            {
                MessageBox.Show("BaseLife - целое число.");
                return false;
            }
            if (!TryParseDouble(LifeModifierBox.Text, out lifeModifier))
            {
                MessageBox.Show("LifeModifier - число (например, 1.0).");
                return false;
            }
            if (!int.TryParse(BaseGoldBox.Text, out baseGold))
            {
                MessageBox.Show("BaseGold - целое число.");
                return false;
            }
            if (!TryParseDouble(GoldModifierBox.Text, out goldModifier))
            {
                MessageBox.Show("GoldModifier - число (например, 1.0).");
                return false;
            }
            if (!TryParseDouble(SpawnChanceBox.Text, out spawnChance))
            {
                MessageBox.Show("SpawnChance - число (например, 0.5).");
                return false;
            }
            return true;
        }

        private static bool TryParseDouble(string text, out double value)
        {
            return double.TryParse(text.Replace(',', '.'), NumberStyles.Float,
                CultureInfo.InvariantCulture, out value);
        }

        private void AddEnemyButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите имя противника.");
                return;
            }

            if (string.IsNullOrWhiteSpace(selectedIconName))
            {
                MessageBox.Show("Выберите иконку в списке слева.");
                return;
            }

            if (enemyTemplates.GetEnemyByName(NameBox.Text.Trim()) != null)
            {
                MessageBox.Show("Противник с таким именем уже существует.");
                return;
            }

            if (!TryReadForm(out int baseLife, out double lifeModifier, out int baseGold,
                    out double goldModifier, out double spawnChance))
                return;

            try
            {
                enemyTemplates.AddEnemy(
                    NameBox.Text, selectedIconName,
                    baseLife, lifeModifier,
                    baseGold, goldModifier,
                    spawnChance);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            RefreshEnemiesList();
            NameBox.Text = "";
        }

        private void DeleteEnemyButton_Click(object sender, RoutedEventArgs e)
        {
            if (EnemiesListBox.SelectedItem is CEnemyTemplate selected)
            {
                enemyTemplates.DeleteEnemyByName(selected.Name);
                RefreshEnemiesList();
            }
            else
            {
                MessageBox.Show("Выберите противника в списке.");
            }
        }

        private void RefreshEnemiesList()
        {
            EnemiesListBox.ItemsSource = null;
            EnemiesListBox.ItemsSource = enemyTemplates.GetEnemies();
        }

        private void SaveJsonButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Title = "Сохранить список противников",
                Filter = "JSON файлы (*.json)|*.json",
                DefaultExt = ".json",
                FileName = "enemies"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    enemyTemplates.SaveToJson(dialog.FileName);
                    MessageBox.Show("Сохранено: " + dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
                }
            }
        }

        private void LoadJsonButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Загрузить список противников",
                Filter = "JSON файлы (*.json)|*.json",
                DefaultExt = ".json"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    enemyTemplates.LoadFromJson(dialog.FileName);
                    RefreshEnemiesList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки JSON: " + ex.Message);
                }
            }
        }

        private void EnemiesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EnemiesListBox.SelectedItem is CEnemyTemplate selected)
            {
                NameBox.Text = selected.Name;
                IconNameBox.Text = selected.IconName;
                BaseLifeBox.Text = selected.BaseLife.ToString();
                LifeModifierBox.Text = selected.LifeModifier.ToString(CultureInfo.InvariantCulture);
                BaseGoldBox.Text = selected.BaseGold.ToString();
                GoldModifierBox.Text = selected.GoldModifier.ToString(CultureInfo.InvariantCulture);
                SpawnChanceBox.Text = selected.SpawnChance.ToString(CultureInfo.InvariantCulture);

                selectedIconName = selected.IconName;

                var icon = enemyIcons.FirstOrDefault(i => i.Name == selected.IconName);
                MainEnemyIcon.Source = icon != null ? new BitmapImage(new Uri(icon.ImagePath)) : null;
            }
        }

        private void SaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(EnemiesListBox.SelectedItem is CEnemyTemplate selected))
            {
                MessageBox.Show("Выберите противника в списке.");
                return;
            }

            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите имя противника.");
                return;
            }

            var existing = enemyTemplates.GetEnemyByName(NameBox.Text.Trim());
            if (existing != null && existing != selected)
            {
                MessageBox.Show("Противник с таким именем уже существует.");
                return;
            }

            if (!TryReadForm(out int baseLife, out double lifeModifier, out int baseGold,
                    out double goldModifier, out double spawnChance))
                return;

            try
            {
                var updated = new CEnemyTemplate(NameBox.Text, selectedIconName ?? selected.IconName,
                    baseLife, lifeModifier, baseGold, goldModifier, spawnChance);
                enemyTemplates.ReplaceEnemy(selected, updated);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            RefreshEnemiesList();
        }

        private void StartGameButton_Click(object sender, RoutedEventArgs e)
        {
            if (enemyTemplates.Count == 0)
            {
                MessageBox.Show("Сначала добавьте или загрузите противников.");
                return;
            }

            var window = new GameWindow(enemyTemplates, enemyIcons) { Owner = this };
            window.ShowDialog();
        }
    }
}
