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
using WarehouseLib.Services;

namespace zlob1na.Views
{
    /// <summary>
    /// Логика взаимодействия для WaybillDialog.xaml
    /// </summary>
    public partial class WaybillDialog : Window
    {
        private readonly WaybillService _waybillService;

        public WaybillDialog()
        {
            InitializeComponent();
            _waybillService = new WaybillService();
            LoadWaybills();
        }

        private void LoadWaybills()
        {
            var waybills = _waybillService.GetAll();
            WaybillsGrid.ItemsSource = waybills;
            StatusText.Text = $"Всего накладных: {waybills.Count}";
        }
    }
}
