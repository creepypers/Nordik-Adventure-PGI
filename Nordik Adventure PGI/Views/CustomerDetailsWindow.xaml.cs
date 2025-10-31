using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;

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
            var window = new AddInteractionWindow(customers, _customer.CustomerId);
            if (window.ShowDialog() == true && window.Interaction != null)
            {
                // L'interaction a déjà été ajoutée dans la fenêtre
                // Pas besoin de l'ajouter à nouveau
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
                    _customer.Interactions.Remove(interaction);
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
