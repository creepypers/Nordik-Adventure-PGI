using System;
using System.Windows;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddEditCustomerWindow : Window
    {
        public Customer? Customer { get; private set; }
        private readonly bool _isEditMode;

        public AddEditCustomerWindow(Customer? customer = null)
        {
            InitializeComponent();
            _isEditMode = customer != null;
            
            if (_isEditMode && customer != null)
            {
                Customer = customer;
                LoadCustomerData();
                Title = "Modifier le client";
            }
            else
            {
                Customer = new Customer();
                CustomerIdTextBox.Text = $"CLI-{DateTime.Now:yyyyMMddHHmmss}";
                Title = "Nouveau client";
            }
        }

        private void LoadCustomerData()
        {
            if (Customer == null) return;

            CustomerIdTextBox.Text = Customer.CustomerId;
            CustomerIdTextBox.IsReadOnly = true;
            NameTextBox.Text = Customer.Name;
            CompanyTextBox.Text = Customer.Company;
            EmailTextBox.Text = Customer.Email;
            PhoneTextBox.Text = Customer.Phone;
            AddressTextBox.Text = Customer.Address;
            CityTextBox.Text = Customer.City;
            PostalCodeTextBox.Text = Customer.PostalCode;
            CountryTextBox.Text = Customer.Country;
            NotesTextBox.Text = Customer.Notes;

            foreach (var item in ProvinceComboBox.Items)
            {
                if (item is System.Windows.Controls.ComboBoxItem comboItem && 
                    comboItem.Content.ToString() == Customer.Province)
                {
                    ProvinceComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Le nom du client est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("L'email est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Le téléphone est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Customer != null)
            {
                Customer.CustomerId = CustomerIdTextBox.Text;
                Customer.Name = NameTextBox.Text;
                Customer.Company = CompanyTextBox.Text;
                Customer.Email = EmailTextBox.Text;
                Customer.Phone = PhoneTextBox.Text;
                Customer.Address = AddressTextBox.Text;
                Customer.City = CityTextBox.Text;
                Customer.Province = (ProvinceComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "";
                Customer.PostalCode = PostalCodeTextBox.Text;
                Customer.Country = CountryTextBox.Text;
                Customer.Notes = NotesTextBox.Text;

                if (!_isEditMode)
                {
                    Customer.CreatedDate = DateTime.Now;
                }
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
