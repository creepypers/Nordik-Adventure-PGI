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
            var window = new AddInteractionWindow(_customer.CustomerId);
            if (window.ShowDialog() == true && window.Interaction != null)
            {
                _customer.Interactions.Add(window.Interaction);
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
