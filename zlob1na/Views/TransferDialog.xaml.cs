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
    /// Логика взаимодействия для TransferDialog.xaml
    /// </summary>
    public partial class TransferDialog : Window
    {
        private readonly Product _product;
        private readonly int _organizationId;
        private readonly WarehouseService _warehouseService;
        private readonly WaybillService _waybillService;
        private List<Warehouse> _availableWarehouses;

        public TransferDialog(Product product, int organizationId)
        {
            InitializeComponent();
            _product = product;
            _organizationId = organizationId;
            _warehouseService = new WarehouseService();
            _waybillService = new WaybillService();

            LoadData();
        }

        private void LoadData()
        {
            ProductNameText.Text = $"{_product.Name} ({_product.Article})";
            AvailableText.Text = _product.StockQuantity.ToString();

            _availableWarehouses = _warehouseService.GetByOrganizationId(_organizationId)
                .Where(w => w.Id != _product.WarehouseId).ToList();

            TargetWarehouseComboBox.ItemsSource = _availableWarehouses;

            if (_availableWarehouses.Any())
                TargetWarehouseComboBox.SelectedIndex = 0;

            QuantityTextBox.Text = "1";
            QuantityTextBox.Focus();
        }

        private void Transfer_Click(object sender, RoutedEventArgs e)
        {
            if (TargetWarehouseComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите склад назначения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (quantity > _product.StockQuantity)
            {
                MessageBox.Show($"Недостаточно товара. Доступно: {_product.StockQuantity}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var targetWarehouse = (Warehouse)TargetWarehouseComboBox.SelectedItem;
                _waybillService.TransferProduct(_product.Id, _product.WarehouseId, targetWarehouse.Id,
                    quantity);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
