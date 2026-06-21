using System.Linq;
using System.Windows;
using WpfApp1.Classes;
using WpfApp1.Models;

namespace WpfApp1.Views
{
    public partial class UserEditWindow : Window
    {
        public User User { get; private set; }
        private readonly bool isNew;

        public UserEditWindow(User user = null)
        {
            InitializeComponent();
            isNew = user == null;
            User = user ?? new User();
            Title = isNew ? "Добавление пользователя" : "Редактирование пользователя";

            RoleBox.ItemsSource = Globals.dataProvider.GetRoles().ToList();

            FullNameBox.Text = User.FullName;
            LoginBox.Text = User.Login;
            RoleBox.SelectedItem = (RoleBox.ItemsSource as System.Collections.Generic.List<Role>)
                ?.FirstOrDefault(r => r.Id == User.RoleID);

            if (!isNew) PasswordLabel.Text = "Новый пароль:";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameBox.Text) ||
                string.IsNullOrWhiteSpace(LoginBox.Text))
            {
                MessageBox.Show("Заполните ФИО и логин"); return;
            }
            var role = RoleBox.SelectedItem as Role;
            if (role == null) { MessageBox.Show("Выберите роль"); return; }

            string pwd = PasswordBox.Password;
            if (isNew && string.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("Введите пароль"); return;
            }

            User.FullName = FullNameBox.Text.Trim();
            User.Login = LoginBox.Text.Trim();
            User.RoleID = role.Id;
            if (!string.IsNullOrEmpty(pwd))
                User.PasswordHash = LoginWindow.HashPassword(pwd);

            try
            {
                Globals.dataProvider.SaveUser(User);
                DialogResult = true;
                Close();
            }
            catch (System.Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
