using System.Collections.ObjectModel;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour la gestion des catégories de produits
    /// </summary>
    public class CategoryService
    {
        private static readonly List<Category> _categories = new();

        static CategoryService()
        {
            InitializeDefaultCategories();
        }

        /// <summary>
        /// Initialise les catégories par défaut
        /// </summary>
        private static void InitializeDefaultCategories()
        {
            if (!_categories.Any())
            {
                _categories.AddRange(new[]
                {
                    new Category
                    {
                        CategoryId = "CAT001",
                        Name = "Camping",
                        Description = "Équipements de camping et bivouac",
                        IsActive = true,
                        CreatedDate = DateTime.Now.AddDays(-30)
                    },
                    new Category
                    {
                        CategoryId = "CAT002",
                        Name = "Chaussures",
                        Description = "Chaussures de randonnée et d'aventure",
                        IsActive = true,
                        CreatedDate = DateTime.Now.AddDays(-25)
                    },
                    new Category
                    {
                        CategoryId = "CAT003",
                        Name = "Vêtements",
                        Description = "Vêtements techniques et d'extérieur",
                        IsActive = true,
                        CreatedDate = DateTime.Now.AddDays(-20)
                    },
                    new Category
                    {
                        CategoryId = "CAT004",
                        Name = "Éclairage",
                        Description = "Lampes, lanternes et éclairage portable",
                        IsActive = true,
                        CreatedDate = DateTime.Now.AddDays(-15)
                    },
                    new Category
                    {
                        CategoryId = "CAT005",
                        Name = "Accessoires",
                        Description = "Accessoires divers pour l'aventure",
                        IsActive = true,
                        CreatedDate = DateTime.Now.AddDays(-10)
                    }
                });
            }
        }

        /// <summary>
        /// Obtient toutes les catégories
        /// </summary>
        public List<Category> GetAllCategories()
        {
            return _categories.ToList();
        }

        /// <summary>
        /// Obtient les catégories actives
        /// </summary>
        public List<Category> GetActiveCategories()
        {
            return _categories.Where(c => c.IsActive).ToList();
        }

        /// <summary>
        /// Obtient une catégorie par son ID
        /// </summary>
        public Category? GetCategoryById(string categoryId)
        {
            return _categories.FirstOrDefault(c => c.CategoryId == categoryId);
        }

        /// <summary>
        /// Ajoute une nouvelle catégorie
        /// </summary>
        public void AddCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            if (string.IsNullOrWhiteSpace(category.Name))
                throw new ArgumentException("Le nom de la catégorie est obligatoire.");

            if (_categories.Any(c => c.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Une catégorie avec ce nom existe déjà.");

            _categories.Add(category);
        }

        /// <summary>
        /// Met à jour une catégorie existante
        /// </summary>
        public void UpdateCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            var existingCategory = _categories.FirstOrDefault(c => c.CategoryId == category.CategoryId);
            if (existingCategory == null)
                throw new InvalidOperationException("Catégorie non trouvée.");

            // Vérifier si le nom n'est pas déjà utilisé par une autre catégorie
            if (_categories.Any(c => c.CategoryId != category.CategoryId && 
                               c.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Une autre catégorie avec ce nom existe déjà.");

            var index = _categories.IndexOf(existingCategory);
            _categories[index] = category;
        }

        /// <summary>
        /// Supprime une catégorie
        /// </summary>
        public void DeleteCategory(string categoryId)
        {
            var category = _categories.FirstOrDefault(c => c.CategoryId == categoryId);
            if (category != null)
            {
                _categories.Remove(category);
            }
        }

        /// <summary>
        /// Supprime une catégorie
        /// </summary>
        public void DeleteCategory(Category category)
        {
            if (category != null)
            {
                _categories.Remove(category);
            }
        }

        /// <summary>
        /// Obtient le nombre de catégories actives
        /// </summary>
        public int GetActiveCategoriesCount()
        {
            return _categories.Count(c => c.IsActive);
        }

        /// <summary>
        /// Obtient le nombre de catégories créées récemment (7 derniers jours)
        /// </summary>
        public int GetRecentCategoriesCount()
        {
            var sevenDaysAgo = DateTime.Now.AddDays(-7);
            return _categories.Count(c => c.CreatedDate >= sevenDaysAgo);
        }

        /// <summary>
        /// Vérifie si une catégorie existe par son nom
        /// </summary>
        public bool CategoryExists(string name)
        {
            return _categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}