using System;
using System.Windows;
using Microsoft.Win32;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddInteractionWindow : Window
    {
        public CustomerInteraction? Interaction { get; private set; }
        private readonly string _customerId;

        public AddInteractionWindow(string customerId)
        {
            InitializeComponent();
            _customerId = customerId;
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

            Interaction = new CustomerInteraction
            {
                InteractionId = $"INT-{DateTime.Now:yyyyMMddHHmmss}",
                CustomerId = _customerId,
                Date = DatePicker.SelectedDate.Value,
                Type = (TypeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "Autre",
                Subject = SubjectTextBox.Text,
                Description = DescriptionTextBox.Text,
                DocumentPath = DocumentPathTextBox.Text,
                CreatedBy = CreatedByTextBox.Text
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
