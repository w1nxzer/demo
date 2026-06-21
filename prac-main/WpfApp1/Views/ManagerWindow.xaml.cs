using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Classes;
using WpfApp1.Models;

namespace WpfApp1.Views
{
    public partial class ManagerWindow : Window
    {
        public ManagerWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => Refresh();
        }

        private void Refresh()
        {
            HeaderText.Text = $"Главное окно (Менеджер) — {Globals.currentUser?.FullName}";
            LoadProducts();
            LoadOrders();
            StatusBox.ItemsSource = Globals.dataProvider.GetOrderStatuses().ToList();
        }

        private void LoadProducts()
        {
            ProductsGrid.ItemsSource = Globals.dataProvider.GetProducts().ToList();
        }

        private void LoadOrders()
        {
            OrdersGrid.ItemsSource = Globals.dataProvider.GetOrders().ToList();
            OrderItemsGrid.ItemsSource = null;
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var w = new ProductEditWindow { Owner = this };
            if (w.ShowDialog() == true) LoadProducts();
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            var p = ProductsGrid.SelectedItem as Product;
            if (p == null) { MessageBox.Show("Выберите товар"); return; }
            var w = new ProductEditWindow(p) { Owner = this };
            if (w.ShowDialog() == true) LoadProducts();
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            var p = ProductsGrid.SelectedItem as Product;
            if (p == null) { MessageBox.Show("Выберите товар"); return; }
            if (MessageBox.Show($"Удалить '{p.ProductName}'?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try { Globals.dataProvider.DeleteProduct(p.Id); LoadProducts(); }
            catch (System.Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void OrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var o = OrdersGrid.SelectedItem as Order;
            if (o == null) { OrderItemsGrid.ItemsSource = null; return; }
            OrderItemsGrid.ItemsSource = Globals.dataProvider.GetOrderItems(o.Id).ToList();
            StatusBox.SelectedItem = (StatusBox.ItemsSource as System.Collections.Generic.List<OrderStatus>)
                ?.FirstOrDefault(x => x.Id == o.StatusID);
        }

        private void ChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            var o = OrdersGrid.SelectedItem as Order;
            var st = StatusBox.SelectedItem as OrderStatus;
            if (o == null || st == null) { MessageBox.Show("Выберите заказ и статус"); return; }
            try { Globals.dataProvider.UpdateOrderStatus(o.Id, st.Id); LoadOrders(); }
            catch (System.Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Globals.currentUser = null;
            new LoginWindow().Show();
            Close();
        }
    }
}
