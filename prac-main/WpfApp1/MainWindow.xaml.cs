using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow(string role)
        {
            InitializeComponent();
            RoleText.Text = $"Главное окно ({role})";
            Title = $"Главное окно ({role})";
        }
    }
}
