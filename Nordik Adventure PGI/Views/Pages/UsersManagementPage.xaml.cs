using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Views;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class UsersManagementPage : Page
    {
        private ObservableCollection<User> _users;
        private string _lastSearchText = string.Empty;

        public UsersManagementPage()
        {
            InitializeComponent();
            
            // Utiliser les collections optimisées
            _users = PerformanceOptimizationService.CreateOptimizedCollection<User>();
            
            RefreshData();
        }

        private void RefreshData()
        {
            // Invalider le cache pour forcer le rechargement
            PerformanceOptimizationService.CacheManager.InvalidateCache("AllUsers");
            LoadUsers();
            UpdateStatistics();
        }

        private void LoadUsers()
        {
            try
            {
                // Utiliser le cache pour améliorer les performances
                var users = PerformanceOptimizationService.CacheManager.GetOrSet(
                    "AllUsers",
                    () => UserService.GetAllUsers());
                
                // Mettre à jour la collection de manière optimisée
                PerformanceOptimizationService.UpdateCollectionOptimized(_users, users);
                UsersDataGrid.ItemsSource = _users;
                
                System.Diagnostics.Debug.WriteLine($"UsersManagementPage: {users.Count} utilisateurs chargés (optimisé)");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des utilisateurs: {ex.Message}", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var allUsers = UserService.GetAllUsers();
                var totalUsers = allUsers.Count;
                var activeUsers = allUsers.Count(u => u.IsActive);
                var administrators = allUsers.Count(u => u.Role == "Administrateur");
                var newUsers = allUsers.Count(u => u.CreatedDate >= DateTime.Now.AddDays(-30));

                // Mise à jour des statistiques dans l'interface
                UpdateStatisticCard(0, totalUsers.ToString());
                UpdateStatisticCard(1, activeUsers.ToString());
                UpdateStatisticCard(2, administrators.ToString());
                UpdateStatisticCard(3, newUsers.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du calcul des statistiques: {ex.Message}", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatisticCard(int cardIndex, string value)
        {
            try
            {
                // Trouver le Grid des statistiques et mettre à jour la carte correspondante
                var statisticsGrid = FindName("StatisticsGrid") as Grid;
                if (statisticsGrid != null && cardIndex < statisticsGrid.Children.Count)
                {
                    if (statisticsGrid.Children[cardIndex] is Controls.BlobCard card)
                    {
                        card.Value = value;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log l'erreur mais ne pas interrompre l'application
                System.Diagnostics.Debug.WriteLine($"Erreur lors de la mise à jour des statistiques: {ex.Message}");
            }
        }

        private async void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = SearchTextBox.Text?.Trim() ?? string.Empty;
            
            // Éviter les recherches redondantes
            if (searchText == _lastSearchText)
                return;
                
            _lastSearchText = searchText;

            try
            {
                // Obtenir tous les utilisateurs depuis le cache
                var allUsers = PerformanceOptimizationService.CacheManager.GetOrSet(
                    "AllUsers",
                    () => UserService.GetAllUsers());

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    // Afficher tous les utilisateurs
                    PerformanceOptimizationService.ExecuteOnUIThread(() =>
                    {
                        PerformanceOptimizationService.UpdateCollectionOptimized(_users, allUsers);
                    });
                }
                else
                {
                    // Utiliser la recherche avec debouncing pour optimiser les performances
                    var filteredUsers = await PerformanceOptimizationService.DebouncedSearch(
                        "UsersPage_Search",
                        searchText,
                        allUsers,
                        (user, search) => 
                            user.Username.ToLower().Contains(search) ||
                            user.FullName.ToLower().Contains(search) ||
                            user.Email.ToLower().Contains(search) ||
                            user.Role.ToLower().Contains(search) ||
                            user.Department.ToLower().Contains(search));

                    // Mettre à jour la collection de manière optimisée sur le thread UI
                    PerformanceOptimizationService.ExecuteOnUIThread(() =>
                    {
                        PerformanceOptimizationService.UpdateCollectionOptimized(_users, filteredUsers);
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la recherche: {ex.Message}", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var addUserWindow = new AddEditUserWindow();
                if (addUserWindow.ShowDialog() == true)
                {
                    // Invalider le cache et actualiser
                    PerformanceOptimizationService.CacheManager.InvalidateCache("AllUsers");
                    RefreshData();
                    MessageBox.Show("Utilisateur créé avec succès!", "Succès", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la création de l'utilisateur: {ex.Message}", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (((Button)sender).DataContext is User user)
                {
                    var editUserWindow = new AddEditUserWindow(user);
                    if (editUserWindow.ShowDialog() == true)
                    {
                        // Invalider le cache et actualiser
                        PerformanceOptimizationService.CacheManager.InvalidateCache("AllUsers");
                        RefreshData();
                        MessageBox.Show("Utilisateur modifié avec succès!", "Succès", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification de l'utilisateur: {ex.Message}", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (((Button)sender).DataContext is User user)
                {
                    var result = MessageBox.Show(
                        $"Êtes-vous sûr de vouloir supprimer l'utilisateur '{user.FullName}'?\n\nCette action est irréversible.",
                        "Confirmation de suppression",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        UserService.DeleteUser(user.UserId);
                        
                        // Invalider le cache et actualiser
                        PerformanceOptimizationService.CacheManager.InvalidateCache("AllUsers");
                        RefreshData();
                        MessageBox.Show("Utilisateur supprimé avec succès!", "Succès", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la suppression de l'utilisateur: {ex.Message}", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
