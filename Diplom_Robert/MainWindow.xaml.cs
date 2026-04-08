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
using System.Windows.Shapes;
using System.Data.Entity;
using System.Diagnostics;

namespace Diplom_Robert
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private diplom_m2Entities _context;
        private System.Windows.Threading.DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();
            _context = new diplom_m2Entities();
            LoadStatistics();
            LoadCurrentUser();  
            MainFrame.Navigate(new DevicesCatalogPage());

            _timer = new System.Windows.Threading.DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(30);
            _timer.Tick += (s, e) => LoadStatistics();
            _timer.Start();
        }

        private void LoadCurrentUser()
        {
            try
            {
                var user = _context.users
                    .Include(u => u.job_title)
                    .FirstOrDefault(u => u.id == HistoryService.CurrentUserId);

                if (user != null)
                {
                    UserNameText.Text = user.username;
                    UserJobText.Text = user.job_title != null
                        ? user.job_title.name_job_title
                        : "Должность не указана";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки пользователя: {ex.Message}");
            }
        }

        private async void LoadStatistics()
        {
            try
            {
                // Получаем все статусы из БД для правильной привязки
                var statuses = await _context.statys.ToDictionaryAsync(s => s.id, s => s.name_statys);

                // ID статусов (можно подставить актуальные из вашей БД)
                int inUseId = statuses.FirstOrDefault(x => x.Value == "В эксплуатации").Key;
                int inRepairId = statuses.FirstOrDefault(x => x.Value == "В ремонте").Key;
                int expiredId = statuses.FirstOrDefault(x => x.Value == "Просрочен").Key;
                int lostId = statuses.FirstOrDefault(x => x.Value == "Утеряно").Key;

                var total = await _context.devise.CountAsync();
                var active = await _context.devise.CountAsync(d => d.id_statys == inUseId);
                var attention = await _context.devise.CountAsync(d =>
                    d.id_statys == inRepairId ||
                    d.id_statys == expiredId ||
                    d.id_statys == lostId);

                // Плавное обновление чисел
                await AnimateNumberChange("TotalDevicesText", total);
                await AnimateNumberChange("ActiveDevicesText", active);
                await AnimateNumberChange("AttentionDevicesText", attention);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private async Task AnimateNumberChange(string elementName, int targetValue)
        {
            await Dispatcher.InvokeAsync(async () =>
            {
                var textBlock = FindName(elementName) as TextBlock;
                if (textBlock == null) return;

                int currentValue;
                if (!int.TryParse(textBlock.Text, out currentValue))
                    currentValue = 0;

                // Анимация изменения числа
                for (int i = 0; i <= 10; i++)
                {
                    int newValue = currentValue + (targetValue - currentValue) * i / 10;
                    textBlock.Text = newValue.ToString();
                    await Task.Delay(20);
                }
                textBlock.Text = targetValue.ToString();
            });
        }

        private void UpdateStatistics(int total, int active, int attention)
        {
            // Ищем TextBlock по имени
            var totalBlock = FindName("TotalDevicesText") as TextBlock;
            var activeBlock = FindName("ActiveDevicesText") as TextBlock;
            var attentionBlock = FindName("AttentionDevicesText") as TextBlock;

            if (totalBlock != null)
                totalBlock.Text = total.ToString();

            if (activeBlock != null)
                activeBlock.Text = active.ToString();

            if (attentionBlock != null)
                attentionBlock.Text = attention.ToString();
        }

        private void DeviceButtonClick(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DevicesCatalogPage());
        }

        private void ReportsButtonClick(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ReportsPage());
        }

        // Вызывайте этот метод когда нужно обновить статистику
        public void RefreshStatistics()
        {
            LoadStatistics();
        }

        private void ExitButtonClick(object sender, RoutedEventArgs e)
        {
            _timer?.Stop();
            _context?.Dispose();

            autorization autorization = new autorization();
            autorization.Show();
            this.Close();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            _timer?.Stop();
            _context?.Dispose();
        }

        private void HistoryButtonClick(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DeviceHistoryPage());
        }
    }
}