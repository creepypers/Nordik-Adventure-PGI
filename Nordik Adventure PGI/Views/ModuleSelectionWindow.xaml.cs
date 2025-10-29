using System.Windows;
using System.Windows.Input;

namespace Nordik_Adventure_PGI.Views
{
    public partial class ModuleSelectionWindow : Window
    {
        public ModuleSelectionWindow()
        {
            InitializeComponent();
        }

        private void StockModule_Click(object sender, MouseButtonEventArgs e)
        {
            var stockWindow = new StockDashboardView();
            stockWindow.Show();
            this.Close();
        }

        private void FinancialModule_Click(object sender, MouseButtonEventArgs e)
        {
            var financialWindow = new FinancialDashboardView();
            financialWindow.Show();
            this.Close();
        }
    }
}
