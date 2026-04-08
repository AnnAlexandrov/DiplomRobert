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

namespace Diplom_Robert
{
    /// <summary>
    /// Логика взаимодействия для autorization.xaml
    /// </summary>
    public partial class autorization : Window
    {
        private readonly diplom_m2Entities _context;
        public autorization()
        {
            InitializeComponent();
            _context = new diplom_m2Entities();
        }

        private void login_button(object sender, RoutedEventArgs e)
        {
            string username = LoginTextBox.Text;
            string password = _isPasswordVisible ? PasswordTextBox.Text : PasswordBox.Password;


            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var user = _context.users.FirstOrDefault(u => u.username == username && u.passwords == password);
                if (user != null)
                {
                    HistoryService.CurrentUserId = user.id;
                    HistoryService.CurrentUserName = user.username;
                    HistoryService.CurrentUserJobId = user.id_job_title ?? 0;

                    MainWindow mainWindows = new MainWindow();
                    mainWindows.WindowState = WindowState.Maximized;
                    mainWindows.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка",
                         MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}", "Ошибка",
                   MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool _isPasswordVisible = false;

        private void TogglePassword_Click(object sender, RoutedEventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;

            if (_isPasswordVisible)
            {
                // Показываем пароль в TextBox
                PasswordTextBox.Text = PasswordBox.Password;
                PasswordTextBox.Visibility = Visibility.Visible;
                PasswordBox.Visibility = Visibility.Collapsed;
                EyeIcon.Text = "🙈";
            }
            else
            {
                // Скрываем пароль обратно в PasswordBox
                PasswordBox.Password = PasswordTextBox.Text;
                PasswordBox.Visibility = Visibility.Visible;
                PasswordTextBox.Visibility = Visibility.Collapsed;
                EyeIcon.Text = "👁";
            }
        }

        private void LoginTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
