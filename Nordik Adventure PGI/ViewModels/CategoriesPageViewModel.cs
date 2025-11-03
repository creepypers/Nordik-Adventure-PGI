using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.ViewModels
{
    /// <summary>
    /// ViewModel pour la page de gestion des catégories
    /// </summary>
    public class CategoriesPageViewModel : INotifyPropertyChanged
    {
        private readonly CategoryService _categoryService;
        private ObservableCollection<Category> _categories;

        public CategoriesPageViewModel()
        {
            _categoryService = new CategoryService();
            _categories = new ObservableCollection<Category>();
            
            LoadCategories();
        }

        /// <summary>
        /// Collection des catégories
        /// </summary>
        public ObservableCollection<Category> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
        }

        /// <summary>
        /// Nombre de catégories actives
        /// </summary>
        public int ActiveCategoriesCount => _categoryService.GetActiveCategoriesCount();

        /// <summary>
        /// Nombre de produits avec des catégories assignées
        /// </summary>
        public int ProductsWithCategoriesCount
        {
            get
            {
                try
                {
                    var products = ProductService.GetAllProducts();
                    return products.Count(p => !string.IsNullOrWhiteSpace(p.Category));
                }
                catch
                {
                    return 0;
                }
            }
        }

        /// <summary>
        /// Nombre de catégories créées récemment
        /// </summary>
        public int RecentCategoriesCount => _categoryService.GetRecentCategoriesCount();

        /// <summary>
        /// Charge les catégories depuis le service
        /// </summary>
        private void LoadCategories()
        {
            var categories = _categoryService.GetAllCategories();
            Categories.Clear();
            
            foreach (var category in categories.OrderBy(c => c.Name))
            {
                Categories.Add(category);
            }
            
            // Notifier les changements pour les propriétés calculées
            OnPropertyChanged(nameof(ActiveCategoriesCount));
            OnPropertyChanged(nameof(ProductsWithCategoriesCount));
            OnPropertyChanged(nameof(RecentCategoriesCount));
        }

        /// <summary>
        /// Actualise la liste des catégories
        /// </summary>
        public void RefreshCategories()
        {
            LoadCategories();
        }

        /// <summary>
        /// Supprime une catégorie
        /// </summary>
        public void DeleteCategory(Category category)
        {
            try
            {
                _categoryService.DeleteCategory(category);
                Categories.Remove(category);
                
                // Notifier les changements pour les propriétés calculées
                OnPropertyChanged(nameof(ActiveCategoriesCount));
                OnPropertyChanged(nameof(ProductsWithCategoriesCount));
                OnPropertyChanged(nameof(RecentCategoriesCount));
            }
            catch (Exception ex)
            {
                // En production, vous pourriez vouloir logger cette erreur
                throw new InvalidOperationException($"Erreur lors de la suppression de la catégorie : {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}