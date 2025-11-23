using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service for managing product categories
    /// </summary>
    public static class CategoryService
    {
        public static List<Category> GetAllCategories()
        {
            using var context = new NordikContext();
            return context.Categories.ToList();
        }

        public static Category? GetCategoryById(int categoryId)
        {
            using var context = new NordikContext();
            return context.Categories.FirstOrDefault(c => c.CategoryId == categoryId);
        }

        public static Category? GetCategoryByName(string name)
        {
            using var context = new NordikContext();
            return context.Categories.FirstOrDefault(c => c.Name == name);
        }

        public static List<Category> GetActiveCategories()
        {
            using var context = new NordikContext();
            return context.Categories.Where(c => c.IsActive).ToList();
        }

        public static List<Category> GetSubCategories(int parentCategoryId)
        {
            using var context = new NordikContext();
            return context.Categories.Where(c => c.ParentCategoryId == parentCategoryId).ToList();
        }

        public static void AddCategory(Category category)
        {
            using var context = new NordikContext();
            category.CategoryId = 0;
            context.Categories.Add(category);
            context.SaveChanges();
        }

        public static void UpdateCategory(Category category)
        {
            using var context = new NordikContext();
            var existing = context.Categories.FirstOrDefault(c => c.CategoryId == category.CategoryId);
            if (existing != null)
            {
                existing.Name = category.Name;
                existing.Description = category.Description;
                existing.IsActive = category.IsActive;
                existing.DisplayOrder = category.DisplayOrder;
                existing.ParentCategoryId = category.ParentCategoryId;
                
                context.SaveChanges();
            }
        }

        public static void DeleteCategory(int categoryId)
        {
            using var context = new NordikContext();
            var category = context.Categories.FirstOrDefault(c => c.CategoryId == categoryId);
            if (category != null)
            {
                context.Categories.Remove(category);
                context.SaveChanges();
            }
        }
    }
}
