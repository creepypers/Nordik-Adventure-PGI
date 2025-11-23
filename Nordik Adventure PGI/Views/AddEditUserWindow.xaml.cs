using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddEditUserWindow : Window
    {
        public User? User { get; private set; }
        private readonly bool _isEditMode;

        public AddEditUserWindow(User? user = null)
        {
            InitializeComponent();
            _isEditMode = user != null;
            
            if (_isEditMode && user != null)
            {
                User = user;
                LoadUserData();
                Title = "Modifier l'utilisateur";
                PasswordLabel.Text = "Nouveau mot de passe (laisser vide pour conserver)";
            }
            else
            {
                User = new User();
                UserIdTextBox.Text = "Généré automatiquement";
                Title = "Nouvel utilisateur";
            }
        }

        private void LoadUserData()
        {
            if (User == null) return;

            UserIdTextBox.Text = User.UserId.ToString();
            UsernameTextBox.Text = User.Username;
            FirstNameTextBox.Text = User.FirstName;
            LastNameTextBox.Text = User.LastName;
            EmailTextBox.Text = User.Email;
            PhoneTextBox.Text = User.Phone;
            IsActiveCheckBox.IsChecked = User.IsActive;

            // Sélectionner le rôle
            foreach (ComboBoxItem item in RoleComboBox.Items)
            {
                if (item.Content.ToString() == User.Role)
                {
                    RoleComboBox.SelectedItem = item;
                    break;
                }
            }

            // Sélectionner le département
            foreach (ComboBoxItem item in DepartmentComboBox.Items)
            {
                if (item.Content.ToString() == User.Department)
                {
                    DepartmentComboBox.SelectedItem = item;
                    break;
                }
            }

            // Afficher les informations système
            SystemInfoPanel.Visibility = Visibility.Visible;
            CreatedDateLabel.Text = $"Créé le: {User.CreatedDate:dd/MM/yyyy HH:mm}";
            if (User.LastLoginDate.HasValue)
            {
                LastLoginLabel.Text = $"Dernière connexion: {User.LastLoginDate.Value:dd/MM/yyyy HH:mm}";
            }
            else
            {
                LastLoginLabel.Text = "Aucune connexion enregistrée";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput())
                    return;

                if (User != null)
                {
                    // Mise à jour des propriétés de base
                    User.Username = UsernameTextBox.Text.Trim();
                    User.FirstName = FirstNameTextBox.Text.Trim();
                    User.LastName = LastNameTextBox.Text.Trim();
                    User.Email = EmailTextBox.Text.Trim();
                    User.Phone = PhoneTextBox.Text.Trim();
                    User.Role = (RoleComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Employé";
                    User.Department = (DepartmentComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Ventes";
                    User.IsActive = IsActiveCheckBox.IsChecked ?? true;

                    // Gestion du mot de passe
                    if (!_isEditMode || !string.IsNullOrEmpty(PasswordBox.Password))
                    {
                        User.PasswordHash = UserService.HashPassword(PasswordBox.Password);
                    }

                    // Sauvegarde via le service
                    if (_isEditMode)
                    {
                        UserService.UpdateUser(User);
                    }
                    else
                    {
                        UserService.CreateUser(User);
                    }

                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la sauvegarde: {ex.Message}", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput()
        {
            // Validation du nom d'utilisateur
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                MessageBox.Show("Le nom d'utilisateur est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                UsernameTextBox.Focus();
                return false;
            }

            if (UsernameTextBox.Text.Trim().Length < 3)
            {
                MessageBox.Show("Le nom d'utilisateur doit contenir au moins 3 caractères.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                UsernameTextBox.Focus();
                return false;
            }

            // Validation du prénom
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                MessageBox.Show("Le prénom est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                FirstNameTextBox.Focus();
                return false;
            }

            // Validation du nom
            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Le nom est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                LastNameTextBox.Focus();
                return false;
            }

            // Validation de l'email
            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("L'email est obligatoire.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                EmailTextBox.Focus();
                return false;
            }

            if (!IsValidEmail(EmailTextBox.Text.Trim()))
            {
                MessageBox.Show("L'adresse email n'est pas valide.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                EmailTextBox.Focus();
                return false;
            }

            // Validation du mot de passe (obligatoire pour nouveau utilisateur)
            if (!_isEditMode)
            {
                if (string.IsNullOrEmpty(PasswordBox.Password))
                {
                    MessageBox.Show("Le mot de passe est obligatoire pour un nouvel utilisateur.", "Validation", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    PasswordBox.Focus();
                    return false;
                }

                if (PasswordBox.Password.Length < 6)
                {
                    MessageBox.Show("Le mot de passe doit contenir au moins 6 caractères.", "Validation", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    PasswordBox.Focus();
                    return false;
                }
            }

            // Validation de la confirmation du mot de passe
            if (!string.IsNullOrEmpty(PasswordBox.Password))
            {
                if (PasswordBox.Password != ConfirmPasswordBox.Password)
                {
                    MessageBox.Show("Les mots de passe ne correspondent pas.", "Validation", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    ConfirmPasswordBox.Focus();
                    return false;
                }
            }

            // Validation du rôle
            if (RoleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un rôle.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                RoleComboBox.Focus();
                return false;
            }

            // Validation du département
            if (DepartmentComboBox.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un département.", "Validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                DepartmentComboBox.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return emailRegex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}