using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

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
            
            // Écouter les changements dans la liste des articles
            Items.CollectionChanged += Items_CollectionChanged;
            
            // Ajouter un article d'exemple
            AddSampleItems();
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
            // Validation
            if (string.IsNullOrWhiteSpace(ClientComboBox.Text))
            {
                MessageBox.Show("Veuillez sélectionner un client.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                ClientComboBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(InvoiceNumberTextBox.Text))
            {
                MessageBox.Show("Veuillez saisir un numéro de facture.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                InvoiceNumberTextBox.Focus();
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

            // Créer la facture
            decimal subtotal = Items.Sum(item => item.Total);
            decimal tax = subtotal * 0.20m;
            decimal total = subtotal + tax;

            var message = $"Facture créée avec succès !\n\n" +
                         $"N° : {InvoiceNumberTextBox.Text}\n" +
                         $"Client : {ClientComboBox.Text}\n" +
                         $"Date : {InvoiceDatePicker.SelectedDate:dd/MM/yyyy}\n" +
                         $"Échéance : {DueDatePicker.SelectedDate:dd/MM/yyyy}\n" +
                         $"Articles : {Items.Count}\n" +
                         $"Total TTC : {total:C}";

            MessageBox.Show(message, "Facture Créée", 
                          MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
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