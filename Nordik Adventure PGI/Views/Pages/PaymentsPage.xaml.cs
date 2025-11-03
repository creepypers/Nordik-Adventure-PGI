using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.ViewModels;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class PaymentsPage : UserControl
    {
        private FinancialDashboardViewModel? _viewModel;

        public PaymentsPage()
        {
            InitializeComponent();
            Loaded += PaymentsPage_Loaded;
        }

        private void PaymentsPage_Loaded(object sender, RoutedEventArgs e)
        {
            // Récupérer le ViewModel du parent (FinancialDashboardView)
            var window = Window.GetWindow(this);
            if (window?.DataContext is FinancialDashboardViewModel viewModel)
            {
                _viewModel = viewModel;
                DataContext = _viewModel;
            }
            
            // Gérer la sélection
            PaymentsDataGrid.SelectionChanged += PaymentsDataGrid_SelectionChanged;
        }

        private void PaymentsDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var hasSelection = PaymentsDataGrid.SelectedItem != null;
            ViewSelectedButton.IsEnabled = hasSelection;
            
            if (PaymentsDataGrid.SelectedItem is Payment payment)
            {
                SelectionInfo.Text = $"Paiement sélectionné: {payment.PaymentId} - {payment.CustomerName}";
            }
            else
            {
                SelectionInfo.Text = "Sélectionnez un paiement pour voir les détails";
            }
        }

        private void AddPayment_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Fonctionnalité d'enregistrement de paiement à venir", 
                          "Information", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Information);
        }

        private void ViewSelected_Click(object sender, RoutedEventArgs e)
        {
            if (PaymentsDataGrid.SelectedItem is Payment payment)
            {
                MessageBox.Show($"Détails du paiement:\n\n" +
                              $"N°: {payment.PaymentId}\n" +
                              $"Client: {payment.CustomerName}\n" +
                              $"Date: {payment.PaymentDate:dd/MM/yyyy}\n" +
                              $"Facture: {payment.InvoiceNumber}\n" +
                              $"Montant: {payment.Amount:C}\n" +
                              $"Méthode: {payment.PaymentMethod}\n" +
                              $"Statut: {payment.Status}",
                              "Détails du paiement",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_viewModel == null) return;

            var searchText = SearchBox.Text.ToLower();
            var filtered = _viewModel.Payments.Where(pay =>
                pay.PaymentId.ToLower().Contains(searchText) ||
                pay.CustomerName.ToLower().Contains(searchText) ||
                pay.InvoiceNumber.ToLower().Contains(searchText)
            ).ToList();

            PaymentsDataGrid.ItemsSource = filtered;
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_viewModel == null || StatusFilter.SelectedItem == null) return;

            var selectedStatus = (StatusFilter.SelectedItem as ComboBoxItem)?.Content.ToString();
            
            if (selectedStatus == "Tous les statuts")
            {
                PaymentsDataGrid.ItemsSource = _viewModel.Payments;
            }
            else
            {
                var filtered = _viewModel.Payments.Where(pay => pay.Status == selectedStatus).ToList();
                PaymentsDataGrid.ItemsSource = filtered;
            }
        }

        private void MethodFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_viewModel == null || MethodFilter.SelectedItem == null) return;

            var selectedMethod = (MethodFilter.SelectedItem as ComboBoxItem)?.Content.ToString();
            
            if (selectedMethod == "Toutes les méthodes")
            {
                PaymentsDataGrid.ItemsSource = _viewModel.Payments;
            }
            else
            {
                var filtered = _viewModel.Payments.Where(pay => pay.PaymentMethod == selectedMethod).ToList();
                PaymentsDataGrid.ItemsSource = filtered;
            }
        }
    }
}
