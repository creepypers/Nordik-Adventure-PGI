using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class UsersManagementPage : Page
    {
        private ObservableCollection<User> _users = new();

        public UsersManagementPage()
        {
            InitializeComponent();
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            _users = new ObservableCollection<User>
            {
                new User
                {
                    UserId = "USR-001",
                    Username = "admin",
                    FirstName = "Jean",
                    LastName = "Tremblay",
                    Email = "jean.tremblay@nordik.com",
                    Role = "Administrateur",
                    Department = "Administration",
                    Phone = "(514) 555-0101",
                    IsActive = true,
                    CreatedDate = DateTime.Now.AddMonths(-12),
                    LastLoginDate = DateTime.Now.AddHours(-2)
                },
                new User
                {
                    UserId = "USR-002",
                    Username = "sgagnon",
                    FirstName = "Sophie",
                    LastName = "Gagnon",
                    Email = "sophie.gagnon@nordik.com",
                    Role = "Gestionnaire",
                    Department = "Ventes",
                    Phone = "(514) 555-0102",
                    IsActive = true,
                    CreatedDate = DateTime.Now.AddMonths(-8),
                    LastLoginDate = DateTime.Now.AddHours(-5)
                },
                new User
                {
                    UserId = "USR-003",
                    Username = "mleblanc",
                    FirstName = "Marc",
                    LastName = "Leblanc",
                    Email = "marc.leblanc@nordik.com",
                    Role = "Employé",
                    Department = "Stocks",
                    Phone = "(514) 555-0103",
                    IsActive = true,
                    CreatedDate = DateTime.Now.AddMonths(-6),
                    LastLoginDate = DateTime.Now.AddDays(-1)
                }
            };

            UsersDataGrid.ItemsSource = _users;
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            // Fonctionnalité d'ajout d'utilisateur simplifiée
            MessageBox.Show("Fonctionnalité d'ajout d'utilisateur à implémenter", "Information", 
                          MessageBoxButton.OK, MessageBoxImage.Information);
            
            // Simuler l'ajout d'un utilisateur pour la démo
            if (true) // Remplace le registerWindow.ShowDialog() == true
            {
                // Recharger la liste
                LoadSampleData();
            }
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            if (((Button)sender).DataContext is User user)
            {
                MessageBox.Show($"Édition de l'utilisateur: {user.FullName}", "Information",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (((Button)sender).DataContext is User user)
            {
                var result = MessageBox.Show(
                    $"Êtes-vous sûr de vouloir supprimer l'utilisateur '{user.FullName}'?",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _users.Remove(user);
                }
            }
        }
    }
}
