using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using WpfApp1.Classes;
using WpfApp1.Models;

namespace WpfApp1.Views
{
    public partial class GuestWindow : Window
    {
        private List<Product> allProducts = new List<Product>();
        private const string AllCategories = "Все категории";

        public GuestWindow()
        {
            InitializeComponent();
            Loaded += GuestWindow_Loaded;
        }

        private void GuestWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                allProducts = Globals.dataProvider.GetProducts().ToList();
                var categories = new List<string> { AllCategories };
                categories.AddRange(Globals.dataProvider.GetCategories());
                CategoryBox.ItemsSource = categories;
                CategoryBox.SelectedIndex = 0;
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Filter_Changed(object sender, EventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            if (allProducts == null || ProductsList == null) return;

            IEnumerable<Product> query = allProducts;

            string search = SearchBox?.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p =>
                    (p.ProductName ?? "").ToLower().Contains(search) ||
                    (p.Description ?? "").ToLower().Contains(search));
            }

            string category = CategoryBox?.SelectedItem as string;
            if (!string.IsNullOrEmpty(category) && category != AllCategories)
            {
                query = query.Where(p => p.CategoryName == category);
            }

            switch (SortBox?.SelectedIndex)
            {
                case 0: query = query.OrderBy(p => p.ProductName); break;
                case 1: query = query.OrderByDescending(p => p.ProductName); break;
                case 2: query = query.OrderBy(p => p.PriceWithDiscount); break;
                case 3: query = query.OrderByDescending(p => p.PriceWithDiscount); break;
            }

            var result = query.ToList();
            ProductsList.ItemsSource = result;
            CountText.Text = $"Показано {result.Count} из {allProducts.Count}";
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }
    }
}
