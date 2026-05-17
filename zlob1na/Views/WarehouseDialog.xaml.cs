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

namespace zlob1na.Views
{
    /// <summary>
    /// Логика взаимодействия для WarehouseDialog.xaml
    /// </summary>
    public partial class WarehouseDialog : Window
    {
        public string WarehouseName { get; private set; }
        public string WarehouseAddress { get; private set; }
        public WarehouseDialog(string name = "", string address = "")
        {
            InitializeComponent();
            WhNameTextBox.Text = name;
            WhAddressTextBox.Text = address;
            WhNameTextBox.Focus();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(WhNameTextBox.Text))
            {
                MessageBox.Show("Введите название склада", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(WhAddressTextBox.Text))
            {
                MessageBox.Show("Введите адрес склада", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            WarehouseName = WhNameTextBox.Text.Trim();
            WarehouseAddress = WhAddressTextBox.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
