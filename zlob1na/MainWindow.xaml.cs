using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WarehouseLib.Data;
using WarehouseLib.Models;
using WarehouseLib.Services;
using zlob1na.Views;

namespace zlob1na
{
    public partial class MainWindow : Window
    {
        private readonly OrganizationService _organizationService;
        private Organization _selectedOrganization;

        public MainWindow()
        {
            InitializeComponent();
            _organizationService = new OrganizationService();
            LoadOrganizations();
        }

        private void LoadOrganizations()
        {
            var organizations = _organizationService.GetAll();
            OrganizationsGrid.ItemsSource = organizations;
            StatusText.Text = string.Format("Загружено организаций: {0}", organizations.Count);
        }

        private void OrganizationsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedOrganization = OrganizationsGrid.SelectedItem as Organization;
            if (_selectedOrganization != null)
            {
                StatusText.Text = string.Format("Выбрана организация: {0}", _selectedOrganization.OrgName);
            }
        }

        // обработчик двойного клика
        private void OrganizationsGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_selectedOrganization != null)
            {
                var warehouseWindow = new WarehouseWindow(_selectedOrganization);
                warehouseWindow.Owner = this;
                warehouseWindow.ShowDialog();
                LoadOrganizations();
            }
        }

        private void AddOrganization_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OrganizationDialog();
            dialog.Owner = this;

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var newOrg = new Organization
                    {
                        OrgName = dialog.OrganizationName
                    };

                    _organizationService.Add(newOrg);
                    LoadOrganizations();
                    StatusText.Text = "Организация успешно добавлена";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditOrganization_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOrganization == null)
            {
                MessageBox.Show("Выберите организацию для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new OrganizationDialog(_selectedOrganization.OrgName);
            dialog.Owner = this;

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _selectedOrganization.OrgName = dialog.OrganizationName;
                    _organizationService.Update(_selectedOrganization);
                    LoadOrganizations();
                    StatusText.Text = "Организация успешно обновлена";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteOrganization_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOrganization == null)
            {
                MessageBox.Show("Выберите организацию для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(string.Format("Удалить организацию '{0}'?", _selectedOrganization.OrgName),
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _organizationService.Delete(_selectedOrganization.Id);
                    LoadOrganizations();
                    _selectedOrganization = null;
                    StatusText.Text = "Организация успешно удалена";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}