using System;
using System.Collections.Generic;
using System.Windows;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddAccountingEntryWindow : Window
    {
        public AccountingEntry? DebitEntry { get; private set; }
        public AccountingEntry? CreditEntry { get; private set; }

        private List<string> _commonAccounts = new List<string>
        {
            "Banque",
            "Comptes Clients",
            "Stock de marchandises",
            "Taxes à recevoir",
            "Immobilisations",
            "Comptes Fournisseurs",
            "Taxes à payer",
            "Salaires à payer",
            "Capital",
            "Ventes de marchandises",
            "Revenus de services",
            "Coût des marchandises vendues",
            "Charges d'exploitation",
            "Publicité et promotion",
            "Salaires et avantages",
            "Loyer",
            "Assurances",
            "Frais bancaires",
            "Pertes sur stocks",
            "Gains sur stocks"
        };

        public AddAccountingEntryWindow()
        {
            InitializeComponent();
            EntryDatePicker.SelectedDate = DateTime.Now;
            
            DebitAccountComboBox.ItemsSource = _commonAccounts;
            CreditAccountComboBox.ItemsSource = _commonAccounts;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
            {
                MessageBox.Show("La description est obligatoire.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(DebitAccountComboBox.Text) || string.IsNullOrWhiteSpace(CreditAccountComboBox.Text))
            {
                MessageBox.Show("Les comptes débit et crédit sont obligatoires.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(AmountTextBox.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Le montant doit être valide et positif.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string category = (CategoryComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Autre";
            DateTime date = EntryDatePicker.SelectedDate ?? DateTime.Now;
            string reference = ReferenceTextBox.Text;
            string description = DescriptionTextBox.Text;

            // Create Debit Entry
            DebitEntry = new AccountingEntry
            {
                Date = date,
                Type = "Manuel",
                Category = category,
                Description = description,
                Debit = amount,
                Credit = 0,
                Account = DebitAccountComboBox.Text,
                Reference = reference
            };

            // Create Credit Entry
            CreditEntry = new AccountingEntry
            {
                Date = date,
                Type = "Manuel",
                Category = category,
                Description = description,
                Debit = 0,
                Credit = amount,
                Account = CreditAccountComboBox.Text,
                Reference = reference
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
