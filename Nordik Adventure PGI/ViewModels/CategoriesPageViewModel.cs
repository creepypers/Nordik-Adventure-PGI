using System.Collections.ObjectModel;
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

        private void LoadCategories()
        {
            Categories.Clear();
            var categories = CategoryService.GetAllCategories();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }
        }

        public void RefreshCategories()
        {
            LoadCategories();
        }

        public void DeleteCategory(Category category)
        {
            CategoryService.DeleteCategory(category.CategoryId);
            Categories.Remove(category);
        }
    }
}
