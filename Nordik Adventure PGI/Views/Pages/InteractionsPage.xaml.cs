using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class InteractionsPage : Page
    {
        private ObservableCollection<CustomerInteraction> _interactions;
        private ObservableCollection<Customer> _customers;
        private string _lastSearchText = string.Empty;
        private string _lastTypeFilter = "Tous les types";
        private string _lastCustomerFilter = "Tous les clients";

        public InteractionsPage()
        {
            InitializeComponent();
            
            // Utiliser les collections optimisées
            _interactions = PerformanceOptimizationService.CreateOptimizedCollection<CustomerInteraction>();
            _customers = PerformanceOptimizationService.CreateOptimizedCollection<Customer>();
            
            LoadData();
            SetupEventHandlers();
        }

        private void LoadData()
        {
            LoadInteractions();
            LoadCustomerFilter();
            UpdateStatistics();
        }

        public void RefreshData()
        {
            LoadData();
            
            // Réinitialiser les filtres
            SearchTextBox.Text = string.Empty;
            TypeFilterComboBox.SelectedIndex = 0;
            CustomerFilterComboBox.SelectedIndex = 0;
        }

        private void LoadInteractions()
        {
            try
            {
                // Utiliser le cache pour améliorer les performances
                var allInteractions = PerformanceOptimizationService.CacheManager.GetOrSet(
                    "AllInteractions",
                    () => InteractionService.GetAllInteractions().OrderByDescending(i => i.Date).ToList());

                // Mettre à jour la collection de manière optimisée
                PerformanceOptimizationService.UpdateCollectionOptimized(_interactions, allInteractions);

                InteractionsGrid.ItemsSource = _interactions;
                
                System.Diagnostics.Debug.WriteLine($"InteractionsPage: {allInteractions.Count} interactions chargées (optimisé)");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des interactions: {ex.Message}", 
                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetCustomerNameById(string customerId)
        {
            var customer = CustomerService.GetCustomerById(customerId);
            return customer?.Name ?? customerId;
        }

        private void LoadCustomerFilter()
        {
            try
            {
                // Utiliser le cache pour les clients
                var customers = PerformanceOptimizationService.CacheManager.GetOrSet(
                    "AllCustomers",
                    () => CustomerService.GetAllCustomers());
                
                // Mettre à jour la collection de manière optimisée
                PerformanceOptimizationService.UpdateCollectionOptimized(_customers, customers);

                CustomerFilterComboBox.Items.Clear();
                CustomerFilterComboBox.Items.Add(new ComboBoxItem { Content = "Tous les clients", IsSelected = true });
                
                foreach (var customer in customers)
                {
                    CustomerFilterComboBox.Items.Add(new ComboBoxItem { Content = customer.Name, Tag = customer.CustomerId });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors du chargement des clients: {ex.Message}");
            }
        }

        private void UpdateStatistics()
        {
            var allInteractions = InteractionService.GetAllInteractions();
            
            // Compter les interactions par type
            var callsCount = allInteractions.Count(i => i.Type.Equals("Appel", StringComparison.OrdinalIgnoreCase));
            var emailsCount = allInteractions.Count(i => i.Type.Equals("Courriel", StringComparison.OrdinalIgnoreCase));
            var meetingsCount = allInteractions.Count(i => i.Type.Equals("Rencontre", StringComparison.OrdinalIgnoreCase));
            var totalCount = allInteractions.Count;

            // Mettre à jour les cartes de statistiques
            CallsCard.Value = callsCount.ToString();
            EmailsCard.Value = emailsCount.ToString();
            MeetingsCard.Value = meetingsCount.ToString();
            TotalCard.Value = totalCount.ToString();
        }

        private void SetupEventHandlers()
        {
            SearchTextBox.TextChanged += OnSearchTextChanged;
            TypeFilterComboBox.SelectionChanged += OnFilterChanged;
            CustomerFilterComboBox.SelectionChanged += OnFilterChanged;
        }

        private async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            await ApplyFiltersAsync();
        }

        private async void OnFilterChanged(object sender, SelectionChangedEventArgs e)
        {
            // Mettre à jour les filtres actuels
            var selectedTypeItem = TypeFilterComboBox.SelectedItem as ComboBoxItem;
            _lastTypeFilter = selectedTypeItem?.Content.ToString() ?? "Tous les types";
            
            var selectedCustomerItem = CustomerFilterComboBox.SelectedItem as ComboBoxItem;
            _lastCustomerFilter = selectedCustomerItem?.Content.ToString() ?? "Tous les clients";
            
            await ApplyFiltersAsync();
        }

        private async Task ApplyFiltersAsync()
        {
            var searchText = SearchTextBox.Text?.Trim() ?? string.Empty;
            
            // Éviter les filtres redondants
            if (searchText == _lastSearchText)
                return;
                
            _lastSearchText = searchText;

            try
            {
                // Obtenir toutes les interactions depuis le cache
                var allInteractions = PerformanceOptimizationService.CacheManager.GetOrSet(
                    "AllInteractions",
                    () => InteractionService.GetAllInteractions());

                // Utiliser la recherche avec debouncing pour optimiser les performances
                var searchFiltered = await PerformanceOptimizationService.DebouncedSearch(
                    "InteractionsPage_Search",
                    searchText,
                    allInteractions,
                    (interaction, search) => 
                        interaction.Subject.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        interaction.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        interaction.CustomerId.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        interaction.CreatedBy.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        GetCustomerNameById(interaction.CustomerId).Contains(search, StringComparison.OrdinalIgnoreCase));

                // Appliquer les autres filtres de manière optimisée
                var filteredInteractions = PerformanceOptimizationService.ApplyFiltersOptimized(
                    searchFiltered,
                    interaction => _lastTypeFilter == "Tous les types" || 
                                  interaction.Type.Equals(_lastTypeFilter, StringComparison.OrdinalIgnoreCase),
                    interaction => _lastCustomerFilter == "Tous les clients" || 
                                  GetSelectedCustomerId() == null ||
                                  interaction.CustomerId.Equals(GetSelectedCustomerId(), StringComparison.OrdinalIgnoreCase));

                var resultList = filteredInteractions.OrderByDescending(i => i.Date).ToList();

                // Mettre à jour la collection de manière optimisée sur le thread UI
                PerformanceOptimizationService.ExecuteOnUIThread(() =>
                {
                    PerformanceOptimizationService.UpdateCollectionOptimized(_interactions, resultList);
                    UpdateFilteredStatistics(resultList);
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors du filtrage des interactions: {ex.Message}");
            }
        }

        private string GetSelectedCustomerId()
        {
            var selectedCustomerItem = CustomerFilterComboBox.SelectedItem as ComboBoxItem;
            return selectedCustomerItem?.Tag?.ToString();
        }

        private void UpdateFilteredStatistics(List<CustomerInteraction> filteredInteractions)
        {
            // Compter les interactions filtrées par type
            var callsCount = filteredInteractions.Count(i => i.Type.Equals("Appel", StringComparison.OrdinalIgnoreCase));
            var emailsCount = filteredInteractions.Count(i => i.Type.Equals("Courriel", StringComparison.OrdinalIgnoreCase));
            var meetingsCount = filteredInteractions.Count(i => i.Type.Equals("Rencontre", StringComparison.OrdinalIgnoreCase));
            var totalCount = filteredInteractions.Count;

            // Mettre à jour les cartes de statistiques avec les données filtrées
            CallsCard.Value = callsCount.ToString();
            EmailsCard.Value = emailsCount.ToString();
            MeetingsCard.Value = meetingsCount.ToString();
            TotalCard.Value = totalCount.ToString();
        }

        private void AddInteraction_Click(object sender, RoutedEventArgs e)
        {
            var customers = CustomerService.GetAllCustomers();
            if (customers.Count == 0)
            {
                MessageBox.Show("Aucun client disponible. Veuillez d'abord créer un client.", 
                    "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Convertir en ObservableCollection pour la fenêtre
            var customersCollection = new ObservableCollection<Customer>(customers);
            var window = new AddInteractionWindow(customersCollection);
            
            if (window.ShowDialog() == true && window.Interaction != null)
            {
                // Sauvegarder l'interaction via le service
                InteractionService.CreateInteraction(window.Interaction);
                
                // Invalider le cache et recharger les données
                PerformanceOptimizationService.CacheManager.InvalidateCache("AllInteractions");
                LoadData();
                
                MessageBox.Show("Interaction créée avec succès!", "Succès", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CustomerNameBlock_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is TextBlock textBlock && textBlock.DataContext is CustomerInteraction interaction)
            {
                textBlock.Text = GetCustomerNameById(interaction.CustomerId);
            }
        }

        private void InteractionsGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            EditSelectedInteraction();
        }

        private void EditInteraction_Click(object sender, RoutedEventArgs e)
        {
            EditSelectedInteraction();
        }

        private void DeleteInteraction_Click(object sender, RoutedEventArgs e)
        {
            if (InteractionsGrid.SelectedItem is CustomerInteraction selectedInteraction)
            {
                var result = MessageBox.Show(
                    $"Êtes-vous sûr de vouloir supprimer l'interaction '{selectedInteraction.Subject}' ?",
                    "Confirmation de suppression",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    InteractionService.DeleteInteraction(selectedInteraction.InteractionId);
                    
                    // Invalider le cache et recharger
                    PerformanceOptimizationService.CacheManager.InvalidateCache("AllInteractions");
                    LoadData();
                    MessageBox.Show("Interaction supprimée avec succès!", "Succès",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void ViewCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (InteractionsGrid.SelectedItem is CustomerInteraction selectedInteraction)
            {
                var customer = CustomerService.GetCustomerById(selectedInteraction.CustomerId);
                if (customer != null)
                {
                    MessageBox.Show($"Client: {customer.Name}\nEmail: {customer.Email}\nTéléphone: {customer.Phone}",
                        "Informations client", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void EditSelectedInteraction()
        {
            if (InteractionsGrid.SelectedItem is CustomerInteraction selectedInteraction)
            {
                // Pour l'édition, nous pourrions créer une nouvelle fenêtre ou réutiliser AddInteractionWindow
                // Pour l'instant, affichons les détails
                MessageBox.Show($"Édition d'interaction non implémentée.\n\nDétails:\nID: {selectedInteraction.InteractionId}\nClient: {GetCustomerNameById(selectedInteraction.CustomerId)}\nType: {selectedInteraction.Type}\nSujet: {selectedInteraction.Subject}",
                    "Détails de l'interaction", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    // Convertisseur pour comparer les ratings avec un seuil
    public class RatingComparisonConverter : IValueConverter
    {
        public static readonly RatingComparisonConverter Instance = new();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal rating && parameter is string thresholdStr)
            {
                if (decimal.TryParse(thresholdStr, out decimal threshold))
                {
                    return rating < threshold;
                }
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
