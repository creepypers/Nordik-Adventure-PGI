using System.Windows;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddSupplierWindow : Window
    {
        public string SupplierName { get; private set; } = string.Empty;
        public string ContactName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;
        public string Address { get; private set; } = string.Empty;
        public string City { get; private set; } = string.Empty;
        public string PostalCode { get; private set; } = string.Empty;
        public string Country { get; private set; } = "Canada";
        public string Products { get; private set; } = string.Empty;
        public string Notes { get; private set; } = string.Empty;

        public AddSupplierWindow()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(SupplierNameTextBox.Text))
            {
                MessageBox.Show("Le nom du fournisseur est obligatoire.", 
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(ContactNameTextBox.Text))
            {
                MessageBox.Show("Le nom du contact est obligatoire.", 
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("L'email est obligatoire.", 
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Le téléphone est obligatoire.", 
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Récupérer les valeurs
            SupplierName = SupplierNameTextBox.Text;
            ContactName = ContactNameTextBox.Text;
            Email = EmailTextBox.Text;
            Phone = PhoneTextBox.Text;
            Address = AddressTextBox.Text;
            City = CityTextBox.Text;
            PostalCode = PostalCodeTextBox.Text;
            Country = (CountryComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Canada";
            Products = ProductsTextBox.Text;
            Notes = NotesTextBox.Text;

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
