using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddInteractionWindow : Window
    {
        public CustomerInteraction? Interaction { get; private set; }
        private readonly ObservableCollection<Customer> _customers;

        public AddInteractionWindow(ObservableCollection<Customer> customers, string? preselectedCustomerId = null)
        {
            InitializeComponent();
            _customers = customers;
            
            // Charger la liste des clients
            CustomerComboBox.ItemsSource = _customers;
            
            // Présélectionner un client si spécifié
            if (!string.IsNullOrEmpty(preselectedCustomerId))
            {
                var customer = _customers.FirstOrDefault(c => c.CustomerId == preselectedCustomerId);
                if (customer != null)
                {
                    CustomerComboBox.SelectedItem = customer;
                }
            }
            
            DatePicker.SelectedDate = DateTime.Now;
        }

        private void BrowseDocument_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Tous les fichiers (*.*)|*.*|Documents PDF (*.pdf)|*.pdf|Documents Word (*.docx)|*.docx|Images (*.jpg;*.png)|*.jpg;*.png",
                Title = "Sélectionner un document"
            };

            if (dialog.ShowDialog() == true)
            {
                DocumentPathTextBox.Text = dialog.FileName;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (CustomerComboBox.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un client.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DatePicker.SelectedDate == null)
            {
                MessageBox.Show("La date est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(SubjectTextBox.Text))
            {
                MessageBox.Show("Le sujet est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
            {
                MessageBox.Show("La description est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedCustomer = CustomerComboBox.SelectedItem as Customer;
            if (selectedCustomer == null) return;

            Interaction = new CustomerInteraction
            {
                InteractionId = $"INT-{DateTime.Now:yyyyMMddHHmmss}",
                CustomerId = selectedCustomer.CustomerId,
                Date = DatePicker.SelectedDate.Value,
                Type = (TypeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString()?.Replace("📞 ", "").Replace("📧 ", "").Replace("🤝 ", "").Replace("💰 ", "").Replace("💳 ", "").Replace("📋 ", "").Replace("📝 ", "") ?? "Autre",
                Subject = SubjectTextBox.Text,
                Description = DescriptionTextBox.Text,
                DocumentPath = DocumentPathTextBox.Text,
                CreatedBy = CreatedByTextBox.Text
            };

            // Ajouter l'interaction au client sélectionné
            selectedCustomer.Interactions.Add(Interaction);

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
