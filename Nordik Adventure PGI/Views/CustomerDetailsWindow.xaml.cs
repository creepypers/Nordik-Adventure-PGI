using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views
{
    public partial class CustomerDetailsWindow : Window
    {
        private readonly Customer _customer;

        public CustomerDetailsWindow(Customer customer)
        {
            InitializeComponent();
            _customer = customer;
            DataContext = _customer;
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddEditCustomerWindow(_customer);
            window.ShowDialog();
        }

        private void AddInteraction_Click(object sender, RoutedEventArgs e)
        {
            // Créer une collection temporaire avec juste ce client
            var customers = new System.Collections.ObjectModel.ObservableCollection<Customer> { _customer };
            var window = new AddInteractionWindow(customers, _customer.CustomerId.ToString());
            if (window.ShowDialog() == true && window.Interaction != null)
            {
                try
                {
                    // Ajouter l'interaction au service
                    CustomerInteractionService.AddInteraction(window.Interaction);
                    
                    // Ajouter l'interaction à la collection du client
                    _customer.Interactions.Add(window.Interaction);
                    
                    // Mettre à jour les propriétés de rating calculées
                    if (_customer.Interactions.Any(i => i.Rating.HasValue))
                    {
                        _customer.Rating = (int)Math.Round(_customer.Interactions.Where(i => i.Rating.HasValue).Average(i => i.Rating.Value));
                        CustomerService.UpdateCustomer(_customer);
                    }
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'ajout de l'interaction: {ex.Message}", "Erreur", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteInteraction_Click(object sender, RoutedEventArgs e)
        {
            if (((Button)sender).DataContext is CustomerInteraction interaction)
            {
                var result = MessageBox.Show(
                    "Êtes-vous sûr de vouloir supprimer cette interaction?",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Supprimer du service
                        CustomerInteractionService.DeleteInteraction(interaction.InteractionId);
                        
                        // Supprimer de la collection du client
                        _customer.Interactions.Remove(interaction);
                        
                        // Mettre à jour les propriétés de rating calculées
                        if (_customer.Interactions.Any(i => i.Rating.HasValue))
                        {
                            _customer.Rating = (int)Math.Round(_customer.Interactions.Where(i => i.Rating.HasValue).Average(i => i.Rating.Value));
                            CustomerService.UpdateCustomer(_customer);
                        }
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show($"Erreur lors de la suppression de l'interaction: {ex.Message}", "Erreur", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
