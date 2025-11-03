using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddInvoiceWindow : Window, INotifyPropertyChanged
    {
        public ObservableCollection<InvoiceItem> Items { get; set; }
        
        public AddInvoiceWindow()
        {
            InitializeComponent();
            Items = new ObservableCollection<InvoiceItem>();
            ItemsListView.ItemsSource = Items;
            
            // Définir la date d'échéance par défaut à 30 jours
            DueDatePicker.SelectedDate = DateTime.Today.AddDays(30);
            InvoiceDatePicker.SelectedDate = DateTime.Today;
            
            // Écouter les changements dans la liste des articles
            Items.CollectionChanged += Items_CollectionChanged;
            
            // Charger les clients dans le ComboBox
            LoadCustomers();
            
            // Ajouter un article d'exemple
            AddSampleItems();
        }

        private void LoadCustomers()
        {
            try
            {
                var customers = CustomerService.GetAllCustomers();
                ClientComboBox.ItemsSource = customers.Select(c => c.Name).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des clients: {ex.Message}", 
                              "Erreur", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        private void AddSampleItems()
        {
            Items.Add(new InvoiceItem
            {
                Description = "Excursion Randonnée Glaciaire - 2 jours",
                Quantity = 2,
                UnitPrice = 450.00m
            });
            
            Items.Add(new InvoiceItem
            {
                Description = "Location équipement complet",
                Quantity = 2,
                UnitPrice = 75.00m
            });
        }

        private void Items_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal subtotal = Items.Sum(item => item.Total);
            decimal tax = subtotal * 0.20m; // TVA 20%
            decimal total = subtotal + tax;

            SubtotalTextBlock.Text = subtotal.ToString("C");
            TaxTextBlock.Text = tax.ToString("C");
            TotalTextBlock.Text = total.ToString("C");
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            var addItemWindow = new AddInvoiceItemWindow();
            if (addItemWindow.ShowDialog() == true)
            {
                // Ajouter tous les articles sélectionnés
                foreach (var item in addItemWindow.InvoiceItems)
                {
                    Items.Add(item);
                }
            }
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is InvoiceItem item)
            {
                var result = MessageBox.Show($"Supprimer l'article '{item.Description}' ?", 
                                           "Confirmation", 
                                           MessageBoxButton.YesNo, 
                                           MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    Items.Remove(item);
                }
            }
        }

        private void CreateInvoice_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(ClientComboBox.Text))
                {
                    MessageBox.Show("Veuillez sélectionner un client.", "Validation", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    ClientComboBox.Focus();
                    return;
                }

                if (!InvoiceDatePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Veuillez sélectionner une date de facture.", "Validation", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    InvoiceDatePicker.Focus();
                    return;
                }

                if (!DueDatePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Veuillez sélectionner une date d'échéance.", "Validation", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    DueDatePicker.Focus();
                    return;
                }

                if (!Items.Any())
                {
                    MessageBox.Show("Veuillez ajouter au moins un article à la facture.", "Validation", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Obtenir les informations du client
                var customer = CustomerService.GetCustomerByName(ClientComboBox.Text);
                if (customer == null)
                {
                    MessageBox.Show("Client non trouvé. Veuillez sélectionner un client valide.", "Validation", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    ClientComboBox.Focus();
                    return;
                }

                // Créer une vente fictive pour la facture (car les factures sont liées aux ventes)
                decimal subtotal = Items.Sum(item => item.Total);
                decimal tax = subtotal * 0.20m;
                decimal total = subtotal + tax;

                var sale = new Sale
                {
                    SaleId = $"V-{DateTime.Now:yyyy}-{DateTime.Now.Ticks % 10000:D4}",
                    Date = InvoiceDatePicker.SelectedDate.Value,
                    CustomerName = customer.Name,
                    Items = Items.Select(item => new SaleItem
                    {
                        ProductName = item.Description,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        Total = item.Total
                    }).ToList(),
                    PaymentStatus = "En attente"
                };
                
                // Calculer les totaux selon le modèle Sale
                sale.CalculateTotals();

                // Créer la facture
                var invoice = new Invoice
                {
                    InvoiceNumber = string.IsNullOrWhiteSpace(InvoiceNumberTextBox.Text) ? "" : InvoiceNumberTextBox.Text,
                    InvoiceDate = InvoiceDatePicker.SelectedDate.Value,
                    DueDate = DueDatePicker.SelectedDate.Value,
                    CustomerName = customer.Name,
                    CustomerAddress = customer.Address,
                    CustomerEmail = customer.Email,
                    CustomerPhone = customer.Phone,
                    Sale = sale,
                    Status = "Non payée",
                    Notes = "Facture créée manuellement"
                };

                // Sauvegarder la facture via le service
                InvoiceService.CreateInvoice(invoice);

                var message = $"Facture créée avec succès !\n\n" +
                             $"N° : {invoice.InvoiceNumber}\n" +
                             $"Client : {invoice.CustomerName}\n" +
                             $"Date : {invoice.InvoiceDate:dd/MM/yyyy}\n" +
                             $"Échéance : {invoice.DueDate:dd/MM/yyyy}\n" +
                             $"Articles : {Items.Count}\n" +
                             $"Total TTC : {sale.Total:C}";

                MessageBox.Show(message, "Facture Créée", 
                              MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la création de la facture: {ex.Message}", 
                              "Erreur", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Êtes-vous sûr de vouloir annuler ? Toutes les données saisies seront perdues.", 
                                       "Confirmation", 
                                       MessageBoxButton.YesNo, 
                                       MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                DialogResult = false;
                Close();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class InvoiceItem : INotifyPropertyChanged
    {
        private string _description = string.Empty;
        private int _quantity = 1;
        private decimal _unitPrice = 0;

        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged(nameof(Description));
            }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged(nameof(Quantity));
                OnPropertyChanged(nameof(Total));
            }
        }

        public decimal UnitPrice
        {
            get => _unitPrice;
            set
            {
                _unitPrice = value;
                OnPropertyChanged(nameof(UnitPrice));
                OnPropertyChanged(nameof(Total));
            }
        }

        public decimal Total => Quantity * UnitPrice;

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}