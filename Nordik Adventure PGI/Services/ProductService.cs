using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service for managing products
    /// </summary>
    public static class ProductService
    {
        public static List<Product> GetAllProducts()
        {
            using var context = new NordikContext();
            return context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Warehouse)
                .ToList();
        }

        public static Product? GetProductById(int productId)
        {
            using var context = new NordikContext();
            return context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Warehouse)
                .FirstOrDefault(p => p.ProductId == productId);
        }

        public static Product? GetProductBySKU(string sku)
        {
            using var context = new NordikContext();
            return context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Warehouse)
                .FirstOrDefault(p => p.SKU == sku);
        }

        public static List<Product> GetProductsByCategory(string category)
        {
            using var context = new NordikContext();
            return context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Warehouse)
                .Where(p => p.Category != null && p.Category.Name == category)
                .ToList();
        }

        public static List<Product> GetAvailableProducts()
        {
            using var context = new NordikContext();
            return context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Warehouse)
                .Where(p => p.StockQuantity > 0)
                .ToList();
        }

        public static void AddProduct(Product product)
        {
            using var context = new NordikContext();
            product.ProductId = 0;
            product.CreatedDate = DateTime.Now;
            context.Products.Add(product);
            context.SaveChanges();
        }

        public static void UpdateProduct(Product product)
        {
            using var context = new NordikContext();
            var existing = context.Products.FirstOrDefault(p => p.ProductId == product.ProductId);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Description = product.Description;
                existing.SKU = product.SKU;
                existing.CategoryId = product.CategoryId;
                existing.Price = product.Price;
                existing.Cost = product.Cost;
                existing.StockQuantity = product.StockQuantity;
                existing.MinimumStock = product.MinimumStock;
                existing.SupplierId = product.SupplierId;
                existing.WarehouseId = product.WarehouseId;
                existing.IsActive = product.IsActive;
                existing.LastModifiedDate = DateTime.Now;
                
                context.SaveChanges();
            }
        }

        public static void DeleteProduct(int productId)
        {
            using var context = new NordikContext();
            var product = context.Products.FirstOrDefault(p => p.ProductId == productId);
            if (product != null)
            {
                context.Products.Remove(product);
                context.SaveChanges();
            }
        }

        public static void UpdateStock(int productId, int quantity)
        {
            using var context = new NordikContext();
            var product = context.Products.FirstOrDefault(p => p.ProductId == productId);
            if (product != null)
            {
                product.StockQuantity += quantity;
                product.LastModifiedDate = DateTime.Now;
                context.SaveChanges();
            }
        }

        public static List<Product> GetLowStockProducts()
        {
            using var context = new NordikContext();
            return context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Warehouse)
                .Where(p => p.IsLowStock && p.IsActive)
                .ToList();
        }
    }
}
