using System;
using System.Windows;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views
{
    public partial class AddEditCategoryWindow : Window
    {
        private Category? _category;
        private bool _isEditMode;

        public AddEditCategoryWindow(Category? category = null)
        {
            InitializeComponent();
            _category = category;
            _isEditMode = category != null;

            if (_isEditMode && _category != null)
            {
                WindowTitleTextBlock.Text = "Modifier une catégorie";
                LoadCategoryData();
            }
        }

        private void LoadCategoryData()
        {
            if (_category != null)
            {
                NameTextBox.Text = _category.Name;
                DescriptionTextBox.Text = _category.Description;
                IsActiveCheckBox.IsChecked = _category.IsActive;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Le nom de la catégorie est obligatoire.", "Erreur de validation", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_isEditMode && _category != null)
                {
                    // Modification
                    _category.Name = NameTextBox.Text.Trim();
                    _category.Description = DescriptionTextBox.Text?.Trim() ?? string.Empty;
                    _category.IsActive = IsActiveCheckBox.IsChecked ?? true;

                    CategoryService.UpdateCategory(_category);
                }
                else
                {
                    // Création
                    var newCategory = new Category
                    {
                        Name = NameTextBox.Text.Trim(),
                        Description = DescriptionTextBox.Text?.Trim() ?? string.Empty,
                        IsActive = IsActiveCheckBox.IsChecked ?? true
                    };

                    CategoryService.AddCategory(newCategory);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'enregistrement : {ex.Message}", "Erreur", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}