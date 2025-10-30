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
    }
}
