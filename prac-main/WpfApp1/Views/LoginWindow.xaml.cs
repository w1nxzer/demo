using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using WpfApp1.Classes;
using WpfApp1.Models;

namespace WpfApp1.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                User user = Globals.dataProvider.GetUserByLogin(login).FirstOrDefault();
                string hash = HashPassword(password);

                if (user == null || (user.PasswordHash != hash && user.PasswordHash != password))
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Globals.currentUser = user;
                OpenMainWindow(user.RoleID);
                this.Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            new GuestWindow().Show();
            this.Close();
        }

        private void OpenMainWindow(int roleId)
        {
            Window w;
            switch (roleId)
            {
                case 4: w = new AdminWindow(); break;
                case 3: w = new ManagerWindow(); break;
                case 2: w = new ClientWindow(); break;
                case 1: w = new GuestWindow(); break;
                default: w = new ClientWindow(); break;
            }
            w.Show();
        }

        public static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
