using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.ViewModels;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class InvoicesPage : UserControl
    {
        private FinancialDashboardViewModel? _viewModel;

        public InvoicesPage()
        {
            InitializeComponent();
            Loaded += InvoicesPage_Loaded;
        }

        private void InvoicesPage_Loaded(object sender, RoutedEventArgs e)
        {
            // Récupérer le ViewModel du parent (FinancialDashboardView)
            var window = Window.GetWindow(this);
            if (window?.DataContext is FinancialDashboardViewModel viewModel)
            {
                _viewModel = viewModel;
                DataContext = _viewModel;
            }
            
            // Gérer la sélection
            InvoicesDataGrid.SelectionChanged += InvoicesDataGrid_SelectionChanged;
        }

        private void InvoicesDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var hasSelection = InvoicesDataGrid.SelectedItem != null;
            ViewSelectedButton.IsEnabled = hasSelection;
            
            if (InvoicesDataGrid.SelectedItem is Invoice invoice)
            {
                SelectionInfo.Text = $"Facture sélectionnée: {invoice.InvoiceNumber} - {invoice.CustomerName}";
            }
            else
            {
                SelectionInfo.Text = "Sélectionnez une facture pour voir les détails";
            }
        }

        private void AddInvoice_Click(object sender, RoutedEventArgs e)
        {
            OpenAddInvoiceWindow();
        }

        private void AddInvoiceFromActions_Click(object sender, RoutedEventArgs e)
        {
            OpenAddInvoiceWindow();
        }

        private void OpenAddInvoiceWindow()
        {
            var addInvoiceWindow = new AddInvoiceWindow();
            addInvoiceWindow.Owner = Window.GetWindow(this);
            
            if (addInvoiceWindow.ShowDialog() == true)
            {
                // Actualiser la liste des factures si nécessaire
                MessageBox.Show("Facture ajoutée avec succès ! La liste sera actualisée.", 
                              "Succès", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
        }

        private void ViewSelected_Click(object sender, RoutedEventArgs e)
        {
            if (InvoicesDataGrid.SelectedItem is Invoice invoice)
            {
                MessageBox.Show($"Détails de la facture:\n\n" +
                              $"N°: {invoice.InvoiceNumber}\n" +
                              $"Client: {invoice.CustomerName}\n" +
                              $"Date: {invoice.InvoiceDate:dd/MM/yyyy}\n" +
                              $"Échéance: {invoice.DueDate:dd/MM/yyyy}\n" +
                              $"Montant: {invoice.Sale?.Total:C}\n" +
                              $"Statut: {invoice.Status}",
                              "Détails de la facture",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_viewModel == null) return;

            var searchText = SearchBox.Text.ToLower();
            var filtered = _viewModel.Invoices.Where(inv =>
                inv.InvoiceNumber.ToLower().Contains(searchText) ||
                inv.CustomerName.ToLower().Contains(searchText)
            ).ToList();

            InvoicesDataGrid.ItemsSource = filtered;
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_viewModel == null || StatusFilter.SelectedItem == null) return;

            var selectedStatus = (StatusFilter.SelectedItem as ComboBoxItem)?.Content.ToString();
            
            if (selectedStatus == "Tous les statuts")
            {
                InvoicesDataGrid.ItemsSource = _viewModel.Invoices;
            }
            else
            {
                var filtered = _viewModel.Invoices.Where(inv => inv.Status == selectedStatus).ToList();
                InvoicesDataGrid.ItemsSource = filtered;
            }
        }
    }
}
