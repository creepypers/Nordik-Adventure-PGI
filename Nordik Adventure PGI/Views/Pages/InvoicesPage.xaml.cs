using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class InvoicesPage : UserControl, INotifyPropertyChanged
    {
        private ObservableCollection<Invoice> _invoices;
        private ObservableCollection<Invoice> _filteredInvoices;
        private string _lastSearchText = string.Empty;
        private string _lastStatusFilter = "Tous les statuts";

        public ObservableCollection<Invoice> Invoices
        {
            get => _invoices;
            set => SetProperty(ref _invoices, value);
        }

        public ObservableCollection<Invoice> FilteredInvoices
        {
            get => _filteredInvoices;
            set => SetProperty(ref _filteredInvoices, value);
        }

        // Propriétés calculées pour les cartes récapitulatives
        public int PaidInvoicesCount => Invoices.Count(i => i.Status == "Payé");
        public int UnpaidInvoicesCount => Invoices.Count(i => i.Status != "Payé");
        public decimal TotalInvoicesAmount => Invoices.Sum(i => i.Sale?.Total ?? 0);

        public InvoicesPage()
        {
            InitializeComponent();
            
            _invoices = new ObservableCollection<Invoice>();
            _filteredInvoices = new ObservableCollection<Invoice>();
            
            DataContext = this;
            Loaded += InvoicesPage_Loaded;
        }

        private void InvoicesPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadInvoices();
            InvoicesDataGrid.SelectionChanged += InvoicesDataGrid_SelectionChanged;
        }

        private void LoadInvoices()
        {
            try
            {
                var invoices = InvoiceService.GetAllInvoices().OrderByDescending(i => i.InvoiceDate).ToList();
                
                Invoices.Clear();
                FilteredInvoices.Clear();
                foreach (var invoice in invoices)
                {
                    Invoices.Add(invoice);
                    FilteredInvoices.Add(invoice);
                }

                // Mettre à jour le DataGrid
                InvoicesDataGrid.ItemsSource = FilteredInvoices;
                
                // Notifier les changements pour les propriétés calculées
                OnPropertyChanged(nameof(PaidInvoicesCount));
                OnPropertyChanged(nameof(UnpaidInvoicesCount));
                OnPropertyChanged(nameof(TotalInvoicesAmount));
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des factures: {ex.Message}", 
                              "Erreur", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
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
                LoadInvoices();
                MessageBox.Show("Facture ajoutée avec succès !", 
                              "Succès", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
        }

        private void CreateInvoiceFromSale_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Obtenir la liste des ventes non facturées
                var sales = SaleService.GetAllSales();
                var existingInvoices = InvoiceService.GetAllInvoices();
                var invoicedSaleIds = existingInvoices.Where(i => i.Sale != null)
                                                    .Select(i => i.Sale!.SaleId)
                                                    .ToHashSet();
                
                var uninvoicedSales = sales.Where(s => !invoicedSaleIds.Contains(s.SaleId)).ToList();
                
                if (!uninvoicedSales.Any())
                {
                    MessageBox.Show("Aucune vente non facturée disponible.", 
                                  "Information", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Information);
                    return;
                }

                // Pour la démonstration, prendre la première vente non facturée
                var saleToInvoice = uninvoicedSales.First();
                var newInvoice = InvoiceService.CreateInvoiceFromSale(saleToInvoice);
                
                LoadInvoices();
                MessageBox.Show($"Facture {newInvoice.InvoiceNumber} créée avec succès pour la vente {saleToInvoice.SaleId}!", 
                              "Succès", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erreur lors de la création de la facture: {ex.Message}", 
                              "Erreur", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        private void ViewSelected_Click(object sender, RoutedEventArgs e)
        {
            if (InvoicesDataGrid.SelectedItem is Invoice invoice)
            {
                // Obtenir les informations détaillées du client
                var customer = CustomerService.GetCustomerByName(invoice.CustomerName);
                var customerInfo = customer != null 
                    ? $"Adresse: {customer.Address}\nTéléphone: {customer.Phone}\nEmail: {customer.Email}"
                    : "Informations client non disponibles";

                MessageBox.Show($"Détails de la facture:\n\n" +
                              $"N°: {invoice.InvoiceNumber}\n" +
                              $"Client: {invoice.CustomerName}\n" +
                              $"Date: {invoice.InvoiceDate:dd/MM/yyyy}\n" +
                              $"Échéance: {invoice.DueDate:dd/MM/yyyy}\n" +
                              $"Montant: {invoice.Sale?.Total:C}\n" +
                              $"Statut: {invoice.Status}\n\n" +
                              $"{customerInfo}\n\n" +
                              $"Notes: {invoice.Notes}",
                              "Détails de la facture",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedStatus = (StatusFilter.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Tous les statuts";
            _lastStatusFilter = selectedStatus;
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var searchText = SearchBox.Text?.Trim() ?? string.Empty;
            
            if (searchText == _lastSearchText && _lastStatusFilter == "Tous les statuts") // Simplified check
            {
                // If search text changed, we continue. If only status changed, we continue.
                // But if neither changed (re-entry), we might want to skip.
                // However, simpler logic is safer here.
            }
                
            _lastSearchText = searchText;

            try
            {
                var filtered = Invoices.Where(invoice => 
                    (string.IsNullOrEmpty(searchText) || 
                     invoice.InvoiceNumber.ToLower().Contains(searchText.ToLower()) ||
                     invoice.CustomerName.ToLower().Contains(searchText.ToLower()) ||
                     invoice.Status.ToLower().Contains(searchText.ToLower())) &&
                    (_lastStatusFilter == "Tous les statuts" || 
                     invoice.Status == MapStatusFilter(_lastStatusFilter))
                ).OrderByDescending(i => i.InvoiceDate).ToList();

                FilteredInvoices.Clear();
                foreach (var invoice in filtered)
                {
                    FilteredInvoices.Add(invoice);
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors du filtrage: {ex.Message}");
            }
        }

        private string MapStatusFilter(string selectedStatus)
        {
            return selectedStatus switch
            {
                "Payée" => "Payé", // Fixed to match model status "Payé"
                "Non payée" => "En attente", // Assuming "En attente" is the status for unpaid
                "En retard" => "En retard", // Need to check if this status exists or is calculated
                _ => selectedStatus
            };
        }

        #region INotifyPropertyChanged Implementation

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        #endregion
    }
}
