using System.Globalization;
using System.Linq;
using System.Windows;
using WpfApp1.Classes;
using WpfApp1.Models;

namespace WpfApp1.Views
{
    public partial class ProductEditWindow : Window
    {
        public Product Product { get; private set; }

        public ProductEditWindow(Product product = null)
        {
            InitializeComponent();
            Product = product ?? new Product();

            CategoryBox.ItemsSource = Globals.dataProvider.GetCategoriesList().ToList();
            ManufacturerBox.ItemsSource = Globals.dataProvider.GetManufacturers().ToList();
            SupplierBox.ItemsSource = Globals.dataProvider.GetSuppliers().ToList();
            UnitBox.ItemsSource = Globals.dataProvider.GetUnits().ToList();

            NameBox.Text = Product.ProductName;
            DescBox.Text = Product.Description;
            PriceBox.Text = Product.Price.ToString(CultureInfo.InvariantCulture);
            DiscountBox.Text = Product.Discount.ToString(CultureInfo.InvariantCulture);
            PhotoBox.Text = Product.PhotoPath;

            CategoryBox.SelectedItem = (CategoryBox.ItemsSource as System.Collections.Generic.List<Category>)
                ?.FirstOrDefault(x => x.Id == Product.CategoryID);
            ManufacturerBox.SelectedItem = (ManufacturerBox.ItemsSource as System.Collections.Generic.List<Manufacturer>)
                ?.FirstOrDefault(x => x.Id == Product.ManufacturerID);
            SupplierBox.SelectedItem = (SupplierBox.ItemsSource as System.Collections.Generic.List<Supplier>)
                ?.FirstOrDefault(x => x.Id == Product.SupplierID);
            UnitBox.SelectedItem = (UnitBox.ItemsSource as System.Collections.Generic.List<Unit>)
                ?.FirstOrDefault(x => x.Id == Product.UnitID);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название"); return;
            }
            if (!decimal.TryParse(PriceBox.Text.Replace(',', '.'), NumberStyles.Any,
                CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                MessageBox.Show("Некорректная цена"); return;
            }
            if (!decimal.TryParse(DiscountBox.Text.Replace(',', '.'), NumberStyles.Any,
                CultureInfo.InvariantCulture, out decimal disc) || disc < 0 || disc > 100)
            {
                MessageBox.Show("Скидка должна быть 0-100"); return;
            }
            var cat = CategoryBox.SelectedItem as Category;
            var man = ManufacturerBox.SelectedItem as Manufacturer;
            var sup = SupplierBox.SelectedItem as Supplier;
            var unit = UnitBox.SelectedItem as Unit;
            if (cat == null || man == null || sup == null || unit == null)
            {
                MessageBox.Show("Выберите категорию, производителя, поставщика и ед. изм."); return;
            }

            Product.ProductName = NameBox.Text.Trim();
            Product.Description = DescBox.Text;
            Product.Price = price;
            Product.Discount = disc;
            Product.PhotoPath = PhotoBox.Text;
            Product.CategoryID = cat.Id;
            Product.ManufacturerID = man.Id;
            Product.SupplierID = sup.Id;
            Product.UnitID = unit.Id;

            try
            {
                Globals.dataProvider.SaveProduct(Product);
                DialogResult = true;
                Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
