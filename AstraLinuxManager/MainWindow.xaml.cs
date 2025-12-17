using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace AstraLinuxManager
{
    public partial class MainWindow : Window
    {
        private List<Distribution> distributions = new List<Distribution>();
        private string dataFile = "astra_linux_db.txt";
        private string lastSelectedId = "";

        public MainWindow()
        {
            InitializeComponent();
            LoadDataFromFile();
            UpdateList();
            UpdateStatistics();
            InitializeTimer();
        }

        private void InitializeTimer()
        {
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => TxtDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            timer.Start();
        }

        
        private void LoadDataFromFile()
        {
            distributions.Clear();

            if (File.Exists(dataFile))
            {
                try
                {
                    var lines = File.ReadAllLines(dataFile);
                    foreach (var line in lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            distributions.Add(Distribution.FromFileString(line));
                        }
                    }
                    UpdateStatus($"Загружено {distributions.Count} дистрибутивов из файла");
                }
                catch (Exception ex)
                {
                    UpdateStatus($"Ошибка загрузки: {ex.Message}");
                    LoadSampleData();
                }
            }
            else
            {
                LoadSampleData();
            }
        }

        private void LoadSampleData()
        {
            
            distributions.Add(new Distribution
            {
                Name = "Астра Linux Common Edition",
                Version = "1.7",
                Codename = "Смоленск",
                Status = "Стабильный",
                PackageCount = 2450
            });

            distributions.Add(new Distribution
            {
                Name = "Астра Linux Special Edition",
                Version = "2.1",
                Codename = "Орел",
                Status = "Стабильный",
                PackageCount = 3120
            });

            distributions.Add(new Distribution
            {
                Name = "Астра Linux SMOL",
                Version = "3.0",
                Codename = "Брянск",
                Status = "В разработке",
                PackageCount = 1890
            });

            SaveDataToFile(); 
        }

        
        private void SaveDataToFile()
        {
            try
            {
                var lines = new List<string>();
                foreach (var dist in distributions)
                {
                    lines.Add(dist.ToFileString());
                }
                File.WriteAllLines(dataFile, lines);
                UpdateStatus($"Сохранено {distributions.Count} дистрибутивов в файл");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void UpdateList()
        {
            
            var selected = DistributionsGrid.SelectedItem as Distribution;
            if (selected != null)
            {
                lastSelectedId = selected.Id;
            }

            string searchText = SearchBox?.Text?.ToLower() ?? "";
            string filterStatus = (FilterCombo?.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Все";

            var filtered = distributions.Where(d =>
                (string.IsNullOrEmpty(searchText) ||
                 d.Name.ToLower().Contains(searchText) ||
                 d.Codename.ToLower().Contains(searchText) ||
                 d.Version.ToLower().Contains(searchText)) &&
                (filterStatus == "Все" || d.Status == filterStatus)
            ).ToList();

            DistributionsGrid.ItemsSource = filtered;

            
            if (!string.IsNullOrEmpty(lastSelectedId))
            {
                for (int i = 0; i < filtered.Count; i++)
                {
                    if (filtered[i].Id == lastSelectedId)
                    {
                        DistributionsGrid.SelectedIndex = i;
                        LoadToForm(filtered[i]);
                        break;
                    }
                }
            }

            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            var items = DistributionsGrid.ItemsSource as IEnumerable<Distribution>;
            if (items != null)
            {
                var list = items.ToList();
                TxtTotalCount.Text = $"Всего: {list.Count}";
                TxtPackageTotal.Text = $"Пакетов: {list.Sum(d => d.PackageCount)}";
            }
        }

        private void ClearForm()
        {
            TxtIdInfo.Text = "";
            TxtNameInfo.Text = "";
            TxtVersionInfo.Text = "";
            TxtCodenameInfo.Text = "";
            TxtPackageCountInfo.Text = "";
            CmbStatusInfo.SelectedIndex = 0;
        }

        private void LoadToForm(Distribution dist)
        {
            TxtIdInfo.Text = dist.Id;
            TxtNameInfo.Text = dist.Name;
            TxtVersionInfo.Text = dist.Version;
            TxtCodenameInfo.Text = dist.Codename;
            TxtPackageCountInfo.Text = dist.PackageCount.ToString();

            foreach (ComboBoxItem item in CmbStatusInfo.Items)
            {
                if (item.Content.ToString() == dist.Status)
                {
                    CmbStatusInfo.SelectedItem = item;
                    break;
                }
            }
        }

        private void UpdateStatus(string message)
        {
            TxtStatus.Text = message;
        }

        

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateList();
        }

        private void FilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateList();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            FilterCombo.SelectedIndex = 0;
            UpdateList();
        }

        private void DistributionsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = DistributionsGrid.SelectedItem as Distribution;
            if (selected != null)
            {
                lastSelectedId = selected.Id;
                LoadToForm(selected);
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new InputDialog();
            if (dialog.ShowDialog() == true)
            {
                var newDist = new Distribution
                {
                    Name = dialog.ResultName,
                    Version = dialog.ResultVersion,
                    Codename = dialog.ResultCodename,
                    Status = "В разработке",
                    PackageCount = 1000
                };

                distributions.Add(newDist);
                SaveDataToFile(); 

                lastSelectedId = newDist.Id;
                UpdateList();
                ClearForm();
                UpdateStatus("Добавлен новый дистрибутив");
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = DistributionsGrid.SelectedItem as Distribution;
            if (selected != null)
            {
                string currentId = selected.Id;

                selected.Name = TxtNameInfo.Text;
                selected.Version = TxtVersionInfo.Text;
                selected.Codename = TxtCodenameInfo.Text;
                selected.Status = (CmbStatusInfo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "В разработке";
                selected.PackageCount = int.TryParse(TxtPackageCountInfo.Text, out int count) ? count : 0;

                SaveDataToFile(); 

                lastSelectedId = currentId;
                UpdateList();
                UpdateStatus("Изменения сохранены в файл");
            }
            else
            {
                UpdateStatus("Выберите дистрибутив для редактирования");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = DistributionsGrid.SelectedItem as Distribution;
            if (selected != null)
            {
                var result = MessageBox.Show(
                    $"Удалить дистрибутив '{selected.Name}'?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    distributions.Remove(selected);
                    SaveDataToFile(); 

                    lastSelectedId = "";
                    UpdateList();
                    ClearForm();
                    UpdateStatus("Дистрибутив удален из файла");
                }
            }
            else
            {
                UpdateStatus("Выберите дистрибутив для удаления");
            }
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            var rnd = new Random();
            var cities = new[] { "Москва", "Санкт-Петербург", "Казань", "Новосибирск", "Екатеринбург" };
            var versions = new[] { "1.0", "1.5", "2.0", "2.5", "3.0" };
            var statuses = new[] { "Стабильный", "В разработке", "Бета" };

            var newDist = new Distribution
            {
                Name = $"Астра Linux {cities[rnd.Next(cities.Length)]} Edition",
                Version = versions[rnd.Next(versions.Length)],
                Codename = cities[rnd.Next(cities.Length)],
                Status = statuses[rnd.Next(statuses.Length)],
                PackageCount = rnd.Next(800, 3500)
            };

            distributions.Add(newDist);
            SaveDataToFile(); 

            lastSelectedId = newDist.Id;
            UpdateList();
            UpdateStatus("Сгенерирован и сохранен тестовый дистрибутив");
        }
    }
}