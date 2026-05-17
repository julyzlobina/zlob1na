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
    /// Логика взаимодействия для WarehouseWindow.xaml
    /// </summary>
    public partial class WarehouseWindow : Window
    {
        private readonly Organization _organization;
        private readonly WarehouseService _warehouseService;
        private readonly ProductService _productService;
        private Warehouse _selectedWarehouse;
        private Product _selectedProduct;

        public WarehouseWindow(Organization organization)
        {
            InitializeComponent();
            _organization = organization;
            _warehouseService = new WarehouseService();
            _productService = new ProductService();

            TitleText.Text = $"Склады: {_organization.OrgName}";
            LoadWarehouses();
        }

        private void LoadWarehouses()
        {
            var warehouses = _warehouseService.GetByOrganizationId(_organization.Id);
            WarehousesGrid.ItemsSource = warehouses;
            StatusText.Text = $"Складов: {warehouses.Count}";
        }

        private void LoadProducts()
        {
            if (_selectedWarehouse != null)
            {
                var products = _productService.GetByWarehouseId(_selectedWarehouse.Id);
                ProductsGrid.ItemsSource = products;
                StatusText.Text = $"Склад: {_selectedWarehouse.WhName}, Товаров: {products.Count}";
            }
            else
            {
                ProductsGrid.ItemsSource = null;
                StatusText.Text = "Выберите склад";
            }
        }

        private void WarehousesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedWarehouse = WarehousesGrid.SelectedItem as Warehouse;
            _selectedProduct = null;
            LoadProducts();
        }

        private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedProduct = ProductsGrid.SelectedItem as Product;
            if (_selectedProduct != null)
            {
                StatusText.Text = $"Выбран товар: {_selectedProduct.Name}";
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_selectedWarehouse != null)
            {
                var searchTerm = SearchTextBox.Text;
                var products = _productService.GetByWarehouseId(_selectedWarehouse.Id);

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    ProductsGrid.ItemsSource = products;
                }
                else
                {
                    var filtered = products.Where(p =>
                        p.Name.ToLower().Contains(searchTerm.ToLower()) ||
                        p.Article.ToLower().Contains(searchTerm.ToLower())).ToList();
                    ProductsGrid.ItemsSource = filtered;
                    StatusText.Text = $"Найдено: {filtered.Count} товаров";
                }
            }
        }

        private void AddWarehouse_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new WarehouseDialog();
            dialog.Owner = this;

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var warehouse = new Warehouse
                    {
                        WhName = dialog.WarehouseName,
                        WhAddress = dialog.WarehouseAddress,
                        OrgId = _organization.Id
                    };
                    _warehouseService.Add(warehouse);
                    LoadWarehouses();
                    StatusText.Text = "Склад добавлен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditWarehouse_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWarehouse == null)
            {
                MessageBox.Show("Выберите склад для редактирования", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new WarehouseDialog(_selectedWarehouse.WhName, _selectedWarehouse.WhAddress);
            dialog.Owner = this;

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _selectedWarehouse.WhName = dialog.WarehouseName;
                    _selectedWarehouse.WhAddress = dialog.WarehouseAddress;
                    _warehouseService.Update(_selectedWarehouse);
                    LoadWarehouses();
                    StatusText.Text = "Склад обновлен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteWarehouse_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWarehouse == null)
            {
                MessageBox.Show("Выберите склад для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить склад '{_selectedWarehouse.WhName}'?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _warehouseService.Delete(_selectedWarehouse.Id);
                    LoadWarehouses();
                    _selectedWarehouse = null;
                    _selectedProduct = null;
                    StatusText.Text = "Склад удален";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWarehouse == null)
            {
                MessageBox.Show("Выберите склад для добавления товара", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new ProductDialog();
            dialog.Owner = this;

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    dialog.Product.WarehouseId = _selectedWarehouse.Id;
                    _productService.Add(dialog.Product);
                    LoadProducts();
                    StatusText.Text = "Товар добавлен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для редактирования", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new ProductDialog(_selectedProduct);
            dialog.Owner = this;

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _productService.Update(_selectedProduct);
                    LoadProducts();
                    StatusText.Text = "Товар обновлен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить товар '{_selectedProduct.Name}'?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _productService.Delete(_selectedProduct.Id);
                    LoadProducts();
                    _selectedProduct = null;
                    StatusText.Text = "Товар удален";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void TransferProduct_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для перемещения", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new TransferDialog(_selectedProduct, _organization.Id);
            dialog.Owner = this;

            if (dialog.ShowDialog() == true)
            {
                LoadProducts();
                StatusText.Text = "Товар перемещен";
            }
        }

        private void Waybill_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new WaybillDialog();
            dialog.Owner = this;
            dialog.ShowDialog();
        }
    }
}
