using System.Linq;
using System.Windows.Controls;
using Nordik_Adventure_PGI.ViewModels;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class InteractionsPage : Page
    {
        private readonly CRMDashboardViewModel _viewModel;

        public InteractionsPage(CRMDashboardViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            LoadInteractions();
            LoadCustomerFilter();
        }

        private void LoadInteractions()
        {
            var allInteractions = _viewModel.Customers
                .SelectMany(c => c.Interactions)
                .OrderByDescending(i => i.Date)
                .ToList();

            InteractionsGrid.ItemsSource = allInteractions;
        }

        private void LoadCustomerFilter()
        {
            CustomerFilterComboBox.Items.Clear();
            CustomerFilterComboBox.Items.Add(new ComboBoxItem { Content = "Tous les clients", IsSelected = true });
            
            foreach (var customer in _viewModel.Customers)
            {
                CustomerFilterComboBox.Items.Add(new ComboBoxItem { Content = customer.Name, Tag = customer.CustomerId });
            }
        }

        private void AddInteraction_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (_viewModel.Customers.Count == 0)
            {
                System.Windows.MessageBox.Show("Aucun client disponible. Veuillez d'abord créer un client.", 
                    "Information", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                return;
            }

            // Ouvrir la fenêtre avec tous les clients disponibles
            var window = new AddInteractionWindow(_viewModel.Customers);
            if (window.ShowDialog() == true && window.Interaction != null)
            {
                LoadInteractions(); // Recharger la liste
            }
        }
    }
}
