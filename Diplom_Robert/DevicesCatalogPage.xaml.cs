using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Data.Entity;
using System.ComponentModel;

namespace Diplom_Robert
{
    public partial class DevicesCatalogPage : Page
    {
        private diplom_m2Entities _context;
        private CollectionViewSource _viewSource;

        public DevicesCatalogPage()
        {
            InitializeComponent();
            _context = new diplom_m2Entities();
            LoadDevices();
        }

        private async void LoadDevices()
        {
            try
            {
                var query = from d in _context.devise
                            join t in _context.type_devise on d.id_type_devise equals t.id
                            join s in _context.statys on d.id_statys equals s.id into statysJoin
                            from s in statysJoin.DefaultIfEmpty()
                            join l in _context.location_devise on d.id_location equals l.id into locationJoin
                            from l in locationJoin.DefaultIfEmpty()
                            join u in _context.users on d.id_responsible equals u.id into usersJoin
                            from u in usersJoin.DefaultIfEmpty()
                            select new DeviceViewModel
                            {
                                Id = d.id,
                                InventoryNumber = d.invent_number,
                                Name = t.name_type,
                                DeviceType = t.name_type,
                                SerialNumber = d.serial_number,
                                Status = s != null ? s.name_statys : "Не указан",
                                Location = l != null ? l.name_location : "Не указано",
                                Responsible = u != null ? u.username : "Не назначен"
                            };

                var devices = await query.ToListAsync();

                _viewSource = new CollectionViewSource { Source = devices };
                _viewSource.Filter += DevicesFilter;
                DevicesGrid.ItemsSource = _viewSource.View;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DevicesFilter(object sender, FilterEventArgs e)
        {
            if (e.Item is DeviceViewModel device && SearchBox != null)
            {
                if (string.IsNullOrWhiteSpace(SearchBox.Text))
                {
                    e.Accepted = true;
                }
                else
                {
                    string searchText = SearchBox.Text.ToLower();
                    e.Accepted = (device.InventoryNumber?.ToLower().Contains(searchText) ?? false) ||
                    (device.DeviceType?.ToLower().Contains(searchText) ?? false) ||
                    (device.SerialNumber?.ToLower().Contains(searchText) ?? false) ||
                    (device.Status?.ToLower().Contains(searchText) ?? false) ||
                    (device.Location?.ToLower().Contains(searchText) ?? false) ||
                    (device.Responsible?.ToLower().Contains(searchText) ?? false);
                }
            }
            else
            {
                e.Accepted = true;
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _viewSource?.View?.Refresh();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!HistoryService.CanAdd)
            {
                MessageBox.Show("У вас нет прав для добавления устройств.", "Доступ запрещён",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var window = new DeviceEditWindow();
            window.Owner = Window.GetWindow(this);
            if (window.ShowDialog() == true)
                LoadDevices();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (DevicesGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите устройство для редактирования.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!HistoryService.CanEdit)
            {
                MessageBox.Show("У вас нет прав для редактирования устройств.", "Доступ запрещён",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DevicesGrid.SelectedItem is DeviceViewModel selectedDevice)
            {
                var window = new DeviceEditWindow(selectedDevice.Id);
                window.Owner = Window.GetWindow(this);
                if (window.ShowDialog() == true)
                    LoadDevices();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (DevicesGrid.SelectedItem is DeviceViewModel selectedDevice)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить устройство \"{selectedDevice.InventoryNumber}\"?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var device = _context.devise.FirstOrDefault(d => d.id == selectedDevice.Id);
                        if (device != null)
                        {
                            // Запоминаем состояние ДО удаления
                            string oldValues = HistoryService.FormatDeviceValues(device, _context);

                            _context.devise.Remove(device);
                            _context.SaveChanges();

                            // Логируем удаление
                            HistoryService.Log(_context, selectedDevice.Id,
                                "Удаление", oldValues: oldValues);

                            LoadDevices();
                            MessageBox.Show("Устройство успешно удалено.", "Информация",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите устройство для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            _context?.Dispose();
        }
    }
}