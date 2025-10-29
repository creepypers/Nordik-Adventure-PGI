using System.Windows;
using Nordik_Adventure_PGI.Views;

namespace Nordik_Adventure_PGI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenStockDashboard_Click(object sender, RoutedEventArgs e)
        {
            var dashboardWindow = new StockDashboardView();
            dashboardWindow.Show();
        }

        private void OpenFinancialDashboard_Click(object sender, RoutedEventArgs e)
        {
            var financialWindow = new FinancialDashboardView();
            financialWindow.Show();
        }
    }
}