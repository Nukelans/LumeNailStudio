using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LumeNailStudio
{
    public partial class ProfilePage : Page
    {
        private MainWindow mainWindow;
        private static List<User> registeredUsers = new List<User>();

        public ProfilePage(MainWindow window)
        {
            InitializeComponent();
            mainWindow = window;

            // Добавляем тестовых пользователей
            if (registeredUsers.Count == 0)
            {
                registeredUsers.Add(new User { Name = "admin", Email = "admin@lume.ru", Phone = "89001234567", Password = "admin123" });
                registeredUsers.Add(new User { Name = "anna", Email = "anna@lume.ru", Phone = "89123456789", Password = "anna123" });
            }

            UpdateUI();
        }

        private void UpdateUI()
        {
            if (!string.IsNullOrEmpty(MainWindow.CurrentUser))
            {
                var user = registeredUsers.FirstOrDefault(u => u.Name == MainWindow.CurrentUser);
                TxtWelcome.Text = $"👋 Здравствуйте, {MainWindow.CurrentUser}!";
                TxtLoginStatus.Text = $"Вы авторизованы как {MainWindow.CurrentUser}\nEmail: {user?.Email}\nТелефон: {user?.Phone}";
                BtnLogout.Visibility = Visibility.Visible;
                TxtLogin.IsEnabled = false;
                TxtPassword.IsEnabled = false;
                BtnLogin.IsEnabled = false;
                TxtRegName.IsEnabled = false;
                TxtRegEmail.IsEnabled = false;
                TxtRegPhone.IsEnabled = false;
                TxtRegPassword.IsEnabled = false;
                TxtRegConfirmPassword.IsEnabled = false;
                BtnRegister.IsEnabled = false;
            }
            else
            {
                TxtWelcome.Text = "Добро пожаловать!";
                TxtLoginStatus.Text = "Вы не авторизованы. Войдите или зарегистрируйтесь.";
                BtnLogout.Visibility = Visibility.Collapsed;
                TxtLogin.IsEnabled = true;
                TxtPassword.IsEnabled = true;
                BtnLogin.IsEnabled = true;
                TxtRegName.IsEnabled = true;
                TxtRegEmail.IsEnabled = true;
                TxtRegPhone.IsEnabled = true;
                TxtRegPassword.IsEnabled = true;
                TxtRegConfirmPassword.IsEnabled = true;
                BtnRegister.IsEnabled = true;

                TxtLogin.Clear();
                TxtPassword.Clear();
                TxtRegName.Clear();
                TxtRegEmail.Clear();
                TxtRegPhone.Clear();
                TxtRegPassword.Clear();
                TxtRegConfirmPassword.Clear();
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = registeredUsers.FirstOrDefault(u => u.Name == login && u.Password == password);

            if (user != null)
            {
                MainWindow.CurrentUser = login;
                mainWindow.UpdateUserStatus();
                UpdateUI();
                MessageBox.Show($"Добро пожаловать, {login}!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string name = TxtRegName.Text.Trim();
            string email = TxtRegEmail.Text.Trim();
            string phone = TxtRegPhone.Text.Trim();
            string password = TxtRegPassword.Password;
            string confirmPassword = TxtRegConfirmPassword.Password;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (registeredUsers.Any(u => u.Name == name))
            {
                MessageBox.Show("Пользователь с таким именем уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            registeredUsers.Add(new User { Name = name, Email = email, Phone = phone, Password = password });
            MessageBox.Show("Регистрация успешна! Теперь вы можете войти.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            TxtRegName.Clear();
            TxtRegEmail.Clear();
            TxtRegPhone.Clear();
            TxtRegPassword.Clear();
            TxtRegConfirmPassword.Clear();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.CurrentUser = null;
            mainWindow.UpdateUserStatus();
            UpdateUI();
            MessageBox.Show("Вы вышли из аккаунта.", "Выход", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
    }
}