using System.Windows;
using System.Windows.Input;

namespace Nordik_Adventure_PGI.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            // Validation simple pour démo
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

            // Pour la démo, accepter n'importe quel login
            // Dans une vraie app, vérifier contre la base de données
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void Register_Click(object sender, MouseButtonEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.ShowDialog();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
