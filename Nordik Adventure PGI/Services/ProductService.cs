using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour gérer les produits disponibles
    /// </summary>
    public static class ProductService
    {
        private static List<Product> _products = new();

        static ProductService()
        {
            LoadSampleProducts();
        }

        /// <summary>
        /// Obtient tous les produits disponibles
        /// </summary>
        public static List<Product> GetAllProducts()
        {
            return _products.ToList();
        }

        /// <summary>
        /// Obtient les produits disponibles (en stock)
        /// </summary>
        public static List<Product> GetAvailableProducts()
        {
            return _products.Where(p => p.Status == ProductStatus.Active && p.Quantity > 0).ToList();
        }

        /// <summary>
        /// Trouve un produit par son SKU
        /// </summary>
        public static Product? GetProductBySku(string sku)
        {
            return _products.FirstOrDefault(p => p.SKU.Equals(sku, System.StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Ajoute un nouveau produit
        /// </summary>
        public static void AddProduct(Product product)
        {
            if (!_products.Any(p => p.SKU.Equals(product.SKU, System.StringComparison.OrdinalIgnoreCase)))
            {
                _products.Add(product);
            }
        }

        /// <summary>
        /// Met à jour la quantité d'un produit après une vente
        /// </summary>
        public static void UpdateProductQuantity(string sku, int quantitySold)
        {
            var product = GetProductBySku(sku);
            if (product != null && product.Quantity >= quantitySold)
            {
                product.Quantity -= quantitySold;
            }
        }

        /// <summary>
        /// Charge des produits d'exemple
        /// </summary>
        private static void LoadSampleProducts()
        {
            _products = new List<Product>
            {
                new Product
                {
                    SKU = "TENT-001",
                    Name = "Tente 4 saisons Nordik",
                    Category = "Camping",
                    Quantity = 15,
                    Threshold = 5,
                    Supplier = "Outdoor Gear Inc.",
                    SalePrice = 450.00m,
                    CostPrice = 300.00m,
                    Status = ProductStatus.Active
                },
                new Product
                {
                    SKU = "BAG-001",
                    Name = "Sac de couchage -20°C",
                    Category = "Camping",
                    Quantity = 25,
                    Threshold = 8,
                    Supplier = "Sleep Systems Ltd.",
                    SalePrice = 120.00m,
                    CostPrice = 80.00m,
                    Status = ProductStatus.Active
                },
                new Product
                {
                    SKU = "BOOT-001",
                    Name = "Bottes de randonnée imperméables",
                    Category = "Chaussures",
                    Quantity = 30,
                    Threshold = 10,
                    Supplier = "Mountain Footwear",
                    SalePrice = 180.00m,
                    CostPrice = 120.00m,
                    Status = ProductStatus.Active
                },
                new Product
                {
                    SKU = "PACK-001",
                    Name = "Sac à dos 65L",
                    Category = "Sacs",
                    Quantity = 12,
                    Threshold = 4,
                    Supplier = "Adventure Packs Co.",
                    SalePrice = 220.00m,
                    CostPrice = 150.00m,
                    Status = ProductStatus.Active
                },
                new Product
                {
                    SKU = "JACKET-001",
                    Name = "Veste imperméable 3 couches",
                    Category = "Vêtements",
                    Quantity = 18,
                    Threshold = 6,
                    Supplier = "Weather Protection Inc.",
                    SalePrice = 350.00m,
                    CostPrice = 230.00m,
                    Status = ProductStatus.Active
                },
                new Product
                {
                    SKU = "STOVE-001",
                    Name = "Réchaud portable gaz",
                    Category = "Cuisine",
                    Quantity = 20,
                    Threshold = 5,
                    Supplier = "Camp Kitchen Ltd.",
                    SalePrice = 85.00m,
                    CostPrice = 55.00m,
                    Status = ProductStatus.Active
                },
                new Product
                {
                    SKU = "LIGHT-001",
                    Name = "Lampe frontale LED 500 lumens",
                    Category = "Éclairage",
                    Quantity = 35,
                    Threshold = 12,
                    Supplier = "Bright Light Systems",
                    SalePrice = 65.00m,
                    CostPrice = 40.00m,
                    Status = ProductStatus.Active
                },
                new Product
                {
                    SKU = "ROPE-001",
                    Name = "Corde d'escalade 60m",
                    Category = "Escalade",
                    Quantity = 8,
                    Threshold = 3,
                    Supplier = "Climbing Gear Pro",
                    SalePrice = 280.00m,
                    CostPrice = 180.00m,
                    Status = ProductStatus.Active
                }
            };
        }
    }
}