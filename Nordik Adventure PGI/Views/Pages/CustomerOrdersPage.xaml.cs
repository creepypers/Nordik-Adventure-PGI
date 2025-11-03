using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views.Pages
{
    /// <summary>
    /// Logique d'interaction pour CustomerOrdersPage.xaml
    /// </summary>
    public partial class CustomerOrdersPage : UserControl
    {
        private ObservableCollection<CustomerOrderViewModel> _allOrders;
        private ObservableCollection<CustomerOrderViewModel> _filteredOrders;

        public CustomerOrdersPage()
        {
            InitializeComponent();
            _allOrders = new ObservableCollection<CustomerOrderViewModel>();
            _filteredOrders = new ObservableCollection<CustomerOrderViewModel>();
            
            CustomerOrdersListView.ItemsSource = _filteredOrders;
            
            LoadOrdersFromServices();
            UpdateStatistics();
            FilterOrders();
        }

        /// <summary>
        /// Méthode publique pour rafraîchir les données
        /// </summary>
        public void RefreshData()
        {
            LoadOrdersFromServices();
            UpdateStatistics();
            FilterOrders();
        }

        private void LoadOrdersFromServices()
        {
            _allOrders.Clear();
            
            try
            {
                // Obtenir toutes les ventes depuis SaleService
                var sales = SaleService.GetAllSales();
                
                foreach (var sale in sales)
                {
                    // Obtenir les informations du client
                    var customer = CustomerService.GetCustomerByName(sale.CustomerName);
                    
                    // Obtenir la facture associée si elle existe
                    var invoices = InvoiceService.GetInvoicesByCustomer(sale.CustomerName);
                    var relatedInvoice = invoices.FirstOrDefault(i => i.Sale?.SaleId == sale.SaleId);
                    
                    // Créer un ViewModel pour l'affichage
                    var orderViewModel = new CustomerOrderViewModel
                    {
                        OrderNumber = sale.SaleId,
                        CustomerName = sale.CustomerName,
                        CustomerEmail = customer?.Email ?? "",
                        CustomerPhone = customer?.Phone ?? "",
                        OrderDate = sale.Date,
                        DeliveryDate = sale.Date.AddDays(7), // Estimation de livraison à 7 jours
                        Status = GetOrderStatusFromSale(sale),
                        TotalAmount = sale.Total,
                        PaymentStatus = sale.PaymentStatus,
                        PaymentMethod = sale.PaymentMethod,
                        InvoiceNumber = relatedInvoice?.InvoiceNumber ?? "",
                        InvoiceStatus = relatedInvoice?.Status ?? "Non facturé",
                        Sale = sale,
                        Invoice = relatedInvoice,
                        Customer = customer
                    };
                    
                    _allOrders.Add(orderViewModel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des commandes: {ex.Message}", 
                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var newCount = _allOrders.Count(o => o.Status == CustomerOrderStatus.New);
                var inProgressCount = _allOrders.Count(o => o.Status == CustomerOrderStatus.InProgress);
                var completedCount = _allOrders.Count(o => o.Status == CustomerOrderStatus.Delivered);
                var monthlyRevenue = _allOrders.Where(o => o.OrderDate.Month == DateTime.Today.Month).Sum(o => o.TotalAmount);

                NewOrdersTextBlock.Text = newCount.ToString();
                InProgressOrdersTextBlock.Text = inProgressCount.ToString();
                CompletedOrdersTextBlock.Text = completedCount.ToString();
                RevenueTextBlock.Text = monthlyRevenue.ToString("C");
            }
            catch (Exception)
            {
                // En cas d'erreur, afficher des valeurs par défaut
                NewOrdersTextBlock.Text = "0";
                InProgressOrdersTextBlock.Text = "0";
                CompletedOrdersTextBlock.Text = "0";
                RevenueTextBlock.Text = "0,00 €";
            }
        }

        private void FilterOrders()
        {
            // Vérifier que les contrôles sont initialisés
            if (_filteredOrders == null || SearchTextBox == null || StatusFilterComboBox == null)
                return;

            _filteredOrders.Clear();
            
            var searchText = SearchTextBox.Text?.ToLower() ?? "";
            if (searchText == "rechercher une commande client...")
                searchText = "";

            var statusFilter = StatusFilterComboBox.SelectedItem as ComboBoxItem;
            var periodFilter = PeriodFilterComboBox?.SelectedItem as ComboBoxItem;

            foreach (var order in _allOrders)
            {
                bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                                   order.OrderNumber.ToLower().Contains(searchText) ||
                                   order.CustomerName.ToLower().Contains(searchText) ||
                                   order.CustomerEmail.ToLower().Contains(searchText);

                bool matchesStatus = statusFilter?.Content?.ToString() == "Tous les statuts" ||
                                   order.StatusDisplay == statusFilter?.Content?.ToString();

                bool matchesPeriod = true;
                if (periodFilter?.Content?.ToString() != "Toutes les périodes")
                {
                    matchesPeriod = periodFilter?.Content?.ToString() switch
                    {
                        "Aujourd'hui" => order.OrderDate.Date == DateTime.Today,
                        "Cette semaine" => order.OrderDate >= DateTime.Today.AddDays(-7),
                        "Ce mois" => order.OrderDate.Month == DateTime.Today.Month && order.OrderDate.Year == DateTime.Today.Year,
                        "Ce trimestre" => IsInCurrentQuarter(order.OrderDate),
                        _ => true
                    };
                }

                if (matchesSearch && matchesStatus && matchesPeriod)
                {
                    _filteredOrders.Add(order);
                }
            }
        }

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox.Text == "Rechercher une commande client...")
            {
                SearchTextBox.Text = "";
                SearchTextBox.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                SearchTextBox.Text = "Rechercher une commande client...";
                SearchTextBox.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_allOrders != null && _allOrders.Count > 0)
            {
                FilterOrders();
            }
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_allOrders != null && _allOrders.Count > 0)
            {
                FilterOrders();
            }
        }

        private void PeriodFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_allOrders != null && _allOrders.Count > 0)
            {
                FilterOrders();
            }
        }

        private void AddCustomerOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Ouvrir la fenêtre d'ajout de vente (qui représente une commande client)
                var addSaleWindow = new AddSaleWindow();
                if (addSaleWindow.ShowDialog() == true)
                {
                    // Recharger les données après ajout
                    LoadOrdersFromServices();
                    UpdateStatistics();
                    FilterOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'ouverture de la fenêtre d'ajout: {ex.Message}", 
                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ViewCustomerOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CustomerOrderViewModel order)
            {
                try
                {
                    // Obtenir l'historique complet du client
                    var customerHistory = CustomerService.GetCustomerHistory(order.CustomerName);
                    
                    var details = $"=== DÉTAILS DE LA COMMANDE ===\n" +
                                 $"Numéro: {order.OrderNumber}\n" +
                                 $"Client: {order.CustomerName}\n" +
                                 $"Email: {order.CustomerEmail}\n" +
                                 $"Téléphone: {order.CustomerPhone}\n" +
                                 $"Date de commande: {order.OrderDate:dd/MM/yyyy HH:mm}\n" +
                                 $"Livraison prévue: {order.DeliveryDate:dd/MM/yyyy}\n" +
                                 $"Statut: {order.StatusDisplay}\n" +
                                 $"Montant total: {order.TotalAmount:C}\n" +
                                 $"Paiement: {order.PaymentStatus} ({order.PaymentMethod})\n";

                    if (!string.IsNullOrEmpty(order.InvoiceNumber))
                    {
                        details += $"Facture: {order.InvoiceNumber} ({order.InvoiceStatus})\n";
                    }

                    if (order.Sale?.Items?.Any() == true)
                    {
                        details += "\n=== ARTICLES COMMANDÉS ===\n";
                        foreach (var item in order.Sale.Items)
                        {
                            details += $"• {item.ProductName} - Qté: {item.Quantity} - Prix: {item.UnitPrice:C}\n";
                        }
                    }

                    // Afficher l'historique récent du client
                    if (customerHistory.HasHistory)
                    {
                        details += $"\n=== HISTORIQUE CLIENT ===\n";
                        details += $"Total commandes: {customerHistory.Statistics?.TotalOrders ?? 0}\n";
                        details += $"Total achats: {customerHistory.Statistics?.TotalPurchases:C}\n";
                        details += $"Dernière commande: {customerHistory.Statistics?.LastOrderDate:dd/MM/yyyy}\n";
                    }

                    MessageBox.Show(details, "Détails de la commande client", 
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'affichage des détails: {ex.Message}", 
                                  "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditCustomerOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CustomerOrderViewModel order)
            {
                try
                {
                    if (order.Sale != null)
                    {
                        // Pour l'instant, afficher les détails de la vente pour modification manuelle
                        // TODO: Implémenter une fenêtre d'édition de vente dédiée
                        var details = $"=== MODIFICATION DE COMMANDE ===\n" +
                                     $"Numéro: {order.OrderNumber}\n" +
                                     $"Client: {order.CustomerName}\n" +
                                     $"Date: {order.OrderDate:dd/MM/yyyy}\n" +
                                     $"Statut paiement: {order.PaymentStatus}\n" +
                                     $"Méthode paiement: {order.PaymentMethod}\n" +
                                     $"Montant total: {order.TotalAmount:C}\n\n" +
                                     $"Articles:\n";

                        if (order.Sale.Items?.Any() == true)
                        {
                            foreach (var item in order.Sale.Items)
                            {
                                details += $"• {item.ProductName} - Qté: {item.Quantity} - Prix: {item.UnitPrice:C}\n";
                            }
                        }

                        details += "\nNote: La modification complète des commandes sera disponible dans une future version.";

                        MessageBox.Show(details, "Détails de la commande", 
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Impossible de modifier cette commande car les données de vente ne sont pas disponibles.", 
                                      "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'affichage des détails: {ex.Message}", 
                                  "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CreateInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CustomerOrderViewModel order)
            {
                try
                {
                    if (order.Sale != null)
                    {
                        // Vérifier si une facture existe déjà
                        if (!string.IsNullOrEmpty(order.InvoiceNumber))
                        {
                            var result = MessageBox.Show($"Une facture ({order.InvoiceNumber}) existe déjà pour cette commande.\n\nVoulez-vous l'ouvrir pour consultation?", 
                                                       "Facture existante", MessageBoxButton.YesNo, MessageBoxImage.Question);
                            if (result == MessageBoxResult.Yes)
                            {
                                // Afficher les détails de la facture existante
                                ShowInvoiceDetails(order.Invoice);
                            }
                            return;
                        }

                        // Créer une nouvelle facture
                        var invoice = InvoiceService.CreateInvoiceFromSale(order.Sale);
                        
                        MessageBox.Show($"Facture {invoice.InvoiceNumber} créée avec succès pour la commande {order.OrderNumber}.", 
                                      "Facture créée", MessageBoxButton.OK, MessageBoxImage.Information);
                        
                        // Recharger les données pour afficher la nouvelle facture
                        LoadOrdersFromServices();
                        FilterOrders();
                    }
                    else
                    {
                        MessageBox.Show("Impossible de créer une facture car les données de vente ne sont pas disponibles.", 
                                      "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la création de la facture: {ex.Message}", 
                                  "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        /// <summary>
        /// Détermine le statut de commande basé sur les données de vente
        /// </summary>
        private CustomerOrderStatus GetOrderStatusFromSale(Sale sale)
        {
            return sale.PaymentStatus switch
            {
                "En attente" => CustomerOrderStatus.New,
                "Partiellement payé" => CustomerOrderStatus.InProgress,
                "Payé" => CustomerOrderStatus.Delivered,
                _ => CustomerOrderStatus.New
            };
        }

        /// <summary>
        /// Vérifie si une date est dans le trimestre actuel
        /// </summary>
        private bool IsInCurrentQuarter(DateTime date)
        {
            var currentQuarter = (DateTime.Today.Month - 1) / 3 + 1;
            var dateQuarter = (date.Month - 1) / 3 + 1;
            return date.Year == DateTime.Today.Year && dateQuarter == currentQuarter;
        }

        /// <summary>
        /// Affiche les détails d'une facture
        /// </summary>
        private void ShowInvoiceDetails(Invoice? invoice)
        {
            if (invoice == null)
            {
                MessageBox.Show("Aucune facture à afficher.", "Information", 
                              MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var details = $"=== DÉTAILS DE LA FACTURE ===\n" +
                         $"Numéro: {invoice.InvoiceNumber}\n" +
                         $"Date: {invoice.InvoiceDate:dd/MM/yyyy}\n" +
                         $"Échéance: {invoice.DueDate:dd/MM/yyyy}\n" +
                         $"Client: {invoice.CustomerName}\n" +
                         $"Statut: {invoice.Status}\n" +
                         $"Montant: {invoice.Sale?.Total:C}\n";

            if (!string.IsNullOrEmpty(invoice.Notes))
            {
                details += $"Notes: {invoice.Notes}\n";
            }

            MessageBox.Show(details, "Détails de la facture", 
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    /// <summary>
    /// ViewModel pour l'affichage des commandes clients
    /// </summary>
    public class CustomerOrderViewModel
    {
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public CustomerOrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public string InvoiceStatus { get; set; } = string.Empty;

        // Références aux objets complets
        public Sale? Sale { get; set; }
        public Invoice? Invoice { get; set; }
        public Customer? Customer { get; set; }

        public string StatusDisplay => Status switch
        {
            CustomerOrderStatus.New => "Nouvelle",
            CustomerOrderStatus.InProgress => "En cours",
            CustomerOrderStatus.Ready => "Prête",
            CustomerOrderStatus.Delivered => "Livrée",
            CustomerOrderStatus.Cancelled => "Annulée",
            _ => "Inconnu"
        };
    }

    public enum CustomerOrderStatus
    {
        New,
        InProgress,
        Ready,
        Delivered,
        Cancelled
    }
}