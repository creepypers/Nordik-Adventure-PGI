using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.ViewModels;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class CustomerSalesReportsPage : Page
    {
        private readonly CRMDashboardViewModel _viewModel;
        private Customer? _selectedCustomer;

        public CustomerSalesReportsPage(CRMDashboardViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            CustomerComboBox.Items.Clear();
            CustomerComboBox.Items.Add(new ComboBoxItem { Content = "Sélectionner un client...", IsSelected = true });
            
            foreach (var customer in _viewModel.Customers)
            {
                CustomerComboBox.Items.Add(new ComboBoxItem { Content = customer.Name, Tag = customer });
            }
        }

        private void CustomerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CustomerComboBox.SelectedItem is ComboBoxItem item && item.Tag is Customer customer)
            {
                _selectedCustomer = customer;
            }
            else
            {
                _selectedCustomer = null;
            }
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCustomer == null)
            {
                MessageBox.Show("Veuillez sélectionner un client.", "Information", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Show report panel
            EmptyStatePanel.Visibility = Visibility.Collapsed;
            ReportPanel.Visibility = Visibility.Visible;
            ExportButton.Visibility = Visibility.Visible;

            // Update statistics
            TotalSalesText.Text = _selectedCustomer.TotalPurchases.ToString("C");
            TotalOrdersText.Text = _selectedCustomer.TotalOrders.ToString();
            
            if (_selectedCustomer.TotalOrders > 0)
            {
                AverageOrderText.Text = (_selectedCustomer.TotalPurchases / _selectedCustomer.TotalOrders).ToString("C");
            }
            else
            {
                AverageOrderText.Text = "0,00 $";
            }

            // For demo purposes - in real app, load from database
            SalesGrid.ItemsSource = null;

            // Payment status - demo values
            PaidAmountText.Text = (_selectedCustomer.TotalPurchases * 0.7m).ToString("C");
            PendingAmountText.Text = (_selectedCustomer.TotalPurchases * 0.2m).ToString("C");
            OverdueAmountText.Text = (_selectedCustomer.TotalPurchases * 0.1m).ToString("C");
        }

        private void ExportPDF_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Fonctionnalité d'export PDF à implémenter.", "Information", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
