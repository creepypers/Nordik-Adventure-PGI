using System;
using System.Collections.Generic;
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
            
            _interactions = new ObservableCollection<CustomerInteraction>();
            _customers = new ObservableCollection<Customer>();
            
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
                var allInteractions = CustomerInteractionService.GetAllInteractions().OrderByDescending(i => i.Date).ToList();

                _interactions.Clear();
                foreach (var interaction in allInteractions)
                {
                    _interactions.Add(interaction);
                }

                InteractionsGrid.ItemsSource = _interactions;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des interactions: {ex.Message}", 
                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetCustomerNameById(string customerId)
        {
            if (int.TryParse(customerId, out int id))
            {
                var customer = CustomerService.GetCustomerById(id);
                return customer?.Name ?? customerId;
            }
            return customerId;
        }

        private void LoadCustomerFilter()
        {
            try
            {
                var customers = CustomerService.GetAllCustomers();
                
                _customers.Clear();
                foreach (var customer in customers)
                {
                    _customers.Add(customer);
                }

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
            var allInteractions = CustomerInteractionService.GetAllInteractions();
            
            // Compter les interactions par type
            var callsCount = allInteractions.Count(i => 
                i.Type.Equals("Appel", StringComparison.OrdinalIgnoreCase) || 
                i.Type.Equals("Call", StringComparison.OrdinalIgnoreCase));
                
            var emailsCount = allInteractions.Count(i => 
                i.Type.Equals("Courriel", StringComparison.OrdinalIgnoreCase) || 
                i.Type.Equals("Email", StringComparison.OrdinalIgnoreCase));
                
            var meetingsCount = allInteractions.Count(i => 
                i.Type.Equals("Rencontre", StringComparison.OrdinalIgnoreCase) || 
                i.Type.Equals("Meeting", StringComparison.OrdinalIgnoreCase));
                
            var totalCount = allInteractions.Count;

            // Mettre à jour les cartes de statistiques
            if (CallsCard != null) CallsCard.Value = callsCount.ToString();
            if (EmailsCard != null) EmailsCard.Value = emailsCount.ToString();
            if (MeetingsCard != null) MeetingsCard.Value = meetingsCount.ToString();
            if (TotalCard != null) TotalCard.Value = totalCount.ToString();
        }

        private void SetupEventHandlers()
        {
            SearchTextBox.TextChanged += OnSearchTextChanged;
            TypeFilterComboBox.SelectionChanged += OnFilterChanged;
            CustomerFilterComboBox.SelectionChanged += OnFilterChanged;
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OnFilterChanged(object sender, SelectionChangedEventArgs e)
        {
            // Mettre à jour les filtres actuels
            var selectedTypeItem = TypeFilterComboBox.SelectedItem as ComboBoxItem;
            _lastTypeFilter = selectedTypeItem?.Content.ToString() ?? "Tous les types";
            
            var selectedCustomerItem = CustomerFilterComboBox.SelectedItem as ComboBoxItem;
            _lastCustomerFilter = selectedCustomerItem?.Content.ToString() ?? "Tous les clients";
            
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var searchText = SearchTextBox.Text?.Trim() ?? string.Empty;
            
            if (searchText == _lastSearchText && _lastTypeFilter == "Tous les types" && _lastCustomerFilter == "Tous les clients")
            {
                 // Optimization: skip if nothing changed
            }
                
            _lastSearchText = searchText;

            try
            {
                var allInteractions = CustomerInteractionService.GetAllInteractions();

                var filteredInteractions = allInteractions.Where(interaction =>
                {
                    bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                        interaction.Subject.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        interaction.Notes.Contains(searchText, StringComparison.OrdinalIgnoreCase) || // Description -> Notes
                        interaction.CustomerId.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        interaction.CreatedBy.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        GetCustomerNameById(interaction.CustomerId.ToString()).Contains(searchText, StringComparison.OrdinalIgnoreCase);

                    bool matchesType = _lastTypeFilter == "Tous les types" || 
                                      interaction.Type.Equals(_lastTypeFilter, StringComparison.OrdinalIgnoreCase);

                    bool matchesCustomer = _lastCustomerFilter == "Tous les clients" || 
                                          GetSelectedCustomerId() == null ||
                                          interaction.CustomerId.ToString().Equals(GetSelectedCustomerId(), StringComparison.OrdinalIgnoreCase);

                    return matchesSearch && matchesType && matchesCustomer;
                }).OrderByDescending(i => i.Date).ToList();

                _interactions.Clear();
                foreach (var interaction in filteredInteractions)
                {
                    _interactions.Add(interaction);
                }
                
                UpdateFilteredStatistics(filteredInteractions);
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
            var callsCount = filteredInteractions.Count(i => 
                i.Type.Equals("Appel", StringComparison.OrdinalIgnoreCase) || 
                i.Type.Equals("Call", StringComparison.OrdinalIgnoreCase));
                
            var emailsCount = filteredInteractions.Count(i => 
                i.Type.Equals("Courriel", StringComparison.OrdinalIgnoreCase) || 
                i.Type.Equals("Email", StringComparison.OrdinalIgnoreCase));
                
            var meetingsCount = filteredInteractions.Count(i => 
                i.Type.Equals("Rencontre", StringComparison.OrdinalIgnoreCase) || 
                i.Type.Equals("Meeting", StringComparison.OrdinalIgnoreCase));
                
            var totalCount = filteredInteractions.Count;

            // Mettre à jour les cartes de statistiques avec les données filtrées
            if (CallsCard != null) CallsCard.Value = callsCount.ToString();
            if (EmailsCard != null) EmailsCard.Value = emailsCount.ToString();
            if (MeetingsCard != null) MeetingsCard.Value = meetingsCount.ToString();
            if (TotalCard != null) TotalCard.Value = totalCount.ToString();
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
                CustomerInteractionService.AddInteraction(window.Interaction); // InteractionService -> CustomerInteractionService
                
                LoadData();
                
                MessageBox.Show("Interaction créée avec succès!", "Succès", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CustomerNameBlock_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is TextBlock textBlock && textBlock.DataContext is CustomerInteraction interaction)
            {
                textBlock.Text = GetCustomerNameById(interaction.CustomerId.ToString());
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
                    // InteractionService.DeleteInteraction(selectedInteraction.InteractionId); // Not implemented yet
                    MessageBox.Show("Suppression non implémentée dans le service.", "Information",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    LoadData();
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
                MessageBox.Show($"Édition d'interaction non implémentée.\n\nDétails:\nID: {selectedInteraction.InteractionId}\nClient: {GetCustomerNameById(selectedInteraction.CustomerId.ToString())}\nType: {selectedInteraction.Type}\nSujet: {selectedInteraction.Subject}",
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
