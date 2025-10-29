using System.Linq;
using System.Windows.Controls;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class ProductsPage : UserControl
    {
        public ProductsPage()
        {
            InitializeComponent();
            
            // Le DataContext sera hérité du parent (StockDashboardView)
            // Mais on peut ajouter des propriétés calculées si nécessaire
            this.DataContextChanged += ProductsPage_DataContextChanged;
        }

        private void ProductsPage_DataContextChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
        {
            // Mettre à jour les propriétés calculées quand le DataContext change
            if (DataContext is ViewModels.StockDashboardViewModel viewModel)
            {
                // Les propriétés comme CategoryCount et ActiveProductsCount peuvent être ajoutées au ViewModel
                // Pour l'instant, elles seront calculées dynamiquement
            }
        }
    }
}
