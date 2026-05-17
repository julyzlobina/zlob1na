using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WarehouseLib.Models;
using WarehouseLib.Services;

namespace zlob1na.Views
{
    /// <summary>
    /// Логика взаимодействия для ProductDialog.xaml
    /// </summary>
    public partial class ProductDialog : Window
    {
        public Product Product { get; private set; }
        private readonly ProductService _productService;
        private List<Category> _categories;
        private List<Manufacturer> _manufacturers;
        private List<Supplier> _suppliers;

        public ProductDialog(Product product = null)
        {
            InitializeComponent();
            _productService = new ProductService();
            LoadLookupData();

            if (product != null)
            {
                Product = product;
                LoadProductData();
            }
            else
            {
                Product = new Product();
            }
        }

        private void LoadLookupData()
        {
            try
            {
                var lookup = _productService.GetLookupData();

                _categories = ParseLookupData<Category>(lookup["Categories"]);
                _manufacturers = ParseLookupData<Manufacturer>(lookup["Manufacturers"]);
                _suppliers = ParseLookupData<Supplier>(lookup["Suppliers"]);

                CategoryComboBox.ItemsSource = _categories;
                ManufacturerComboBox.ItemsSource = _manufacturers;
                SupplierComboBox.ItemsSource = _suppliers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private List<T> ParseLookupData<T>(string data) where T : new()
        {
            var list = new List<T>();
            if (string.IsNullOrEmpty(data)) return list;

            var items = data.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in items)
            {
                var parts = item.Split('|');
                if (parts.Length == 2 && int.TryParse(parts[0], out int id))
                {
                    if (typeof(T) == typeof(Category))
                        list.Add((T)(object)new Category { Id = id, Name = parts[1] });
                    else if (typeof(T) == typeof(Manufacturer))
                        list.Add((T)(object)new Manufacturer { Id = id, Name = parts[1] });
                    else if (typeof(T) == typeof(Supplier))
                        list.Add((T)(object)new Supplier { Id = id, Name = parts[1] });
                }
            }
            return list;
        }

        private void LoadProductData()
        {
            ArticleTextBox.Text = Product.Article;
            NameTextBox.Text = Product.Name;

            // ед измерения
            for (int i = 0; i < UnitComboBox.Items.Count; i++)
            {
                var item = UnitComboBox.Items[i] as ComboBoxItem;
                if (item != null && item.Content.ToString() == Product.Unit)
                {
                    UnitComboBox.SelectedIndex = i;
                    break;
                }
            }

            PriceTextBox.Text = Product.Price.ToString();
            QuantityTextBox.Text = Product.StockQuantity.ToString();

            // выбранные значения в выборке
            if (_categories != null && Product.CategoryId > 0)
            {
                var category = _categories.FirstOrDefault(c => c.Id == Product.CategoryId);
                if (category != null)
                    CategoryComboBox.SelectedItem = category;
            }

            if (_manufacturers != null && Product.ManufacturerId > 0)
            {
                var manufacturer = _manufacturers.FirstOrDefault(m => m.Id == Product.ManufacturerId);
                if (manufacturer != null)
                    ManufacturerComboBox.SelectedItem = manufacturer;
            }

            if (_suppliers != null && Product.SupplierId > 0)
            {
                var supplier = _suppliers.FirstOrDefault(s => s.Id == Product.SupplierId);
                if (supplier != null)
                    SupplierComboBox.SelectedItem = supplier;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            Product.Article = ArticleTextBox.Text.Trim();
            Product.Name = NameTextBox.Text.Trim();

            var selectedUnit = UnitComboBox.SelectedItem as ComboBoxItem;
            Product.Unit = selectedUnit?.Content.ToString() ?? "шт";

            if (decimal.TryParse(PriceTextBox.Text, out decimal price))
                Product.Price = price;
            else
                Product.Price = 0;

            if (int.TryParse(QuantityTextBox.Text, out int quantity))
                Product.StockQuantity = quantity;
            else
                Product.StockQuantity = 0;

            // обновления
            var selectedCategory = CategoryComboBox.SelectedItem as Category;
            if (selectedCategory != null)
            {
                Product.CategoryId = selectedCategory.Id;
                Product.Category = selectedCategory;
            }

            var selectedManufacturer = ManufacturerComboBox.SelectedItem as Manufacturer;
            if (selectedManufacturer != null)
            {
                Product.ManufacturerId = selectedManufacturer.Id;
                Product.Manufacturer = selectedManufacturer;
            }

            var selectedSupplier = SupplierComboBox.SelectedItem as Supplier;
            if (selectedSupplier != null)
            {
                Product.SupplierId = selectedSupplier.Id;
                Product.Supplier = selectedSupplier;
                Product.SupplierName = selectedSupplier.Name;
            }

            DialogResult = true;
            Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(ArticleTextBox.Text))
            {
                MessageBox.Show("Введите артикул", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите наименование товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию из списка", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (ManufacturerComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите производителя из списка", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (SupplierComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите поставщика из списка", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
