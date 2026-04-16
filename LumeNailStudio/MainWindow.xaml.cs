using System.Windows;

namespace LumeNailStudio
{
    public partial class MainWindow : Window
    {
        public static string CurrentUser = null;

        public MainWindow()
        {
            InitializeComponent();

            // Проверка базы данных
            CheckDatabaseConnection();

            // Обновление статуса пользователя
            UpdateUserStatus();

            // Открытие главной страницы
            MainFrame.Navigate(new ProfilePage(this));
        }

        private void CheckDatabaseConnection()
        {
            try
            {
                if (DatabaseHelper.TestConnection())
                {
                    string currentStatus = TxtUserStatus.Text;
                    TxtUserStatus.Text = "✅ БД OK | " + currentStatus;
                }
                else
                {
                    string currentStatus = TxtUserStatus.Text;
                    TxtUserStatus.Text = "❌ БД ОШИБКА | " + currentStatus;

                    this.Loaded += (s, e) =>
                    {
                        MessageBox.Show(
                            "Не удалось подключиться к базе данных!\n\n" +
                            "Проверьте:\n" +
                            "1. Запущен ли SQL Server\n" +
                            "2. Существует ли база данных LumeNailStudio\n" +
                            "3. Строку подключения в DatabaseHelper.cs",
                            "Ошибка подключения",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                    };
                }
            }
            catch (System.Exception ex)
            {
                TxtUserStatus.Text = "❌ БД ОШИБКА | " + TxtUserStatus.Text;
                System.Diagnostics.Debug.WriteLine($"Ошибка БД: {ex.Message}");
            }
        }

        public void UpdateUserStatus()
        {
            if (!string.IsNullOrEmpty(CurrentUser))
            {
                TxtUserStatus.Text = $"👤 {CurrentUser} (авторизован)";
                BtnLogout.Visibility = Visibility.Visible;
            }
            else
            {
                TxtUserStatus.Text = "👤 Не авторизован";
                BtnLogout.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProfilePage(this));
        }

        private void BtnEmployees_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new EmployeesPage());
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser = null;
            UpdateUserStatus();
            MainFrame.Navigate(new ProfilePage(this));
            MessageBox.Show("Вы вышли из аккаунта.", "Выход", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnClients_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ClientsPage());
        }

        private void BtnServices_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ServicesPage());
        }

        private void BtnRecords_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new RecordsPage());
        }
    }
}