using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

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
            
            // Charger la liste des utilisateurs actifs
            var activeUsers = UserService.GetAllUsers().Where(u => u.IsActive).ToList();
            CreatedByComboBox.ItemsSource = activeUsers;
            
            // Présélectionner un client si spécifié
            if (!string.IsNullOrEmpty(preselectedCustomerId))
            {
                var customer = _customers.FirstOrDefault(c => c.CustomerId == preselectedCustomerId);
                if (customer != null)
                {
                    CustomerComboBox.SelectedItem = customer;
                }
            }
            
            // Présélectionner l'utilisateur actuel si possible
            var currentUser = activeUsers.FirstOrDefault(u => u.Username == Environment.UserName);
            if (currentUser != null)
            {
                CreatedByComboBox.SelectedItem = currentUser;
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

            if (CreatedByComboBox.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner qui a créé cette interaction.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedCustomer = CustomerComboBox.SelectedItem as Customer;
            var selectedUser = CreatedByComboBox.SelectedItem as User;
            if (selectedCustomer == null || selectedUser == null) return;

            // Extraire le rating si sélectionné
            decimal? rating = null;
            var ratingItem = RatingComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem;
            if (ratingItem != null && ratingItem.Content.ToString() != "-- Aucun avis --")
            {
                var content = ratingItem.Content.ToString()!;
                if (content.Contains("1/5")) rating = 1.0m;
                else if (content.Contains("2/5")) rating = 2.0m;
                else if (content.Contains("3/5")) rating = 3.0m;
                else if (content.Contains("4/5")) rating = 4.0m;
                else if (content.Contains("5/5")) rating = 5.0m;
            }

            Interaction = new CustomerInteraction
            {
                InteractionId = Guid.NewGuid().ToString(),
                CustomerId = selectedCustomer.CustomerId,
                Date = DatePicker.SelectedDate.Value,
                Type = (TypeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString()?.Replace("📞 ", "").Replace("📧 ", "").Replace("🤝 ", "").Replace("💰 ", "").Replace("💳 ", "").Replace("📋 ", "").Replace("📝 ", "") ?? "Autre",
                Subject = SubjectTextBox.Text,
                Description = DescriptionTextBox.Text,
                DocumentPath = DocumentPathTextBox.Text,
                Rating = rating,
                CreatedBy = selectedUser.FullName
            };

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
