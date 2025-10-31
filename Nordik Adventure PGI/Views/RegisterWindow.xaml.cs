using System;
using System.Windows;
using System.Windows.Input;

namespace Nordik_Adventure_PGI.Views
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                MessageBox.Show("Veuillez entrer votre prénom.", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Veuillez entrer votre nom.", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                MessageBox.Show("Veuillez entrer un nom d'utilisateur.", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Veuillez entrer votre email.", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Veuillez entrer un mot de passe.", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Les mots de passe ne correspondent pas.", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TermsCheckBox.IsChecked != true)
            {
                MessageBox.Show("Veuillez accepter les conditions d'utilisation.", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Créer l'utilisateur (dans une vraie app, sauvegarder en base de données)
            MessageBox.Show($"Compte créé avec succès pour {FirstNameTextBox.Text} {LastNameTextBox.Text}!", 
                "Succès", MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();
        }

        private void Login_Click(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
