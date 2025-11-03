using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.ViewModels;
using Nordik_Adventure_PGI.Views;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class CustomersPage : Page
    {
        private readonly CRMDashboardViewModel _viewModel;

        public CustomersPage(CRMDashboardViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;
        }

        private void AddCustomer_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddEditCustomerWindow();
            if (window.ShowDialog() == true && window.Customer != null)
            {
                try
                {
                    // Ajouter au service
                    CustomerService.AddCustomer(window.Customer);
                    
                    // Ajouter au ViewModel pour l'affichage
                    _viewModel.Customers.Add(window.Customer);
                    _viewModel.UpdateStatistics();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'ajout du client: {ex.Message}", "Erreur", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (((Button)sender).DataContext is Customer customer)
            {
                var window = new AddEditCustomerWindow(customer);
                if (window.ShowDialog() == true && window.Customer != null)
                {
                    try
                    {
                        // Mettre à jour dans le service
                        CustomerService.UpdateCustomer(window.Customer);
                        
                        // Mettre à jour les statistiques
                        _viewModel.UpdateStatistics();
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show($"Erreur lors de la modification du client: {ex.Message}", "Erreur", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void DeleteCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (((Button)sender).DataContext is Customer customer)
            {
                var result = MessageBox.Show(
                    $"Êtes-vous sûr de vouloir supprimer le client '{customer.Name}'?",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Supprimer du service
                        CustomerService.DeleteCustomer(customer.CustomerId);
                        
                        // Supprimer du ViewModel
                        _viewModel.Customers.Remove(customer);
                        _viewModel.UpdateStatistics();
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show($"Erreur lors de la suppression du client: {ex.Message}", "Erreur", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void CustomersGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (CustomersGrid.SelectedItem is Customer customer)
            {
                var window = new CustomerDetailsWindow(customer);
                window.ShowDialog();
            }
        }

        private void CustomersGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            ViewButton.IsEnabled = CustomersGrid.SelectedItem != null;
        }

        private void ViewCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (CustomersGrid.SelectedItem is Customer customer)
            {
                var window = new CustomerDetailsWindow(customer);
                window.ShowDialog();
            }
        }

        private void SearchTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            // Filtrage simple - à améliorer avec une vraie recherche
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                CustomersGrid.ItemsSource = _viewModel.Customers;
            }
            else
            {
                var searchText = SearchTextBox.Text.ToLower();
                CustomersGrid.ItemsSource = _viewModel.Customers.Where(c =>
                    c.Name.ToLower().Contains(searchText) ||
                    c.Company.ToLower().Contains(searchText) ||
                    c.Email.ToLower().Contains(searchText) ||
                    c.City.ToLower().Contains(searchText)
                ).ToList();
            }
        }
    }
}
