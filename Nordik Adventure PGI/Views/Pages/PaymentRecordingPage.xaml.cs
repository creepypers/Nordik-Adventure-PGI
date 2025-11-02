using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Nordik_Adventure_PGI.Views.Pages
{
    /// <summary>
    /// Logique d'interaction pour PaymentRecordingPage.xaml
    /// </summary>
    public partial class PaymentRecordingPage : UserControl
    {
        private ObservableCollection<PaymentRecord> _recentPayments;

        public PaymentRecordingPage()
        {
            InitializeComponent();
            _recentPayments = new ObservableCollection<PaymentRecord>();
            RecentPaymentsListView.ItemsSource = _recentPayments;
            
            LoadRecentPayments();
        }

        private void LoadRecentPayments()
        {
            _recentPayments.Clear();
            
            // Ajouter des paiements récents d'exemple
            _recentPayments.Add(new PaymentRecord
            {
                InvoiceNumber = "FAC-2025-001",
                Amount = 850.00m,
                PaymentDate = DateTime.Today.AddDays(-1),
                PaymentMethod = "Carte bancaire"
            });

            _recentPayments.Add(new PaymentRecord
            {
                InvoiceNumber = "FAC-2025-002",
                Amount = 600.00m,
                PaymentDate = DateTime.Today.AddDays(-2),
                PaymentMethod = "Virement"
            });

            _recentPayments.Add(new PaymentRecord
            {
                InvoiceNumber = "FAC-2025-003",
                Amount = 650.00m,
                PaymentDate = DateTime.Today.AddDays(-3),
                PaymentMethod = "Espèces"
            });
        }

        private void InvoiceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InvoiceComboBox.SelectedItem is ComboBoxItem selectedItem && selectedItem.Tag != null)
            {
                if (decimal.TryParse(selectedItem.Tag.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal invoiceTotal))
                {
                    InvoiceTotalTextBlock.Text = invoiceTotal.ToString("C");
                    AmountTextBox.Text = invoiceTotal.ToString("F2");
                    
                    // Simuler les paiements déjà effectués (exemple)
                    decimal alreadyPaid = invoiceTotal * 0.3m; // 30% déjà payé par exemple
                    AlreadyPaidTextBlock.Text = alreadyPaid.ToString("C");
                    
                    decimal remaining = invoiceTotal - alreadyPaid;
                    RemainingTextBlock.Text = remaining.ToString("C");
                    
                    // Mettre à jour le montant suggéré
                    AmountTextBox.Text = remaining.ToString("F2");
                }
            }
            else
            {
                InvoiceTotalTextBlock.Text = "0,00 €";
                AlreadyPaidTextBlock.Text = "0,00 €";
                RemainingTextBlock.Text = "0,00 €";
                AmountTextBox.Text = "0,00";
            }
        }

        private void SavePayment_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (InvoiceComboBox.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner une facture.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                InvoiceComboBox.Focus();
                return;
            }

            if (!decimal.TryParse(AmountTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Veuillez saisir un montant valide.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                AmountTextBox.Focus();
                return;
            }

            if (!PaymentDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Veuillez sélectionner une date de paiement.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                PaymentDatePicker.Focus();
                return;
            }

            if (PaymentMethodComboBox.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un mode de paiement.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                PaymentMethodComboBox.Focus();
                return;
            }

            // Créer le paiement
            var invoiceItem = InvoiceComboBox.SelectedItem as ComboBoxItem;
            var paymentMethod = (PaymentMethodComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            
            var payment = new PaymentRecord
            {
                InvoiceNumber = invoiceItem?.Content?.ToString()?.Split(' ')[0] ?? "",
                Amount = amount,
                PaymentDate = PaymentDatePicker.SelectedDate.Value,
                PaymentMethod = paymentMethod,
                Reference = ReferenceTextBox.Text,
                Notes = NotesTextBox.Text
            };

            // Ajouter aux paiements récents
            _recentPayments.Insert(0, payment);

            // Message de confirmation
            var message = $"Paiement enregistré avec succès !\n\n" +
                         $"Facture : {payment.InvoiceNumber}\n" +
                         $"Montant : {payment.Amount:C}\n" +
                         $"Date : {payment.PaymentDate:dd/MM/yyyy}\n" +
                         $"Mode : {payment.PaymentMethod}";

            if (!string.IsNullOrWhiteSpace(payment.Reference))
            {
                message += $"\nRéférence : {payment.Reference}";
            }

            MessageBox.Show(message, "Paiement Enregistré", 
                          MessageBoxButton.OK, MessageBoxImage.Information);

            // Réinitialiser le formulaire
            ResetForm();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            InvoiceComboBox.SelectedIndex = -1;
            AmountTextBox.Text = "0,00";
            PaymentDatePicker.SelectedDate = DateTime.Today;
            PaymentMethodComboBox.SelectedIndex = 0;
            ReferenceTextBox.Text = "";
            NotesTextBox.Text = "";
            
            InvoiceTotalTextBlock.Text = "0,00 €";
            AlreadyPaidTextBlock.Text = "0,00 €";
            RemainingTextBlock.Text = "0,00 €";
        }
    }

    // Modèle pour les enregistrements de paiement
    public class PaymentRecord
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}