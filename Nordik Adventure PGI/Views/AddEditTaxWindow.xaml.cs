using System;
using System.Windows;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddEditTaxWindow : Window
    {
        private TaxConfiguration _tax;

        public AddEditTaxWindow(TaxConfiguration tax = null)
        {
            InitializeComponent();
            _tax = tax ?? new TaxConfiguration();
            
            if (tax != null)
            {
                Title = "Modifier une Taxe";
                NameTextBox.Text = tax.Name;
                RateTextBox.Text = tax.Rate.ToString();
                TypeComboBox.Text = tax.Type;
                EffectiveDatePicker.SelectedDate = tax.ApplicableFrom;
                DescriptionTextBox.Text = tax.Description;
                IsActiveCheckBox.IsChecked = tax.IsActive;
            }
            else
            {
                EffectiveDatePicker.SelectedDate = DateTime.Now;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Le nom est requis.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(RateTextBox.Text, out decimal rate))
            {
                MessageBox.Show("Le taux doit être un nombre valide.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _tax.Name = NameTextBox.Text;
            _tax.Rate = rate;
            _tax.Type = TypeComboBox.Text;
            _tax.ApplicableFrom = EffectiveDatePicker.SelectedDate;
            _tax.Description = DescriptionTextBox.Text;
            _tax.IsActive = IsActiveCheckBox.IsChecked ?? false;

            try
            {
                if (_tax.TaxId == 0)
                {
                    TaxConfigurationService.AddTaxConfiguration(_tax);
                }
                else
                {
                    TaxConfigurationService.UpdateTaxConfiguration(_tax);
                }
                
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'enregistrement : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}