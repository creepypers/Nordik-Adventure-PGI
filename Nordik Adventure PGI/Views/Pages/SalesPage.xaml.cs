using System.Windows;
using System.Windows.Controls;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class SalesPage : UserControl
    {
        public SalesPage()
        {
            InitializeComponent();
        }

        private void AddSale_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Fonctionnalité à implémenter : Créer une nouvelle vente", 
                "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
