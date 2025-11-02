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
        public int PaidInvoicesCount => Invoices.Count(i => i.Status == "Payée");
        public int UnpaidInvoicesCount => Invoices.Count(i => i.Status != "Payée");
        public decimal TotalInvoicesAmount => Invoices.Sum(i => i.Sale?.Total ?? 0);

        public InvoicesPage()
        {
            InitializeComponent();
            
            // Utiliser les collections optimisées
            _invoices = PerformanceOptimizationService.CreateOptimizedCollection<Invoice>();
            _filteredInvoices = PerformanceOptimizationService.CreateOptimizedCollection<Invoice>();
            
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
                // Utiliser le cache pour améliorer les performances
                var invoices = PerformanceOptimizationService.CacheManager.GetOrSet(
                    "AllInvoices",
                    () => InvoiceService.GetAllInvoices().OrderByDescending(i => i.InvoiceDate).ToList());
                
                // Mettre à jour les collections de manière optimisée
                PerformanceOptimizationService.UpdateCollectionOptimized(Invoices, invoices);
                PerformanceOptimizationService.UpdateCollectionOptimized(FilteredInvoices, invoices);

                // Mettre à jour le DataGrid
                InvoicesDataGrid.ItemsSource = FilteredInvoices;
                
                // Notifier les changements pour les propriétés calculées
                OnPropertyChanged(nameof(PaidInvoicesCount));
                OnPropertyChanged(nameof(UnpaidInvoicesCount));
                OnPropertyChanged(nameof(TotalInvoicesAmount));
                
                System.Diagnostics.Debug.WriteLine($"InvoicesPage: {invoices.Count} factures chargées (optimisé)");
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
                // Invalider le cache et recharger les factures après ajout
                PerformanceOptimizationService.CacheManager.InvalidateCache("AllInvoices");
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
                
                // Invalider le cache et recharger
                PerformanceOptimizationService.CacheManager.InvalidateCache("AllInvoices");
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

        private async void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            await ApplyFiltersAsync();
        }

        private async void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedStatus = (StatusFilter.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Tous les statuts";
            _lastStatusFilter = selectedStatus;
            await ApplyFiltersAsync();
        }

        private async Task ApplyFiltersAsync()
        {
            var searchText = SearchBox.Text?.Trim() ?? string.Empty;
            
            // Éviter les filtres redondants
            if (searchText == _lastSearchText)
                return;
                
            _lastSearchText = searchText;

            try
            {
                // Utiliser la recherche avec debouncing pour optimiser les performances
                var filteredInvoices = await PerformanceOptimizationService.DebouncedSearch(
                    "InvoicesPage_Search",
                    searchText,
                    Invoices,
                    (invoice, search) => 
                        invoice.InvoiceNumber.ToLower().Contains(search) ||
                        invoice.CustomerName.ToLower().Contains(search) ||
                        invoice.Status.ToLower().Contains(search));

                // Appliquer le filtre de statut
                var statusFiltered = PerformanceOptimizationService.ApplyFiltersOptimized(
                    filteredInvoices,
                    invoice => _lastStatusFilter == "Tous les statuts" || 
                              invoice.Status == MapStatusFilter(_lastStatusFilter));

                // Mettre à jour la collection de manière optimisée sur le thread UI
                PerformanceOptimizationService.ExecuteOnUIThread(() =>
                {
                    PerformanceOptimizationService.UpdateCollectionOptimized(
                        FilteredInvoices, 
                        statusFiltered.OrderByDescending(i => i.InvoiceDate));
                });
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
                "Payée" => "Payée",
                "Non payée" => "Non payée",
                "En retard" => "En retard",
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
