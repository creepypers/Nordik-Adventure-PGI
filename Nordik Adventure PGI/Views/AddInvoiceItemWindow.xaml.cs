using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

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
            _allProducts.Clear();
            var products = ProductService.GetAllProducts();
            foreach (var p in products)
            {
                _allProducts.Add(p);
            }
            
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
                    (p.Category != null && p.Category.Name.ToLower().Contains(searchText))))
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