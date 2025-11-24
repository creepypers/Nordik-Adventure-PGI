using System;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Data
{
    public static class DbInitializer
    {
        public static void Initialize(NordikContext context)
        {
            context.Database.EnsureCreated();

            // Look for any products.
            if (context.Products.Any())
            {
                UpdateExistingImages(context);
                return;   // DB has been seeded
            }

            // 1. Seed Categories
            var categories = new[]
            {
                new Category { Name = "Tentes & abris", Description = "Tentes, abris et accessoires de camping" },
                new Category { Name = "Sacs & portage", Description = "Sacs à dos, sacs de couchage et accessoires" },
                new Category { Name = "Vêtements techniques", Description = "Vêtements pour activités de plein air" },
                new Category { Name = "Accessoires & cuisine", Description = "Matériel de cuisine et accessoires divers" },
                new Category { Name = "Électronique & navigation", Description = "GPS, lampes et gadgets électroniques" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            // 2. Seed Suppliers
            var suppliers = new[]
            {
                new Supplier { Name = "AventureX", ContactPerson = "Contact AventureX", Email = "contact@aventurex.com" },
                new Supplier { Name = "TrekSupply", ContactPerson = "Contact TrekSupply", Email = "contact@treksupply.com" },
                new Supplier { Name = "MontNord", ContactPerson = "Contact MontNord", Email = "contact@montnord.com" },
                new Supplier { Name = "NordPack", ContactPerson = "Contact NordPack", Email = "contact@nordpack.com" },
                new Supplier { Name = "NordWear", ContactPerson = "Contact NordWear", Email = "contact@nordwear.com" },
                new Supplier { Name = "ArcticLine", ContactPerson = "Contact ArcticLine", Email = "contact@arcticline.com" },
                new Supplier { Name = "TechTrail", ContactPerson = "Contact TechTrail", Email = "contact@techtrail.com" }
            };
            context.Suppliers.AddRange(suppliers);
            context.SaveChanges();

            // 3. Seed Warehouses
            var warehouses = new[]
            {
                new Warehouse { Name = "Entrepot Principal", LocationCode = "A1", Description = "Zone A - Rayon 1" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "A2", Description = "Zone A - Rayon 2" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "A3", Description = "Zone A - Rayon 3" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "B1", Description = "Zone B - Rayon 1" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "B2", Description = "Zone B - Rayon 2" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "B3", Description = "Zone B - Rayon 3" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "C1", Description = "Zone C - Rayon 1" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "C2", Description = "Zone C - Rayon 2" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "C3", Description = "Zone C - Rayon 3" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "C4", Description = "Zone C - Rayon 4" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "D1", Description = "Zone D - Rayon 1" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "D2", Description = "Zone D - Rayon 2" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "D3", Description = "Zone D - Rayon 3" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "D4", Description = "Zone D - Rayon 4" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "E1", Description = "Zone E - Rayon 1" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "E2", Description = "Zone E - Rayon 2" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "E3", Description = "Zone E - Rayon 3" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "E4", Description = "Zone E - Rayon 4" },
                new Warehouse { Name = "Entrepot Principal", LocationCode = "E5", Description = "Zone E - Rayon 5" }
            };
            context.Warehouses.AddRange(warehouses);
            context.SaveChanges();

            // Helper functions to get IDs
            Category GetCat(string name) => context.Categories.First(c => c.Name == name);
            Supplier GetSup(string name) => context.Suppliers.First(s => s.Name == name);
            Warehouse GetWar(string loc) => context.Warehouses.First(w => w.LocationCode == loc);

            var products = new Product[]
            {
                new Product { SKU = "NC-TNT-001", Category = GetCat("Tentes & abris"), Name = "Tente légère 2 places", Cost = 145.00m, Price = 299.00m, StockQuantity = 18, MinimumStock = 5, SafetyStock = 3, DeliveryLeadTimeDays = 10, Supplier = GetSup("AventureX"), SupplierCode = "AX-001", SupplierDiscount = 5, WeightKg = 2.8, StockEntryDate = DateTime.Parse("2025-03-02"), Warehouse = GetWar("A1"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Tente légère 2 places.jpeg" },
                new Product { SKU = "NC-TNT-002", Category = GetCat("Tentes & abris"), Name = "Tente familiale 6 places", Cost = 260.00m, Price = 499.00m, StockQuantity = 9, MinimumStock = 3, SafetyStock = 2, DeliveryLeadTimeDays = 14, Supplier = GetSup("AventureX"), SupplierCode = "AX-002", SupplierDiscount = 5, WeightKg = 6.5, StockEntryDate = DateTime.Parse("2025-02-18"), Warehouse = GetWar("A1"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Tente familiale 6 places.jpeg" },
                new Product { SKU = "NC-TNT-003", Category = GetCat("Tentes & abris"), Name = "Toile imperméable 3x3 m", Cost = 25.00m, Price = 59.00m, StockQuantity = 25, MinimumStock = 8, SafetyStock = 5, DeliveryLeadTimeDays = 7, Supplier = GetSup("TrekSupply"), SupplierCode = "TS-001", SupplierDiscount = 4, WeightKg = 1.1, StockEntryDate = DateTime.Parse("2025-03-10"), Warehouse = GetWar("A2"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Toile imperméable 3x3 m.jpg" },
                new Product { SKU = "NC-TNT-004", Category = GetCat("Tentes & abris"), Name = "Tapis de sol isolant", Cost = 18.00m, Price = 39.00m, StockQuantity = 40, MinimumStock = 10, SafetyStock = 6, DeliveryLeadTimeDays = 6, Supplier = GetSup("MontNord"), SupplierCode = "MN-001", SupplierDiscount = 3, WeightKg = 0.9, StockEntryDate = DateTime.Parse("2025-03-05"), Warehouse = GetWar("A2"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Tapis de sol isolant.jpeg" },
                new Product { SKU = "NC-TNT-005", Category = GetCat("Tentes & abris"), Name = "Abri cuisine pliable", Cost = 75.00m, Price = 149.00m, StockQuantity = 12, MinimumStock = 4, SafetyStock = 3, DeliveryLeadTimeDays = 9, Supplier = GetSup("AventureX"), SupplierCode = "AX-003", SupplierDiscount = 5, WeightKg = 5.0, StockEntryDate = DateTime.Parse("2025-02-20"), Warehouse = GetWar("A1"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Abri cuisine pliable.jpeg" },
                new Product { SKU = "NC-TNT-006", Category = GetCat("Tentes & abris"), Name = "Mât télescopique alu", Cost = 12.00m, Price = 29.00m, StockQuantity = 30, MinimumStock = 10, SafetyStock = 6, DeliveryLeadTimeDays = 5, Supplier = GetSup("TrekSupply"), SupplierCode = "TS-002", SupplierDiscount = 4, WeightKg = 0.7, StockEntryDate = DateTime.Parse("2025-03-08"), Warehouse = GetWar("A3"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Mât télescopique alu.jpg" },
                new Product { SKU = "NC-SAC-001", Category = GetCat("Sacs & portage"), Name = "Sac à dos 50 L étanche", Cost = 65.00m, Price = 139.00m, StockQuantity = 20, MinimumStock = 6, SafetyStock = 4, DeliveryLeadTimeDays = 8, Supplier = GetSup("NordPack"), SupplierCode = "NP-001", SupplierDiscount = 6, WeightKg = 1.3, StockEntryDate = DateTime.Parse("2025-03-12"), Warehouse = GetWar("B1"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Sac à dos 50 L étanche.jpg" },
                new Product { SKU = "NC-SAC-002", Category = GetCat("Sacs & portage"), Name = "Sac de jour 25 L", Cost = 32.00m, Price = 79.00m, StockQuantity = 25, MinimumStock = 8, SafetyStock = 5, DeliveryLeadTimeDays = 7, Supplier = GetSup("NordPack"), SupplierCode = "NP-002", SupplierDiscount = 6, WeightKg = 0.9, StockEntryDate = DateTime.Parse("2025-03-10"), Warehouse = GetWar("B2"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Sac de jour 25 L.jpeg" },
                new Product { SKU = "NC-SAC-003", Category = GetCat("Sacs & portage"), Name = "Sac de couchage -10°C", Cost = 80.00m, Price = 169.00m, StockQuantity = 15, MinimumStock = 5, SafetyStock = 3, DeliveryLeadTimeDays = 10, Supplier = GetSup("MontNord"), SupplierCode = "MN-002", SupplierDiscount = 3, WeightKg = 2.2, StockEntryDate = DateTime.Parse("2025-02-25"), Warehouse = GetWar("B3"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Sac de couchage -10°C.jpeg" },
                new Product { SKU = "NC-SAC-004", Category = GetCat("Sacs & portage"), Name = "Tapis autogonflant", Cost = 25.00m, Price = 59.00m, StockQuantity = 35, MinimumStock = 10, SafetyStock = 5, DeliveryLeadTimeDays = 6, Supplier = GetSup("MontNord"), SupplierCode = "MN-003", SupplierDiscount = 3, WeightKg = 1.1, StockEntryDate = DateTime.Parse("2025-03-05"), Warehouse = GetWar("B3"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Tapis autogonflant.jpeg" },
                new Product { SKU = "NC-SAC-005", Category = GetCat("Sacs & portage"), Name = "Housse imperméable sac à dos", Cost = 9.00m, Price = 19.00m, StockQuantity = 40, MinimumStock = 10, SafetyStock = 6, DeliveryLeadTimeDays = 5, Supplier = GetSup("TrekSupply"), SupplierCode = "TS-003", SupplierDiscount = 4, WeightKg = 0.4, StockEntryDate = DateTime.Parse("2025-03-11"), Warehouse = GetWar("B2"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Housse imperméable sac à dos.jpg" },
                new Product { SKU = "NC-SAC-006", Category = GetCat("Sacs & portage"), Name = "Bâtons de marche carbone", Cost = 35.00m, Price = 79.00m, StockQuantity = 18, MinimumStock = 5, SafetyStock = 3, DeliveryLeadTimeDays = 9, Supplier = GetSup("TrekSupply"), SupplierCode = "TS-004", SupplierDiscount = 4, WeightKg = 0.8, StockEntryDate = DateTime.Parse("2025-02-28"), Warehouse = GetWar("B1"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Bâtons de marche carbone.jpg" },
                new Product { SKU = "NC-VET-001", Category = GetCat("Vêtements techniques"), Name = "Chandail thermique homme", Cost = 22.00m, Price = 59.00m, StockQuantity = 50, MinimumStock = 15, SafetyStock = 10, DeliveryLeadTimeDays = 6, Supplier = GetSup("NordWear"), SupplierCode = "NW-001", SupplierDiscount = 5, WeightKg = 0.6, StockEntryDate = DateTime.Parse("2025-03-09"), Warehouse = GetWar("C1"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Chandail thermique homme.jpeg" },
                new Product { SKU = "NC-VET-002", Category = GetCat("Vêtements techniques"), Name = "Chandail thermique femme", Cost = 22.00m, Price = 59.00m, StockQuantity = 48, MinimumStock = 15, SafetyStock = 10, DeliveryLeadTimeDays = 6, Supplier = GetSup("NordWear"), SupplierCode = "NW-002", SupplierDiscount = 5, WeightKg = 0.6, StockEntryDate = DateTime.Parse("2025-03-09"), Warehouse = GetWar("C1"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Chandail thermique femme.jpeg" },
                new Product { SKU = "NC-VET-003", Category = GetCat("Vêtements techniques"), Name = "Pantalon de randonnée homme", Cost = 38.00m, Price = 89.00m, StockQuantity = 30, MinimumStock = 8, SafetyStock = 4, DeliveryLeadTimeDays = 8, Supplier = GetSup("NordWear"), SupplierCode = "NW-003", SupplierDiscount = 5, WeightKg = 0.8, StockEntryDate = DateTime.Parse("2025-03-03"), Warehouse = GetWar("C2"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Pantalon de randonnée homme.jpg" },
                new Product { SKU = "NC-VET-004", Category = GetCat("Vêtements techniques"), Name = "Pantalon de randonnée femme", Cost = 38.00m, Price = 89.00m, StockQuantity = 32, MinimumStock = 8, SafetyStock = 4, DeliveryLeadTimeDays = 8, Supplier = GetSup("NordWear"), SupplierCode = "NW-004", SupplierDiscount = 5, WeightKg = 0.8, StockEntryDate = DateTime.Parse("2025-03-03"), Warehouse = GetWar("C2"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Pantalon de randonnée femme.jpg" },
                new Product { SKU = "NC-VET-005", Category = GetCat("Vêtements techniques"), Name = "Manteau coupe-vent", Cost = 55.00m, Price = 129.00m, StockQuantity = 20, MinimumStock = 5, SafetyStock = 3, DeliveryLeadTimeDays = 10, Supplier = GetSup("ArcticLine"), SupplierCode = "AL-001", SupplierDiscount = 4, WeightKg = 1.1, StockEntryDate = DateTime.Parse("2025-02-19"), Warehouse = GetWar("C3"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Manteau coupe-vent.jpg" },
                new Product { SKU = "NC-VET-006", Category = GetCat("Vêtements techniques"), Name = "Tuque en laine mérinos", Cost = 10.00m, Price = 29.00m, StockQuantity = 40, MinimumStock = 10, SafetyStock = 6, DeliveryLeadTimeDays = 5, Supplier = GetSup("ArcticLine"), SupplierCode = "AL-002", SupplierDiscount = 4, WeightKg = 0.3, StockEntryDate = DateTime.Parse("2025-03-10"), Warehouse = GetWar("C4"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Tuque en laine mérinos.jpg" },
                new Product { SKU = "NC-VET-007", Category = GetCat("Vêtements techniques"), Name = "Gants isolants Hiver+", Cost = 18.00m, Price = 45.00m, StockQuantity = 25, MinimumStock = 8, SafetyStock = 4, DeliveryLeadTimeDays = 6, Supplier = GetSup("ArcticLine"), SupplierCode = "AL-003", SupplierDiscount = 4, WeightKg = 0.5, StockEntryDate = DateTime.Parse("2025-02-22"), Warehouse = GetWar("C4"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Gants isolants Hiver+.jpeg" },
                new Product { SKU = "NC-ACC-001", Category = GetCat("Accessoires & cuisine"), Name = "Réchaud portatif", Cost = 25.00m, Price = 59.00m, StockQuantity = 20, MinimumStock = 5, SafetyStock = 3, DeliveryLeadTimeDays = 7, Supplier = GetSup("TrekSupply"), SupplierCode = "TS-005", SupplierDiscount = 4, WeightKg = 0.9, StockEntryDate = DateTime.Parse("2025-02-28"), Warehouse = GetWar("D1"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Réchaud portatif.jpeg" },
                new Product { SKU = "NC-ACC-002", Category = GetCat("Accessoires & cuisine"), Name = "Bouteille isotherme 1L", Cost = 12.00m, Price = 29.00m, StockQuantity = 40, MinimumStock = 12, SafetyStock = 8, DeliveryLeadTimeDays = 5, Supplier = GetSup("MontNord"), SupplierCode = "MN-004", SupplierDiscount = 3, WeightKg = 0.4, StockEntryDate = DateTime.Parse("2025-03-10"), Warehouse = GetWar("D2"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Bouteille isotherme 1L.jpg" },
                new Product { SKU = "NC-ACC-003", Category = GetCat("Accessoires & cuisine"), Name = "Lampe frontale 300 lumens", Cost = 14.00m, Price = 39.00m, StockQuantity = 35, MinimumStock = 10, SafetyStock = 6, DeliveryLeadTimeDays = 6, Supplier = GetSup("AventureX"), SupplierCode = "AX-004", SupplierDiscount = 5, WeightKg = 0.2, StockEntryDate = DateTime.Parse("2025-03-12"), Warehouse = GetWar("D3"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Lampe frontale 300 lumens.jpeg" },
                new Product { SKU = "NC-ACC-004", Category = GetCat("Accessoires & cuisine"), Name = "Ensemble vaisselle 4 pers.", Cost = 20.00m, Price = 49.00m, StockQuantity = 25, MinimumStock = 8, SafetyStock = 5, DeliveryLeadTimeDays = 7, Supplier = GetSup("TrekSupply"), SupplierCode = "TS-006", SupplierDiscount = 4, WeightKg = 1.2, StockEntryDate = DateTime.Parse("2025-03-06"), Warehouse = GetWar("D2"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Ensemble vaisselle 4 pers..jpeg" },
                new Product { SKU = "NC-ACC-005", Category = GetCat("Accessoires & cuisine"), Name = "Filtre à eau compact", Cost = 28.00m, Price = 69.00m, StockQuantity = 18, MinimumStock = 5, SafetyStock = 3, DeliveryLeadTimeDays = 8, Supplier = GetSup("AventureX"), SupplierCode = "AX-005", SupplierDiscount = 5, WeightKg = 0.7, StockEntryDate = DateTime.Parse("2025-02-25"), Warehouse = GetWar("D3"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Filtre à eau compact.jpg" },
                new Product { SKU = "NC-ACC-006", Category = GetCat("Accessoires & cuisine"), Name = "Couteau multifonction", Cost = 15.00m, Price = 39.00m, StockQuantity = 28, MinimumStock = 10, SafetyStock = 6, DeliveryLeadTimeDays = 6, Supplier = GetSup("NordPack"), SupplierCode = "NP-003", SupplierDiscount = 6, WeightKg = 0.5, StockEntryDate = DateTime.Parse("2025-03-09"), Warehouse = GetWar("D4"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Couteau multifonction.jpeg" },
                new Product { SKU = "NC-ELE-001", Category = GetCat("Électronique & navigation"), Name = "Montre GPS plein air", Cost = 120.00m, Price = 279.00m, StockQuantity = 10, MinimumStock = 3, SafetyStock = 2, DeliveryLeadTimeDays = 12, Supplier = GetSup("TechTrail"), SupplierCode = "TT-001", SupplierDiscount = 4, WeightKg = 0.9, StockEntryDate = DateTime.Parse("2025-02-17"), Warehouse = GetWar("E1"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Montre GPS plein air.jpeg" },
                new Product { SKU = "NC-ELE-002", Category = GetCat("Électronique & navigation"), Name = "Chargeur solaire 20W", Cost = 35.00m, Price = 79.00m, StockQuantity = 18, MinimumStock = 5, SafetyStock = 3, DeliveryLeadTimeDays = 8, Supplier = GetSup("TechTrail"), SupplierCode = "TT-002", SupplierDiscount = 4, WeightKg = 0.6, StockEntryDate = DateTime.Parse("2025-03-01"), Warehouse = GetWar("E2"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Chargeur solaire 20W.jpeg" },
                new Product { SKU = "NC-ELE-003", Category = GetCat("Électronique & navigation"), Name = "Boussole de précision", Cost = 9.00m, Price = 24.00m, StockQuantity = 40, MinimumStock = 12, SafetyStock = 8, DeliveryLeadTimeDays = 5, Supplier = GetSup("TrekSupply"), SupplierCode = "TS-007", SupplierDiscount = 4, WeightKg = 0.2, StockEntryDate = DateTime.Parse("2025-03-11"), Warehouse = GetWar("E3"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Boussole de précision.jpeg" },
                new Product { SKU = "NC-ELE-004", Category = GetCat("Électronique & navigation"), Name = "Radio météo portable", Cost = 22.00m, Price = 49.00m, StockQuantity = 15, MinimumStock = 5, SafetyStock = 3, DeliveryLeadTimeDays = 7, Supplier = GetSup("TechTrail"), SupplierCode = "TT-003", SupplierDiscount = 4, WeightKg = 0.8, StockEntryDate = DateTime.Parse("2025-02-28"), Warehouse = GetWar("E4"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Radio météo portable.jpg" },
                new Product { SKU = "NC-ELE-005", Category = GetCat("Électronique & navigation"), Name = "Lampe USB rechargeable", Cost = 11.00m, Price = 25.00m, StockQuantity = 35, MinimumStock = 10, SafetyStock = 6, DeliveryLeadTimeDays = 5, Supplier = GetSup("TechTrail"), SupplierCode = "TT-004", SupplierDiscount = 4, WeightKg = 0.3, StockEntryDate = DateTime.Parse("2025-03-07"), Warehouse = GetWar("E5"), Status = ProductStatus.Actif, ImageUrl = "/images/products/Lampe USB rechargeable.jpg" }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }

        private static void UpdateExistingImages(NordikContext context)
        {
            var updates = new System.Collections.Generic.Dictionary<string, string>
            {
                { "NC-TNT-001", "/images/products/Tente légère 2 places.jpeg" },
                { "NC-TNT-002", "/images/products/Tente familiale 6 places.jpeg" },
                { "NC-TNT-004", "/images/products/Tapis de sol isolant.jpeg" },
                { "NC-TNT-005", "/images/products/Abri cuisine pliable.jpeg" },
                { "NC-SAC-002", "/images/products/Sac de jour 25 L.jpeg" },
                { "NC-SAC-003", "/images/products/Sac de couchage -10°C.jpeg" },
                { "NC-SAC-004", "/images/products/Tapis autogonflant.jpeg" },
                { "NC-VET-001", "/images/products/Chandail thermique homme.jpeg" },
                { "NC-VET-002", "/images/products/Chandail thermique femme.jpeg" },
                { "NC-VET-007", "/images/products/Gants isolants Hiver+.jpeg" },
                { "NC-ACC-001", "/images/products/Réchaud portatif.jpeg" },
                { "NC-ACC-003", "/images/products/Lampe frontale 300 lumens.jpeg" },
                { "NC-ACC-004", "/images/products/Ensemble vaisselle 4 pers..jpeg" },
                { "NC-ACC-006", "/images/products/Couteau multifonction.jpeg" },
                { "NC-ELE-001", "/images/products/Montre GPS plein air.jpeg" },
                { "NC-ELE-002", "/images/products/Chargeur solaire 20W.jpeg" },
                { "NC-ELE-003", "/images/products/Boussole de précision.jpeg" }
            };

            foreach (var update in updates)
            {
                var product = context.Products.FirstOrDefault(p => p.SKU == update.Key);
                if (product != null && product.ImageUrl != update.Value)
                {
                    product.ImageUrl = update.Value;
                }
            }
            context.SaveChanges();
        }
    }
}

