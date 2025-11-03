using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddInvoiceItemWindow : Window
    {
        public List<InvoiceItem> InvoiceItems { get; private set; }
        
        private ObservableCollection<Product> _allProducts;
        private ObservableCollection<Product> _filteredProducts;
        private ObservableCollection<Product> _selectedProducts;

        public AddInvoiceItemWindow()
        {
            InitializeComponent();
            InvoiceItems = new List<InvoiceItem>();
            _allProducts = new ObservableCollection<Product>();
            _filteredProducts = new ObservableCollection<Product>();
            _selectedProducts = new ObservableCollection<Product>();
            
            // Initialiser le texte de recherche par défaut
            SearchTextBox.Text = "Rechercher un produit...";
            SearchTextBox.Foreground = System.Windows.Media.Brushes.Gray;
            
            ProductsListView.ItemsSource = _filteredProducts;
            SelectedProductsItemsControl.ItemsSource = _selectedProducts;
            
            Loaded += (s, e) => {
                LoadProducts();
                UpdateTotal();
            };
        }

        private void LoadProducts()
        {
            // Simuler le chargement des produits (à remplacer par votre logique de données)
            _allProducts.Clear();
            _allProducts.Add(new Product { Name = "Excursion Randonnée Glaciaire - 1 jour", Category = "Excursions", SalePrice = 150.00m, Quantity = 10 });
            _allProducts.Add(new Product { Name = "Excursion Randonnée Glaciaire - 2 jours", Category = "Excursions", SalePrice = 280.00m, Quantity = 8 });
            _allProducts.Add(new Product { Name = "Excursion Randonnée Glaciaire - 3 jours", Category = "Excursions", SalePrice = 420.00m, Quantity = 5 });
            _allProducts.Add(new Product { Name = "Location équipement complet", Category = "Équipement", SalePrice = 75.00m, Quantity = 15 });
            _allProducts.Add(new Product { Name = "Location équipement partiel", Category = "Équipement", SalePrice = 45.00m, Quantity = 20 });
            _allProducts.Add(new Product { Name = "Guide professionnel - journée", Category = "Services", SalePrice = 200.00m, Quantity = 3 });
            _allProducts.Add(new Product { Name = "Transport aller-retour", Category = "Transport", SalePrice = 50.00m, Quantity = 12 });
            _allProducts.Add(new Product { Name = "Hébergement en refuge", Category = "Hébergement", SalePrice = 80.00m, Quantity = 6 });
            _allProducts.Add(new Product { Name = "Repas et collations", Category = "Restauration", SalePrice = 35.00m, Quantity = 25 });
            _allProducts.Add(new Product { Name = "Assurance aventure", Category = "Services", SalePrice = 25.00m, Quantity = 50 });
            
            FilterProducts();
        }

        private void FilterProducts()
        {
            // Vérifier que les contrôles sont initialisés
            if (_filteredProducts == null || SearchTextBox == null)
                return;

            _filteredProducts.Clear();
            var searchText = SearchTextBox.Text?.ToLower() ?? "";
            
            if (string.IsNullOrEmpty(searchText) || searchText == "rechercher un produit...")
            {
                foreach (var product in _allProducts)
                {
                    _filteredProducts.Add(product);
                }
            }
            else
            {
                foreach (var product in _allProducts.Where(p => 
                    p.Name.ToLower().Contains(searchText) || 
                    p.Category.ToLower().Contains(searchText)))
                {
                    _filteredProducts.Add(product);
                }
            }
        }

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox.Text == "Rechercher un produit...")
            {
                SearchTextBox.Text = "";
                SearchTextBox.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                SearchTextBox.Text = "Rechercher un produit...";
                SearchTextBox.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Éviter les appels pendant l'initialisation
            if (_allProducts != null && _allProducts.Count > 0)
            {
                FilterProducts();
            }
        }

        private void ProductsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            foreach (Product product in e.AddedItems)
            {
                if (!_selectedProducts.Contains(product))
                {
                    _selectedProducts.Add(product);
                }
            }
            
            foreach (Product product in e.RemovedItems)
            {
                _selectedProducts.Remove(product);
            }
            
            UpdateTotal();
        }

        private void RemoveSelectedProduct_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Product product)
            {
                _selectedProducts.Remove(product);
                ProductsListView.SelectedItems.Remove(product);
                UpdateTotal();
            }
        }

        private void QuantityTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            if (TotalTextBlock == null || QuantityTextBox == null)
                return;

            if (int.TryParse(QuantityTextBox.Text, out int quantity) && quantity > 0)
            {
                decimal total = _selectedProducts.Sum(p => p.SalePrice) * quantity;
                TotalTextBlock.Text = total.ToString("C");
            }
            else
            {
                TotalTextBlock.Text = "0,00 €";
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (_selectedProducts.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner au moins un produit.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Veuillez saisir une quantité valide.", "Validation", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityTextBox.Focus();
                return;
            }

            // Créer les articles de facture
            InvoiceItems.Clear();
            foreach (var product in _selectedProducts)
            {
                InvoiceItems.Add(new InvoiceItem
                {
                    Description = product.Name,
                    Quantity = quantity,
                    UnitPrice = product.SalePrice
                });
            }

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