using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Data.Entity;

namespace Diplom_Robert
{
    public partial class DeviceHistoryPage : Page
    {
        private diplom_m2Entities _context;
        private CollectionViewSource _viewSource;

        public DeviceHistoryPage()
        {
            InitializeComponent();
            _context = new diplom_m2Entities();
            LoadHistory();
        }

        private async void LoadHistory()
        {
            var history = await (from h in _context.device_history
                                 join u in _context.users on h.id_user equals u.id
                                 orderby h.action_date descending
                                 select new DeviceHistoryViewModel
                                 {
                                     ActionDate = h.action_date,
                                     ActionType = h.action_type,
                                     UserName = u.username,
                                     OldValues = h.old_values,
                                     NewValues = h.new_values
                                 }).ToListAsync();

            _viewSource = new CollectionViewSource { Source = history };
            _viewSource.Filter += HistoryFilter;
            HistoryGrid.ItemsSource = _viewSource.View;
        }

        private void HistoryFilter(object sender, FilterEventArgs e)
        {
            if (e.Item is DeviceHistoryViewModel item)
            {
                // Фильтр по типу действия
                var selectedFilter = (FilterCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();
                bool passesTypeFilter = selectedFilter == "Все" || item.ActionType == selectedFilter;

                // Фильтр по пользователю
                string search = SearchBox.Text?.ToLower() ?? "";
                bool passesSearch = string.IsNullOrWhiteSpace(search) ||
                                    (item.UserName?.ToLower().Contains(search) ?? false);

                e.Accepted = passesTypeFilter && passesSearch;
            }
        }

        private void FilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _viewSource?.View?.Refresh();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _viewSource?.View?.Refresh();
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            _context?.Dispose();
        }
    }

    public class DeviceHistoryViewModel
    {
        public DateTime ActionDate { get; set; }
        public string ActionType { get; set; }
        public string UserName { get; set; }
        public string OldValues { get; set; }
        public string NewValues { get; set; }
    }
}