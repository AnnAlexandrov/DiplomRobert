using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.Entity;
using Microsoft.Win32;
using System.IO;
using System.Diagnostics;

namespace Diplom_Robert
{
    public partial class ReportsPage : Page
    {
        private diplom_m2Entities _context;

        public ReportsPage()
        {
            InitializeComponent();
            _context = new diplom_m2Entities();

            // Добавляем обработчик ПОСЛЕ InitializeComponent
            ReportComboBox.SelectionChanged += ReportComboBox_SelectionChanged;

            LoadDefaultReport();
        }

        private async void LoadDefaultReport()
        {
            ReportComboBox.SelectedIndex = 0;
            await GenerateReport(0);
        }

        private async void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            int selectedIndex = ReportComboBox.SelectedIndex;
            await GenerateReport(selectedIndex);
        }

        private async Task GenerateReport(int reportType)
        {
            try
            {
                switch (reportType)
                {
                    case 0: // Реестр устройств
                        await LoadDeviceRegistry();
                        ReportTitle.Text = "Реестр устройств";
                        break;
                    case 1: // По типам устройств
                        await LoadTypeStatistics();
                        ReportTitle.Text = "Статистика по типам устройств";
                        break;
                    case 2: // По статусам
                        await LoadStatusStatistics();
                        ReportTitle.Text = "Статистика по статусам устройств";
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования отчета: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadDeviceRegistry()
        {
            var devices = await (from d in _context.devise
                                 join t in _context.type_devise on d.id_type_devise equals t.id
                                 join s in _context.statys on d.id_statys equals s.id into statysJoin
                                 from s in statysJoin.DefaultIfEmpty()
                                 join l in _context.location_devise on d.id_location equals l.id into locationJoin
                                 from l in locationJoin.DefaultIfEmpty()
                                 join u in _context.users on d.id_responsible equals u.id into usersJoin
                                 from u in usersJoin.DefaultIfEmpty()
                                 orderby d.invent_number
                                 select new DeviceRegistryViewModel
                                 {
                                     InventoryNumber = d.invent_number,
                                     DeviceName = t.name_type,
                                     DeviceType = t.name_type,
                                     SerialNumber = d.serial_number,
                                     Status = s != null ? s.name_statys : "Не указан",
                                     Location = l != null ? l.name_location : "Не указано",
                                     Responsible = u != null ? u.username : "Не назначен"
                                 })
                                 .ToListAsync();

            ReportGrid.ItemsSource = devices;
            ConfigureDeviceRegistryColumns();
        }

        private async Task LoadTypeStatistics()
        {
            var typeStats = await _context.type_devise
                .Select(t => new
                {
                    Type = t,
                    Total = t.devise.Count(),
                    InUse = t.devise.Count(d => d.id_statys == 1),
                    InRepair = t.devise.Count(d => d.id_statys == 3),
                    InStock = t.devise.Count(d => d.id_statys == 2)
                })
                .ToListAsync();

            int totalAll = typeStats.Sum(t => t.Total);

            var statistics = typeStats.Select(t => new TypeStatisticViewModel
            {
                DeviceType = t.Type.name_type,
                Count = t.Total,
                InUse = t.InUse,
                InRepair = t.InRepair,
                InStock = t.InStock,
                Percentage = totalAll > 0 ? Math.Round((double)t.Total / totalAll * 100, 2) : 0
            })
            .OrderByDescending(t => t.Count)
            .ToList();

            ReportGrid.ItemsSource = statistics;
            ConfigureTypeStatisticsColumns();
        }

        private async Task LoadStatusStatistics()
        {
            var statusStats = await _context.statys
                .Select(s => new
                {
                    Status = s,
                    Count = s.devise.Count()
                })
                .Where(s => s.Count > 0)
                .ToListAsync();

            int totalAll = statusStats.Sum(s => s.Count);

            var statistics = statusStats.Select(s => new StatusStatisticViewModel
            {
                Status = s.Status.name_statys,
                Count = s.Count,
                Percentage = totalAll > 0 ? Math.Round((double)s.Count / totalAll * 100, 2) : 0,
                Color = GetStatusColor(s.Status.name_statys)
            })
            .OrderByDescending(s => s.Count)
            .ToList();

            ReportGrid.ItemsSource = statistics;
            ConfigureStatusStatisticsColumns();
        }

        private string GetStatusColor(string status)
        {
            switch (status)
            {
                case "В эксплуатации": return "Green";
                case "На складе": return "Blue";
                case "В ремонте": return "Orange";
                case "Списано": return "Red";
                case "Резерв": return "Purple";
                case "Просрочен": return "DarkRed";
                case "Утеряно": return "Red";
                case "Ожидает активации": return "Gray";
                case "На проверке": return "Gold";
                case "Передано в другой отдел": return "Brown";
                default: return "Black";
            }
        }

        private void ConfigureDeviceRegistryColumns()
        {
            ReportGrid.AutoGenerateColumns = false;
            ReportGrid.Columns.Clear();

            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "Инв. номер", Binding = new Binding("InventoryNumber"), Width = 120 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "Наименование", Binding = new Binding("DeviceName"), Width = 200 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "Тип", Binding = new Binding("DeviceType"), Width = 150 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "Серийный номер", Binding = new Binding("SerialNumber"), Width = 150 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "Статус", Binding = new Binding("Status"), Width = 120 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "Местонахождение", Binding = new Binding("Location"), Width = 200 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "Ответственный", Binding = new Binding("Responsible"), Width = 180 });
        }

        private void ConfigureTypeStatisticsColumns()
        {
            ReportGrid.AutoGenerateColumns = false;
            ReportGrid.Columns.Clear();

            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "Тип устройства", Binding = new Binding("DeviceType"), Width = 200 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "Всего", Binding = new Binding("Count"), Width = 100 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "В эксплуатации", Binding = new Binding("InUse"), Width = 120 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "В ремонте", Binding = new Binding("InRepair"), Width = 100 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "На складе", Binding = new Binding("InStock"), Width = 100 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "% от общего", Binding = new Binding("Percentage") { StringFormat = "{0:F2}%" }, Width = 100 });
        }

        private void ConfigureStatusStatisticsColumns()
        {
            ReportGrid.AutoGenerateColumns = false;
            ReportGrid.Columns.Clear();

            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "Статус", Binding = new Binding("Status"), Width = 150 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "Количество", Binding = new Binding("Count"), Width = 120 });
            ReportGrid.Columns.Add(new DataGridTextColumn { Header = "Процент", Binding = new Binding("Percentage") { StringFormat = "{0:F2}%" }, Width = 120 });

            var templateColumn = new DataGridTemplateColumn
            {
                Header = "Распределение",
                Width = 200,
                CellTemplate = CreateProgressBarTemplate()
            };
            ReportGrid.Columns.Add(templateColumn);
        }

        private DataTemplate CreateProgressBarTemplate()
        {
            var factory = new FrameworkElementFactory(typeof(ProgressBar));
            factory.SetValue(ProgressBar.MinimumProperty, 0.0);
            factory.SetValue(ProgressBar.MaximumProperty, 100.0);
            factory.SetBinding(ProgressBar.ValueProperty, new Binding("Percentage"));
            factory.SetValue(ProgressBar.HeightProperty, 20.0);
            factory.SetValue(ProgressBar.ForegroundProperty, new Binding("Color") { Converter = new StringToBrushConverter() });
            factory.SetValue(ProgressBar.MarginProperty, new Thickness(5, 0, 5, 0));

            return new DataTemplate { VisualTree = factory };
        }

        private async void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            if (ReportGrid.ItemsSource == null)
            {
                MessageBox.Show("Сначала сформируйте отчет", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialog.DefaultExt = "csv";
            saveFileDialog.FileName = $"Отчет_{DateTime.Now:yyyyMMdd_HHmmss}";

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    await ExportToCsv(saveFileDialog.FileName);
                    MessageBox.Show($"Отчет успешно экспортирован!\n\nФайл сохранен:\n{saveFileDialog.FileName}",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task ExportToCsv(string fileName)
        {
            var items = ReportGrid.ItemsSource as System.Collections.IEnumerable;
            if (items == null) return;

            using (StreamWriter sw = new StreamWriter(fileName, false, Encoding.UTF8))
            {
                var headers = ReportGrid.Columns
                    .Where(c => c.Visibility == Visibility.Visible)
                    .Select(c => c.Header.ToString())
                    .ToArray();

                await sw.WriteLineAsync(string.Join(";", headers));

                foreach (var item in items)
                {
                    var row = new List<string>();
                    foreach (var column in ReportGrid.Columns)
                    {
                        if (column.Visibility == Visibility.Visible)
                        {
                            var binding = (column as DataGridTextColumn)?.Binding as Binding;
                            if (binding != null)
                            {
                                var value = item.GetType().GetProperty(binding.Path.Path)?.GetValue(item);
                                row.Add(value?.ToString()?.Replace(";", ",") ?? "");
                            }
                        }
                    }
                    await sw.WriteLineAsync(string.Join(";", row));
                }
            }
        }

        private void ReportComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Проверяем, что ReportGrid уже инициализирован
            if (ReportGrid != null)
            {
                ReportGrid.ItemsSource = null;
            }
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            _context?.Dispose();
        }
    }

    public class StringToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string colorName = value as string;
            switch (colorName)
            {
                case "Green": return new SolidColorBrush(Colors.Green);
                case "Blue": return new SolidColorBrush(Colors.Blue);
                case "Orange": return new SolidColorBrush(Colors.Orange);
                case "Red": return new SolidColorBrush(Colors.Red);
                case "Purple": return new SolidColorBrush(Colors.Purple);
                case "DarkRed": return new SolidColorBrush(Colors.DarkRed);
                case "Gray": return new SolidColorBrush(Colors.Gray);
                case "Gold": return new SolidColorBrush(Colors.Gold);
                case "Brown": return new SolidColorBrush(Colors.Brown);
                default: return new SolidColorBrush(Colors.Gray);
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}