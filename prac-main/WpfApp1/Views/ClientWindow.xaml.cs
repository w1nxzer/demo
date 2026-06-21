using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Classes;
using WpfApp1.Models;

namespace WpfApp1.Views
{
    public partial class ClientWindow : Window
    {
        private List<Product> allProducts = new List<Product>();
        private ObservableCollection<OrderItem> cart = new ObservableCollection<OrderItem>();
        private const string AllCategories = "Все категории";

        public ClientWindow()
        {
            InitializeComponent();
            CartGrid.ItemsSource = cart;
            cart.CollectionChanged += (s, e) => UpdateTotal();
            Loaded += (s, e) => Refresh();
        }

        private void Refresh()
        {
            try
            {
                var u = Globals.currentUser;
                HeaderText.Text = $"Главное окно (Клиент) — {u?.FullName}";

                allProducts = Globals.dataProvider.GetProducts().ToList();
                var cats = new List<string> { AllCategories };
                cats.AddRange(Globals.dataProvider.GetCategories());
                CategoryBox.ItemsSource = cats;
                CategoryBox.SelectedIndex = 0;
                ApplyFilter();
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void Filter_Changed(object sender, EventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            if (allProducts == null || ProductsList == null) return;
            IEnumerable<Product> q = allProducts;
            string s = SearchBox?.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(s))
                q = q.Where(p => (p.ProductName ?? "").ToLower().Contains(s) ||
                                 (p.Description ?? "").ToLower().Contains(s));
            string c = CategoryBox?.SelectedItem as string;
            if (!string.IsNullOrEmpty(c) && c != AllCategories)
                q = q.Where(p => p.CategoryName == c);
            switch (SortBox?.SelectedIndex)
            {
                case 0: q = q.OrderBy(p => p.ProductName); break;
                case 1: q = q.OrderByDescending(p => p.ProductName); break;
                case 2: q = q.OrderBy(p => p.PriceWithDiscount); break;
                case 3: q = q.OrderByDescending(p => p.PriceWithDiscount); break;
            }
            var r = q.ToList();
            ProductsList.ItemsSource = r;
            CountText.Text = $"Показано {r.Count} из {allProducts.Count}";
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var p = (sender as Button)?.Tag as Product;
            if (p == null) return;
            if (p.Quantity <= 0)
            {
                MessageBox.Show("Товара нет на складе");
                return;
            }
            var existing = cart.FirstOrDefault(i => i.ProductID == p.Id);
            if (existing != null)
            {
                existing.Quantity++;
                CartGrid.Items.Refresh();
            }
            else
            {
                cart.Add(new OrderItem
                {
                    ProductID = p.Id,
                    ProductName = p.ProductName,
                    Quantity = 1,
                    UnitPrice = p.PriceWithDiscount
                });
            }
            UpdateTotal();
        }

        private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.Tag as OrderItem;
            if (item != null) cart.Remove(item);
        }

        private void UpdateTotal()
        {
            TotalText.Text = $"{cart.Sum(i => i.Sum):0.##} ₽";
        }

        private void PlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!cart.Any())
            {
                MessageBox.Show("Корзина пуста");
                return;
            }
            try
            {
                int id = Globals.dataProvider.CreateOrder(Globals.currentUser.Id, cart);
                MessageBox.Show($"Заказ №{id} оформлен");
                cart.Clear();
                UpdateTotal();
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка оформления: " + ex.Message);
            }
        }

        private void LoadOrders()
        {
            OrdersGrid.ItemsSource = Globals.dataProvider.GetOrdersByUser(Globals.currentUser.Id).ToList();
            OrderItemsGrid.ItemsSource = null;
        }

        private void OrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var o = OrdersGrid.SelectedItem as Order;
            OrderItemsGrid.ItemsSource = o == null
                ? null
                : Globals.dataProvider.GetOrderItems(o.Id).ToList();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Globals.currentUser = null;
            new LoginWindow().Show();
            Close();
        }
    }
}
