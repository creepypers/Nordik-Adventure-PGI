using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddPaymentWindow : Window
    {
        private List<Invoice> _invoices;
        private List<Customer> _customers;
        private Invoice? _selectedInvoice;

        public AddPaymentWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // Charger les factures et clients (simulation)
            _invoices = GetInvoices();
            _customers = GetCustomers();

            // Remplir les ComboBox
            InvoiceComboBox.ItemsSource = _invoices;
            CustomerComboBox.ItemsSource = _customers;
        }

        private List<Invoice> GetInvoices()
        {
            // Simulation de données - remplacer par un appel au service réel
            return new List<Invoice>
            {
                new Invoice { InvoiceNumber = "FAC-2024-001", CustomerName = "Jean Dupont", TotalAmount = 1250.00m, AmountPaid = 0, Status = "Non payée" },
                new Invoice { InvoiceNumber = "FAC-2024-002", CustomerName = "Marie Martin", TotalAmount = 850.50m, AmountPaid = 200.00m, Status = "Partiellement payée" },
                new Invoice { InvoiceNumber = "FAC-2024-003", CustomerName = "Pierre Durand", TotalAmount = 2100.75m, AmountPaid = 0, Status = "Non payée" }
            };
        }

        private List<Customer> GetCustomers()
        {
            // Simulation de données - remplacer par un appel au service réel
            return new List<Customer>
            {
                new Customer { CustomerId = "CUST-001", Name = "Jean Dupont", Email = "jean.dupont@email.com" },
                new Customer { CustomerId = "CUST-002", Name = "Marie Martin", Email = "marie.martin@email.com" },
                new Customer { CustomerId = "CUST-003", Name = "Pierre Durand", Email = "pierre.durand@email.com" },
                new Customer { CustomerId = "CUST-004", Name = "Sophie Bernard", Email = "sophie.bernard@email.com" },
                new Customer { CustomerId = "CUST-005", Name = "Lucas Petit", Email = "lucas.petit@email.com" }
            };
        }

        private void InvoiceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InvoiceComboBox.SelectedItem is Invoice selectedInvoice)
            {
                _selectedInvoice = selectedInvoice;
                
                // Vérifier que les contrôles UI sont initialisés
                if (InvoiceTotalTextBlock == null || AlreadyPaidTextBlock == null || 
                    RemainingTextBlock == null || AmountTextBox == null || CustomerComboBox == null)
                    return;
                
                // Mettre à jour les informations de la facture
                InvoiceTotalTextBlock.Text = $"{selectedInvoice.TotalAmount:C}";
                AlreadyPaidTextBlock.Text = $"{selectedInvoice.AmountPaid:C}";
                var remaining = selectedInvoice.TotalAmount - selectedInvoice.AmountPaid;
                RemainingTextBlock.Text = $"{remaining:C}";
                
                // Sélectionner automatiquement le client correspondant
                if (_customers != null)
                {
                    var customer = _customers.FirstOrDefault(c => c.Name == selectedInvoice.CustomerName);
                    if (customer != null)
                    {
                        CustomerComboBox.SelectedItem = customer;
                    }
                }
                
                // Proposer le montant restant
                AmountTextBox.Text = remaining.ToString("F2", CultureInfo.CurrentCulture);
                
                ValidatePaymentAmount();
            }
        }

        private void CustomerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CustomerComboBox.SelectedItem is Customer selectedCustomer)
            {
                // Filtrer les factures pour ce client
                var customerInvoices = _invoices.Where(i => i.CustomerName == selectedCustomer.Name).ToList();
                
                // Si une facture était sélectionnée pour un autre client, la désélectionner
                if (_selectedInvoice != null && _selectedInvoice.CustomerName != selectedCustomer.Name)
                {
                    InvoiceComboBox.SelectedItem = null;
                    _selectedInvoice = null;
                    ResetInvoiceInfo();
                }
            }
        }

        private void AmountTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidatePaymentAmount();
        }

        private void ValidatePaymentAmount()
        {
            // Vérifier que les contrôles UI sont initialisés
            if (AmountTextBox == null || ValidationMessageBorder == null || 
                ValidationMessageTextBlock == null || SaveButton == null)
                return;

            if (_selectedInvoice == null)
            {
                ValidationMessageBorder.Visibility = Visibility.Collapsed;
                return;
            }

            if (decimal.TryParse(AmountTextBox.Text, out decimal amount))
            {
                var remaining = _selectedInvoice.TotalAmount - _selectedInvoice.AmountPaid;
                
                if (amount > remaining)
                {
                    ValidationMessageBorder.Visibility = Visibility.Visible;
                    ValidationMessageTextBlock.Text = $"⚠️ Le montant saisi ({amount:C}) dépasse le montant restant à payer ({remaining:C}).";
                    SaveButton.IsEnabled = false;
                }
                else if (amount <= 0)
                {
                    ValidationMessageBorder.Visibility = Visibility.Visible;
                    ValidationMessageTextBlock.Text = "⚠️ Le montant doit être supérieur à zéro.";
                    SaveButton.IsEnabled = false;
                }
                else
                {
                    ValidationMessageBorder.Visibility = Visibility.Collapsed;
                    SaveButton.IsEnabled = true;
                }
            }
            else
            {
                ValidationMessageBorder.Visibility = Visibility.Visible;
                ValidationMessageTextBlock.Text = "⚠️ Veuillez saisir un montant valide.";
                SaveButton.IsEnabled = false;
            }
        }

        private void ResetInvoiceInfo()
        {
            // Vérifier que les contrôles UI sont initialisés
            if (InvoiceTotalTextBlock == null || AlreadyPaidTextBlock == null || 
                RemainingTextBlock == null || AmountTextBox == null || ValidationMessageBorder == null)
                return;
                
            InvoiceTotalTextBlock.Text = "0,00 €";
            AlreadyPaidTextBlock.Text = "0,00 €";
            RemainingTextBlock.Text = "0,00 €";
            AmountTextBox.Text = "0,00";
            ValidationMessageBorder.Visibility = Visibility.Collapsed;
        }

        private void SavePayment_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                // Créer le paiement
                var payment = CreatePaymentFromForm();
                
                // Ici, vous ajouteriez la logique pour sauvegarder le paiement
                // Par exemple: await _paymentService.AddPaymentAsync(payment);
                
                MessageBox.Show("Paiement enregistré avec succès!", 
                              "Succès", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
                
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'enregistrement du paiement:\n{ex.Message}", 
                              "Erreur", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        private bool ValidateForm()
        {
            if (InvoiceComboBox.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner une facture.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (CustomerComboBox.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un client.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(AmountTextBox.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Veuillez saisir un montant valide.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (PaymentDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Veuillez sélectionner une date de paiement.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private Payment CreatePaymentFromForm()
        {
            var selectedInvoice = (Invoice)InvoiceComboBox.SelectedItem;
            var selectedCustomer = (Customer)CustomerComboBox.SelectedItem;
            var amount = decimal.Parse(AmountTextBox.Text);
            var paymentMethod = ((ComboBoxItem)PaymentMethodComboBox.SelectedItem).Content.ToString();
            var status = ((ComboBoxItem)StatusComboBox.SelectedItem).Content.ToString();

            return new Payment
            {
                PaymentId = $"PAY-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}",
                InvoiceNumber = selectedInvoice.InvoiceNumber,
                CustomerName = selectedCustomer.Name,
                Amount = amount,
                PaymentDate = PaymentDatePicker.SelectedDate.Value,
                PaymentMethod = paymentMethod ?? "Comptant",
                Status = status ?? "Reçu",
                Reference = ReferenceTextBox.Text ?? string.Empty
            };
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}