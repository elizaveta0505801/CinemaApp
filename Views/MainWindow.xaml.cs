using System.Windows;
using System.Windows.Controls;
using CinemaApp.Services;
using CinemaApp.Views;

namespace CinemaApp.Views
{
    
    /// Interaction logic for MainWindow.xaml
    
    public partial class MainWindow : Window
    {
        private DataService _dataService;

        public MainWindow()
        {
            // InitializeComponent() ДОЛЖЕН быть первым вызовом в конструкторе
            InitializeComponent();

            _dataService = new DataService();

            // Подписываемся на события изменения выбора роли
            rbAdmin.Checked += RbAdmin_Checked;
            rbClient.Checked += RbClient_Checked;

            // Устанавливаем фокус на первую радиокнопку
            rbClient.Focus();
        }

        
        /// Обработчик выбора входа как администратор
        
        private void RbAdmin_Checked(object sender, RoutedEventArgs e)
        {
            // Показываем поле для ввода пароля
            pnlPassword.Visibility = Visibility.Visible;

            // Устанавливаем фокус на поле пароля
            txtPassword.Focus();
        }

        
        /// Обработчик выбора входа как клиент
       
        private void RbClient_Checked(object sender, RoutedEventArgs e)
        {
            // Скрываем поле для ввода пароля
            pnlPassword.Visibility = Visibility.Collapsed;
        }

        /// Обработчик нажатия кнопки входа
    
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (rbClient.IsChecked == true)
            {
                // Вход как клиент - без проверки пароля
                OpenClientWindow();
            }
            else if (rbAdmin.IsChecked == true)
            {
                // Вход как администратор - проверяем пароль
                AttemptAdminLogin();
            }
        }

        
        /// Открывает окно клиента
        
        private void OpenClientWindow()
        {
            var clientWindow = new ClientWindow(_dataService);
            clientWindow.Show();
            this.Close();
        }

        
        /// Попытка входа как администратор
        
        private void AttemptAdminLogin()
        {
            string password = txtPassword.Password;

            if (_dataService.ValidateAdminPassword(password))
            {
                // Пароль верный - открываем окно администратора
                var adminWindow = new AdminWindow(_dataService);
                adminWindow.Show();
                this.Close();
            }
            else
            {
                // Пароль неверный - показываем сообщение об ошибке
                MessageBox.Show(
                    "Неверный пароль администратора! Попробуйте снова.",
                    "Ошибка авторизации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                // Очищаем поле пароля и устанавливаем фокус
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        
        /// Обработчик нажатия клавиш в поле пароля
        
        private void TxtPassword_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                // При нажатии Enter пытаемся войти
                AttemptAdminLogin();
            }
        }
    }
}