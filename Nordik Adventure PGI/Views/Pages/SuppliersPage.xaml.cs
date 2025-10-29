using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Nordik_Adventure_PGI.Views.Pages;

public partial class SuppliersPage : UserControl, System.ComponentModel.INotifyPropertyChanged
{
    public ObservableCollection<SupplierItem> Suppliers { get; set; }
    private ObservableCollection<SupplierItem> AllSuppliers { get; set; }
    
    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

    public SuppliersPage()
    {
        InitializeComponent();
        AllSuppliers = new ObservableCollection<SupplierItem>();
        Suppliers = new ObservableCollection<SupplierItem>();
        SuppliersDataGrid.ItemsSource = Suppliers;
        SuppliersDataGrid.SelectionChanged += SuppliersDataGrid_SelectionChanged;
        
        // Définir le DataContext pour les bindings
        DataContext = this;
        
        // Données de test (à supprimer plus tard)
        AddTestSupplier(new SupplierItem
        {
            Name = "Outdoor Équipement Inc.",
            Contact = "Jean Tremblay",
            Email = "jean@outdoor.ca",
            Phone = "514-555-0123",
            Products = "Tentes, Sacs de couchage, Matelas gonflables, Réchauds, Lampes frontales"
        });
        AddTestSupplier(new SupplierItem
        {
            Name = "Adventure Gear Co.",
            Contact = "Marie Dubois",
            Email = "marie@adventuregear.com",
            Phone = "450-555-0456",
            Products = "Chaussures de randonnée, Vêtements techniques, Sacs à dos"
        });
        
        UpdateActiveSuppliers();
    }
    
    public int ActiveSuppliers => AllSuppliers.Count;
    
    private void UpdateActiveSuppliers()
    {
        OnPropertyChanged(nameof(ActiveSuppliers));
    }

    private void SuppliersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var hasSelection = SuppliersDataGrid.SelectedItem != null;
        EditButton.IsEnabled = hasSelection;
        DeleteButton.IsEnabled = hasSelection;
    }

    private void AddTestSupplier(SupplierItem supplier)
    {
        AllSuppliers.Add(supplier);
        Suppliers.Add(supplier);
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        var searchText = SearchTextBox.Text.ToLower();
        Suppliers.Clear();
        
        var filtered = string.IsNullOrWhiteSpace(searchText)
            ? AllSuppliers
            : AllSuppliers.Where(s => 
                s.Name.ToLower().Contains(searchText) ||
                s.Contact.ToLower().Contains(searchText) ||
                s.Email.ToLower().Contains(searchText) ||
                s.Phone.Contains(searchText));
        
        foreach (var supplier in filtered)
        {
            Suppliers.Add(supplier);
        }
    }

    private void AddSupplier_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Views.AddSupplierWindow();
        if (dialog.ShowDialog() == true)
        {
            // Créer un nouvel objet fournisseur
            var supplier = new SupplierItem
            {
                Name = dialog.SupplierName,
                Contact = dialog.ContactName,
                Email = dialog.Email,
                Phone = dialog.Phone,
                Address = dialog.Address,
                City = dialog.City,
                PostalCode = dialog.PostalCode,
                Country = dialog.Country,
                Products = dialog.Products,
                Notes = dialog.Notes
            };

            // Ajouter aux collections
            AllSuppliers.Add(supplier);
            Suppliers.Add(supplier);
            UpdateActiveSuppliers();

            // Afficher un message de confirmation
            MessageBox.Show(
                $"Fournisseur '{supplier.Name}' ajouté avec succès!",
                "Succès",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    private void EditSupplier_Click(object sender, RoutedEventArgs e)
    {
        var supplier = SuppliersDataGrid.SelectedItem as SupplierItem;
        if (supplier != null)
        {
            var dialog = new Views.AddSupplierWindow();
            
            // Pré-remplir les champs avec les données existantes
            dialog.Title = "Modifier un fournisseur";
            dialog.SupplierNameTextBox.Text = supplier.Name;
            dialog.ContactNameTextBox.Text = supplier.Contact;
            dialog.EmailTextBox.Text = supplier.Email;
            dialog.PhoneTextBox.Text = supplier.Phone;
            dialog.AddressTextBox.Text = supplier.Address;
            dialog.CityTextBox.Text = supplier.City;
            dialog.PostalCodeTextBox.Text = supplier.PostalCode;
            dialog.ProductsTextBox.Text = supplier.Products;
            dialog.NotesTextBox.Text = supplier.Notes;
            
            // Sélectionner le pays
            foreach (var item in dialog.CountryComboBox.Items)
            {
                if (item is System.Windows.Controls.ComboBoxItem comboItem && 
                    comboItem.Content?.ToString() == supplier.Country)
                {
                    dialog.CountryComboBox.SelectedItem = item;
                    break;
                }
            }

            if (dialog.ShowDialog() == true)
            {
                // Mettre à jour les données
                supplier.Name = dialog.SupplierName;
                supplier.Contact = dialog.ContactName;
                supplier.Email = dialog.Email;
                supplier.Phone = dialog.Phone;
                supplier.Address = dialog.Address;
                supplier.City = dialog.City;
                supplier.PostalCode = dialog.PostalCode;
                supplier.Country = dialog.Country;
                supplier.Products = dialog.Products;
                supplier.Notes = dialog.Notes;

                // Rafraîchir l'affichage
                SuppliersDataGrid.Items.Refresh();

                MessageBox.Show(
                    $"Fournisseur '{supplier.Name}' modifié avec succès!",
                    "Succès",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }

    private void DeleteSupplier_Click(object sender, RoutedEventArgs e)
    {
        var supplier = SuppliersDataGrid.SelectedItem as SupplierItem;
        if (supplier != null)
        {
            var result = MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer le fournisseur '{supplier.Name}' ?\n\n" +
                $"Cette action est irréversible.",
                "Confirmation de suppression",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                AllSuppliers.Remove(supplier);
                Suppliers.Remove(supplier);
                UpdateActiveSuppliers();
                
                MessageBox.Show(
                    $"Fournisseur '{supplier.Name}' supprimé avec succès!",
                    "Succès",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
    
    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
    }
}

public class SupplierItem : System.ComponentModel.INotifyPropertyChanged
{
    private string _name = string.Empty;
    private string _contact = string.Empty;
    private string _email = string.Empty;
    private string _phone = string.Empty;
    private string _address = string.Empty;
    private string _city = string.Empty;
    private string _postalCode = string.Empty;
    private string _country = string.Empty;
    private string _products = string.Empty;
    private string _notes = string.Empty;
    private int _productsCount;

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(nameof(Name)); }
    }

    public string Contact
    {
        get => _contact;
        set { _contact = value; OnPropertyChanged(nameof(Contact)); }
    }

    public string Email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(nameof(Email)); }
    }

    public string Phone
    {
        get => _phone;
        set { _phone = value; OnPropertyChanged(nameof(Phone)); }
    }

    public string Address
    {
        get => _address;
        set { _address = value; OnPropertyChanged(nameof(Address)); }
    }

    public string City
    {
        get => _city;
        set { _city = value; OnPropertyChanged(nameof(City)); }
    }

    public string PostalCode
    {
        get => _postalCode;
        set { _postalCode = value; OnPropertyChanged(nameof(PostalCode)); }
    }

    public string Country
    {
        get => _country;
        set { _country = value; OnPropertyChanged(nameof(Country)); }
    }

    public string Products
    {
        get => _products;
        set 
        { 
            _products = value; 
            OnPropertyChanged(nameof(Products));
            // Calculer le nombre de produits
            UpdateProductsCount();
        }
    }

    public string Notes
    {
        get => _notes;
        set { _notes = value; OnPropertyChanged(nameof(Notes)); }
    }

    public int ProductsCount
    {
        get => _productsCount;
        set { _productsCount = value; OnPropertyChanged(nameof(ProductsCount)); }
    }

    private void UpdateProductsCount()
    {
        if (string.IsNullOrWhiteSpace(_products))
        {
            ProductsCount = 0;
        }
        else
        {
            // Compter le nombre de produits séparés par des virgules
            var productList = _products.Split(',')
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .ToList();
            ProductsCount = productList.Count;
        }
    }

    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
    }
}
