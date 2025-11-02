using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views.Pages
{
    /// <summary>
    /// Logique d'interaction pour PaymentRecordingPage.xaml
    /// </summary>
    public partial class PaymentRecordingPage : UserControl
    {
        private ObservableCollection<Payment> _recentPayments;
        private ObservableCollection<InvoiceComboItem> _invoiceItems;

        public PaymentRecordingPage()
        {
            InitializeComponent();
            
            // Utiliser les collections optimisées
            _recentPayments = PerformanceOptimizationService.CreateOptimizedCollection<Payment>();
            _invoiceItems = PerformanceOptimizationService.CreateOptimizedCollection<InvoiceComboItem>();
            
            RecentPaymentsListView.ItemsSource = _recentPayments;
            InvoiceComboBox.ItemsSource = _invoiceItems;
            
            LoadData();
        }

        private void LoadData()
        {
            LoadInvoices();
            LoadRecentPayments();
        }

        private void LoadInvoices()
        {
            try
            {
                // Utiliser le cache pour améliorer les performances
                var invoices = PerformanceOptimizationService.CacheManager.GetOrSet(
                    "UnpaidInvoices",
                    () => InvoiceService.GetAllInvoices()
                        .Where(i => !i.Status.Equals("Payée", StringComparison.OrdinalIgnoreCase))
                        .OrderBy(i => i.InvoiceNumber)
                        .ToList());

                var invoiceItems = new List<InvoiceComboItem>();

                foreach (var invoice in invoices)
                {
                    var totalPaid = PaymentService.GetTotalPaymentsForInvoice(invoice.InvoiceNumber);
                    var invoiceTotal = invoice.Sale?.Total ?? 0;
                    var remaining = invoiceTotal - totalPaid;

                    if (remaining > 0)
                    {
                        invoiceItems.Add(new InvoiceComboItem
                        {
                            Invoice = invoice,
                            DisplayText = $"{invoice.InvoiceNumber} - {invoice.CustomerName} - {remaining:C}",
                            RemainingAmount = remaining,
                            TotalAmount = invoiceTotal,
                            PaidAmount = totalPaid
                        });
                    }
                }

                // Mettre à jour la collection de manière optimisée
                PerformanceOptimizationService.UpdateCollectionOptimized(_invoiceItems, invoiceItems);
                
                System.Diagnostics.Debug.WriteLine($"PaymentRecordingPage: {invoiceItems.Count} factures impayées chargées (optimisé)");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des factures: {ex.Message}", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadRecentPayments()
        {
            try
            {
                // Utiliser le cache pour améliorer les performances
                var recentPayments = PerformanceOptimizationService.CacheManager.GetOrSet(
                    "RecentPayments",
                    () => PaymentService.GetRecentPayments(30).Take(10).ToList());

                // Mettre à jour la collection de manière optimisée
                PerformanceOptimizationService.UpdateCollectionOptimized(_recentPayments, recentPayments);
                
                System.Diagnostics.Debug.WriteLine($"PaymentRecordingPage: {recentPayments.Count} paiements récents chargés (optimisé)");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des paiements récents: {ex.Message}", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InvoiceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InvoiceComboBox.SelectedItem is InvoiceComboItem selectedItem)
            {
                InvoiceTotalTextBlock.Text = selectedItem.TotalAmount.ToString("C");
                AlreadyPaidTextBlock.Text = selectedItem.PaidAmount.ToString("C");
                RemainingTextBlock.Text = selectedItem.RemainingAmount.ToString("C");
                
                // Suggérer le montant restant à payer
                AmountTextBox.Text = selectedItem.RemainingAmount.ToString("F2");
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
            try
            {
                // Validation de base
                if (!ValidateForm())
                    return;

                var selectedInvoice = (InvoiceComboBox.SelectedItem as InvoiceComboItem)?.Invoice;
                if (selectedInvoice == null)
                {
                    MessageBox.Show("Veuillez sélectionner une facture.", "Validation", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(AmountTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount))
                {
                    MessageBox.Show("Veuillez saisir un montant valide.", "Validation", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    AmountTextBox.Focus();
                    return;
                }

                var paymentMethod = MapPaymentMethod((PaymentMethodComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "");

                // Créer le paiement
                var payment = new Payment
                {
                    PaymentDate = PaymentDatePicker.SelectedDate ?? DateTime.Now,
                    InvoiceNumber = selectedInvoice.InvoiceNumber,
                    CustomerName = selectedInvoice.CustomerName,
                    Amount = amount,
                    PaymentMethod = paymentMethod,
                    Status = "Reçu",
                    Reference = ReferenceTextBox.Text.Trim()
                };

                // Validation supplémentaire des montants
                var totalPaid = PaymentService.GetTotalPaymentsForInvoice(selectedInvoice.InvoiceNumber);
                var invoiceTotal = selectedInvoice.Sale?.Total ?? 0;
                var remainingBalance = invoiceTotal - totalPaid;

                if (amount > remainingBalance)
                {
                    var result = MessageBox.Show(
                        $"Le montant saisi ({amount:C}) dépasse le solde dû ({remainingBalance:C}).\n\n" +
                        "Voulez-vous continuer avec ce montant ?",
                        "Montant supérieur au solde",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.No)
                    {
                        AmountTextBox.Focus();
                        return;
                    }
                }

                // Enregistrer le paiement via le service
                PaymentService.RecordPayment(payment);

                // Invalider les caches pour forcer le rechargement
                PerformanceOptimizationService.CacheManager.InvalidateCache("UnpaidInvoices");
                PerformanceOptimizationService.CacheManager.InvalidateCache("RecentPayments");
                PerformanceOptimizationService.CacheManager.InvalidateCache("AllInvoices");

                // Message de confirmation
                var message = $"Paiement enregistré avec succès !\n\n" +
                             $"ID Paiement : {payment.PaymentId}\n" +
                             $"Facture : {payment.InvoiceNumber}\n" +
                             $"Client : {payment.CustomerName}\n" +
                             $"Montant : {payment.Amount:C}\n" +
                             $"Date : {payment.PaymentDate:dd/MM/yyyy}\n" +
                             $"Mode : {payment.PaymentMethod}";

                if (!string.IsNullOrWhiteSpace(payment.Reference))
                {
                    message += $"\nRéférence : {payment.Reference}";
                }

                MessageBox.Show(message, "Paiement Enregistré", 
                              MessageBoxButton.OK, MessageBoxImage.Information);

                // Recharger les données pour refléter les changements
                LoadData();

                // Réinitialiser le formulaire
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'enregistrement du paiement :\n\n{ex.Message}", 
                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateForm()
        {
            if (InvoiceComboBox.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner une facture.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                InvoiceComboBox.Focus();
                return false;
            }

            if (!decimal.TryParse(AmountTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Veuillez saisir un montant valide supérieur à zéro.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                AmountTextBox.Focus();
                return false;
            }

            if (!PaymentDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Veuillez sélectionner une date de paiement.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                PaymentDatePicker.Focus();
                return false;
            }

            if (PaymentDatePicker.SelectedDate > DateTime.Now.AddDays(1))
            {
                MessageBox.Show("La date de paiement ne peut pas être dans le futur.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                PaymentDatePicker.Focus();
                return false;
            }

            if (PaymentMethodComboBox.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un mode de paiement.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                PaymentMethodComboBox.Focus();
                return false;
            }

            // Validation de la référence si nécessaire
            var paymentMethod = (PaymentMethodComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            if ((paymentMethod == "Chèque" || paymentMethod == "Virement") && string.IsNullOrWhiteSpace(ReferenceTextBox.Text))
            {
                var result = MessageBox.Show(
                    $"Il est recommandé de saisir une référence pour les paiements par {paymentMethod.ToLower()}.\n\n" +
                    "Voulez-vous continuer sans référence ?",
                    "Référence manquante",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.No)
                {
                    ReferenceTextBox.Focus();
                    return false;
                }
            }

            return true;
        }

        private string MapPaymentMethod(string displayMethod)
        {
            return displayMethod switch
            {
                "Espèces" => "Comptant",
                "Carte bancaire" => "Carte de crédit",
                "Chèque" => "Chèque",
                "Virement" => "Virement",
                "PayPal" => "Carte de crédit", // Mapper PayPal vers carte de crédit
                "Autre" => "Comptant", // Mapper Autre vers comptant par défaut
                _ => "Comptant"
            };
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

    // Classe helper pour les éléments de la ComboBox des factures
    public class InvoiceComboItem : System.ComponentModel.INotifyPropertyChanged
    {
        public Invoice Invoice { get; set; } = new();
        public string DisplayText { get; set; } = string.Empty;
        public decimal RemainingAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }

        public override string ToString()
        {
            return DisplayText;
        }

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
    }
}