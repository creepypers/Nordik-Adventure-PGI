using System.Windows;
using Nordik_Adventure_PGI.Views;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Views.Pages;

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
            LoadUserInfo();
        }

        private void LoadUserInfo()
        {
            if (UserSession.CurrentUser != null)
            {
                UserInfoTextBlock.Text = $"Connecté en tant que: {UserSession.CurrentUser.FullName} ({UserSession.CurrentUser.Role})";
                
                // Show Admin module only for Administrators
                if (UserSession.IsAdmin)
                {
                    AdminModuleBorder.Visibility = Visibility.Visible;
                }
            }
        }

        private void OpenStockDashboard_Click(object sender, RoutedEventArgs e)
        {
            var dashboardWindow = new StockDashboardView();
            dashboardWindow.Show();
        }

        private void OpenFinancialDashboard_Click(object sender, RoutedEventArgs e)
        {
            // Check authorization (example: only Admin, Manager, or Finance dept)
            if (UserSession.IsAdmin || UserSession.IsManager || UserSession.CurrentUser?.Department == "Finance")
            {
                var financialWindow = new FinancialDashboardView();
                financialWindow.Show();
            }
            else
            {
                MessageBox.Show("Vous n'avez pas les droits d'accès à ce module.", "Accès refusé", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OpenCRMDashboard_Click(object sender, RoutedEventArgs e)
        {
            var crmWindow = new CRMDashboardView();
            crmWindow.Show();
        }

        private void OpenUserManagement_Click(object sender, RoutedEventArgs e)
        {
            // Open User Management in a new window hosting the page
            var window = new Window
            {
                Title = "Gestion des Utilisateurs",
                Content = new UsersManagementPage(),
                Width = 1000,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            window.Show();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            UserSession.Logout();
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        public void ShowMainMenu()
        {
            Show();
        }
    }
}