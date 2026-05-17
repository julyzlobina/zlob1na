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
using System.Xml.Linq;

namespace zlob1na.Views
{
    /// <summary>
    /// Логика взаимодействия для OrganizationDialog.xaml
    /// </summary>
    public partial class OrganizationDialog : Window
    {
        public string OrganizationName { get; private set; }
        public OrganizationDialog(string name = "")
        {
            InitializeComponent();
            OrgNameTextBox.Text = name;
            OrgNameTextBox.Focus();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(OrgNameTextBox.Text))
            {
                MessageBox.Show("Введите название организации", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OrganizationName = OrgNameTextBox.Text.Trim();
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
