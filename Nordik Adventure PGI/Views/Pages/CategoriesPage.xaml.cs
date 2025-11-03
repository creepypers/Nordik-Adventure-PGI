using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.ViewModels;
using Nordik_Adventure_PGI.Views;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class CategoriesPage : UserControl
    {
        public CategoriesPageViewModel ViewModel { get; private set; }

        public CategoriesPage()
        {
            InitializeComponent();
            ViewModel = new CategoriesPageViewModel();
            DataContext = ViewModel;
        }

        private void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            var addCategoryWindow = new AddEditCategoryWindow();
            if (addCategoryWindow.ShowDialog() == true)
            {
                ViewModel.RefreshCategories();
            }
        }

        private void EditCategory_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Category category)
            {
                var editCategoryWindow = new AddEditCategoryWindow(category);
                if (editCategoryWindow.ShowDialog() == true)
                {
                    ViewModel.RefreshCategories();
                }
            }
        }

        private void DeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Category category)
            {
                var result = MessageBox.Show(
                    $"Êtes-vous sûr de vouloir supprimer la catégorie '{category.Name}' ?",
                    "Confirmation de suppression",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    ViewModel.DeleteCategory(category);
                }
            }
        }

        private void RefreshCategories_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.RefreshCategories();
        }
    }
}