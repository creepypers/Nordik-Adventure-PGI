using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Nordik_Adventure_PGI.Views.Pages
{
    /// <summary>
    /// Logique d'interaction pour CustomerOrdersPage.xaml
    /// </summary>
    public partial class CustomerOrdersPage : UserControl
    {
        private ObservableCollection<CustomerOrder> _allOrders;
        private ObservableCollection<CustomerOrder> _filteredOrders;

        public CustomerOrdersPage()
        {
            InitializeComponent();
            _allOrders = new ObservableCollection<CustomerOrder>();
            _filteredOrders = new ObservableCollection<CustomerOrder>();
            
            CustomerOrdersListView.ItemsSource = _filteredOrders;
            
            LoadSampleData();
            UpdateStatistics();
            FilterOrders();
        }

        private void LoadSampleData()
        {
            _allOrders.Clear();
            
            // Ajouter des données d'exemple
            _allOrders.Add(new CustomerOrder
            {
                OrderNumber = "CO-2025-001",
                CustomerName = "Jean Dupont",
                OrderDate = DateTime.Today.AddDays(-2),
                DeliveryDate = DateTime.Today.AddDays(3),
                Status = CustomerOrderStatus.New,
                TotalAmount = 850.00m
            });

            _allOrders.Add(new CustomerOrder
            {
                OrderNumber = "CO-2025-002",
                CustomerName = "Marie Martin",
                OrderDate = DateTime.Today.AddDays(-5),
                DeliveryDate = DateTime.Today.AddDays(1),
                Status = CustomerOrderStatus.InProgress,
                TotalAmount = 1200.00m
            });

            _allOrders.Add(new CustomerOrder
            {
                OrderNumber = "CO-2025-003",
                CustomerName = "Pierre Durand",
                OrderDate = DateTime.Today.AddDays(-1),
                DeliveryDate = DateTime.Today.AddDays(7),
                Status = CustomerOrderStatus.New,
                TotalAmount = 650.00m
            });

            _allOrders.Add(new CustomerOrder
            {
                OrderNumber = "CO-2025-004",
                CustomerName = "Sophie Leroy",
                OrderDate = DateTime.Today.AddDays(-10),
                DeliveryDate = DateTime.Today.AddDays(-2),
                Status = CustomerOrderStatus.Delivered,
                TotalAmount = 2100.00m
            });

            _allOrders.Add(new CustomerOrder
            {
                OrderNumber = "CO-2025-005",
                CustomerName = "Luc Bernard",
                OrderDate = DateTime.Today.AddDays(-3),
                DeliveryDate = DateTime.Today,
                Status = CustomerOrderStatus.Ready,
                TotalAmount = 950.00m
            });
        }

        private void UpdateStatistics()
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

            foreach (var order in _allOrders)
            {
                bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                                   order.OrderNumber.ToLower().Contains(searchText) ||
                                   order.CustomerName.ToLower().Contains(searchText);

                bool matchesStatus = statusFilter?.Content?.ToString() == "Tous les statuts" ||
                                   order.StatusDisplay == statusFilter?.Content?.ToString();

                if (matchesSearch && matchesStatus)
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
            MessageBox.Show("Fonctionnalité d'ajout de commande client à implémenter", "Information", 
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ViewCustomerOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CustomerOrder order)
            {
                var details = $"Commande: {order.OrderNumber}\n" +
                             $"Client: {order.CustomerName}\n" +
                             $"Date: {order.OrderDate:dd/MM/yyyy}\n" +
                             $"Livraison: {order.DeliveryDate:dd/MM/yyyy}\n" +
                             $"Statut: {order.StatusDisplay}\n" +
                             $"Montant: {order.TotalAmount:C}";

                MessageBox.Show(details, "Détails de la commande client", 
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void EditCustomerOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CustomerOrder order)
            {
                MessageBox.Show($"Modification de la commande {order.OrderNumber} à implémenter", 
                              "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CreateInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CustomerOrder order)
            {
                MessageBox.Show($"Création de facture pour la commande {order.OrderNumber} à implémenter", 
                              "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    // Modèle pour les commandes clients
    public class CustomerOrder
    {
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public CustomerOrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }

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