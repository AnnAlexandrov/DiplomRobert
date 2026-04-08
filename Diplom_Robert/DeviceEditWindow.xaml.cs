using System;
using System.Linq;
using System.Windows;

namespace Diplom_Robert
{
    public partial class DeviceEditWindow : Window
    {
        private diplom_m2Entities _context;
        private devise _device;
        private bool _isNewDevice;

        // Конструктор для добавления нового устройства
        public DeviceEditWindow()
        {
            InitializeComponent();
            _context = new diplom_m2Entities();
            _isNewDevice = true;
            TitleBlock.Text = "Новое устройство";
            Title = "Добавление устройства";
            _device = new devise();
            LoadComboBoxes();
        }

        // Конструктор для редактирования существующего
        public DeviceEditWindow(int deviceId)
        {
            InitializeComponent();
            _context = new diplom_m2Entities();
            _isNewDevice = false;
            LoadComboBoxes();
            LoadDevice(deviceId);
        }

        private void LoadComboBoxes()
        {
            cmbType.ItemsSource = _context.type_devise.ToList();
            cmbStatus.ItemsSource = _context.statys.ToList();
            cmbLocation.ItemsSource = _context.location_devise.ToList();
            cmbResponsible.ItemsSource = _context.users.ToList();
        }

        private void LoadDevice(int deviceId)
        {
            _device = _context.devise.FirstOrDefault(d => d.id == deviceId);

            if (_device == null)
            {
                MessageBox.Show("Устройство не найдено.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            txtInventoryNumber.Text = _device.invent_number;
            txtSerialNumber.Text = _device.serial_number;
            cmbType.SelectedValue = _device.id_type_devise;
            cmbStatus.SelectedValue = _device.id_statys;
            cmbLocation.SelectedValue = _device.id_location;
            cmbResponsible.SelectedValue = _device.id_responsible;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInventoryNumber.Text))
            {
                MessageBox.Show("Введите инвентарный номер.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbType.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип устройства.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Запоминаем старое состояние если редактируем
                string oldValues = null;
                if (!_isNewDevice)
                    oldValues = HistoryService.FormatDeviceValues(_device, _context);

                // Заполняем поля
                _device.invent_number = txtInventoryNumber.Text.Trim();
                _device.serial_number = txtSerialNumber.Text.Trim();
                _device.id_type_devise = (int)cmbType.SelectedValue;
                _device.id_statys = cmbStatus.SelectedValue != null
                    ? (int?)cmbStatus.SelectedValue : null;
                _device.id_location = cmbLocation.SelectedValue != null
                    ? (int?)cmbLocation.SelectedValue : null;
                _device.id_responsible = cmbResponsible.SelectedValue != null
                    ? (int?)cmbResponsible.SelectedValue : null;

                if (_isNewDevice)
                    _context.devise.Add(_device);

                _context.SaveChanges();

                // Формируем новое состояние и логируем
                string newValues = HistoryService.FormatDeviceValues(_device, _context);
                string actionType = _isNewDevice ? "Добавление" : "Изменение";
                HistoryService.Log(_context, _device.id, actionType,
                    oldValues: oldValues, newValues: newValues);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _context?.Dispose();
        }
    }
}