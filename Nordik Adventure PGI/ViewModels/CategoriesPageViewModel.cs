using System.Collections.ObjectModel;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.ViewModels
{
    /// <summary>
    /// ViewModel for the Categories Page
    /// </summary>
    public class CategoriesPageViewModel : ViewModelBase
    {
        private ObservableCollection<Category> _categories;
        private int _activeCategoriesCount;
        private int _productsWithCategoriesCount;
        private int _recentCategoriesCount;

        public CategoriesPageViewModel()
        {
            _categories = new ObservableCollection<Category>();
            LoadCategories();
        }

        public ObservableCollection<Category> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
        }

        public int ActiveCategoriesCount
        {
            get => _activeCategoriesCount;
            set => SetProperty(ref _activeCategoriesCount, value);
        }

        public int ProductsWithCategoriesCount
        {
            get => _productsWithCategoriesCount;
            set => SetProperty(ref _productsWithCategoriesCount, value);
        }

        public int RecentCategoriesCount
        {
            get => _recentCategoriesCount;
            set => SetProperty(ref _recentCategoriesCount, value);
        }

        public void RefreshCategories()
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            Categories.Clear();
            var categories = CategoryService.GetAllCategories();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            // Update KPIs
            ActiveCategoriesCount = categories.Count(c => c.IsActive);
            
            // Since CategoryId is required in Product, this is essentially the total product count
            // We use ProductService to get the count
            var products = ProductService.GetAllProducts();
            ProductsWithCategoriesCount = products.Count;

            // Category model doesn't have CreatedDate, so we can't calculate recent categories
            // Defaulting to 0 for now
            RecentCategoriesCount = 0; 
        }

        public void DeleteCategory(Category category)
        {
            CategoryService.DeleteCategory(category.CategoryId);
            Categories.Remove(category);
            RefreshCategories(); // Update KPIs
        }
    }
}
