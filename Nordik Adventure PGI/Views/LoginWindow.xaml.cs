using System.Windows;
using System.Windows.Input;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            
            // Ensure default admin user exists
            EnsureAdminUserExists();
        }

        private void EnsureAdminUserExists()
        {
            try
            {
                var admin = UserService.GetUserByUsername("admin");
                if (admin == null)
                {
                    var newAdmin = new Models.User
                    {
                        Username = "admin",
                        PasswordHash = UserService.HashPassword("admin"),
                        FirstName = "Admin",
                        LastName = "System",
                        Role = "Administrateur",
                        Email = "admin@nordik.com",
                        Department = "IT",
                        IsActive = true
                    };
                    UserService.CreateUser(newAdmin);
                }
            }
            catch
            {
                // Ignore errors during initialization check
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                MessageBox.Show("Veuillez entrer votre nom d'utilisateur.", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Veuillez entrer votre mot de passe.", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var user = UserService.Authenticate(UsernameTextBox.Text, PasswordBox.Password);

                if (user != null)
                {
                    if (!user.IsActive)
                    {
                        MessageBox.Show("Ce compte a été désactivé. Veuillez contacter l'administrateur.", "Compte inactif", 
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    UserSession.Login(user);
                    
                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.", "Échec de connexion", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Erreur de connexion: {ex.Message}", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
