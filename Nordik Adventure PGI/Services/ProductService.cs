using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour gérer les produits disponibles
    /// </summary>
    public static class ProductService
    {
        private static List<Product> _products = new();
        private static List<StockMovement> _stockMovements = new();

        static ProductService()
        {
            LoadSampleProducts();
            LoadSampleStockMovements();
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
            return _products.Where(p => p.Status == ProductStatus.Actif && p.Quantity > 0).ToList();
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
        /// Met à jour un produit existant
        /// </summary>
        public static void UpdateProduct(Product product)
        {
            var existingProduct = GetProductBySku(product.SKU);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Category = product.Category;
                existingProduct.Supplier = product.Supplier;
                existingProduct.SalePrice = product.SalePrice;
                existingProduct.CostPrice = product.CostPrice;
                existingProduct.Threshold = product.Threshold;
                existingProduct.Status = product.Status;
                // Note: La quantité n'est pas mise à jour ici, utiliser UpdateStock pour cela
            }
        }

        /// <summary>
        /// Supprime un produit après vérification des contraintes métier
        /// Exigence 1.4: Vérifier les contraintes avant suppression de produit
        /// </summary>
        public static async Task<bool> DeleteProductAsync(string sku)
        {
            try
            {
                // Utiliser le nouveau service de contraintes de suppression
                var validationResult = await DeletionConstraintsService.ValidateProductDeletionAsync(sku);
                if (!validationResult.IsValid)
                {
                    ServiceLogger.LogWarning("ProductService", "DeleteProduct", 
                        $"Tentative de suppression refusée pour le produit {sku} - contraintes métier non respectées: {string.Join(", ", validationResult.Errors)}");
                    return false;
                }

                var product = GetProductBySku(sku);
                if (product != null)
                {
                    var result = _products.Remove(product);
                    if (result)
                    {
                        ServiceLogger.LogInfo("ProductService", "DeleteProduct", 
                            $"Produit {sku} supprimé avec succès");
                    }
                    return result;
                }
                return false;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("ProductService", "DeleteProduct", 
                    $"Erreur lors de la suppression du produit {sku}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Erreur lors de la suppression du produit", ex);
            }
        }

        /// <summary>
        /// Supprime un produit (version synchrone pour compatibilité)
        /// </summary>
        [Obsolete("Utiliser DeleteProductAsync pour une validation complète des contraintes métier")]
        public static bool DeleteProduct(string sku)
        {
            var product = GetProductBySku(sku);
            if (product != null)
            {
                return _products.Remove(product);
            }
            return false;
        }

        // ===== NOUVELLES RÈGLES MÉTIER =====

        /// <summary>
        /// Valide que les seuils de stock sont des valeurs positives
        /// Exigence 1.3: Validation des seuils de stock positifs
        /// </summary>
        /// <param name="threshold">Seuil de réapprovisionnement</param>
        /// <param name="minimumStock">Stock minimum</param>
        /// <returns>True si les seuils sont valides</returns>
        public static bool ValidateStockThresholds(int threshold, int minimumStock)
        {
            return ValidationService.ValidateStockThresholds(threshold, minimumStock);
        }

        /// <summary>
        /// Vérifie si un produit peut être supprimé selon les contraintes métier
        /// Exigence 1.4: Vérification des contraintes avant suppression de produit
        /// </summary>
        /// <param name="sku">SKU du produit</param>
        /// <returns>True si le produit peut être supprimé</returns>
        public static async Task<bool> CanDeleteProductAsync(string sku)
        {
            return await ValidationService.CanDeleteProductAsync(sku);
        }

        /// <summary>
        /// Calcule la marge brute d'un produit selon la formule spécifiée
        /// Exigence 2.1: Calcul de la marge brute selon la formule : ((Prix de vente − Coût d'achat) ÷ Prix de vente) × 100
        /// </summary>
        /// <param name="salePrice">Prix de vente</param>
        /// <param name="costPrice">Coût d'achat</param>
        /// <returns>Marge brute en pourcentage</returns>
        public static decimal CalculateGrossMargin(decimal salePrice, decimal costPrice)
        {
            if (salePrice <= 0)
                return 0;

            return Math.Round(((salePrice - costPrice) / salePrice) * 100, 2);
        }

        /// <summary>
        /// Calcule la marge brute d'un produit existant
        /// Exigence 2.1: Calcul de la marge brute selon la formule spécifiée
        /// </summary>
        /// <param name="sku">SKU du produit</param>
        /// <returns>Marge brute en pourcentage, ou null si le produit n'existe pas</returns>
        public static decimal? CalculateProductGrossMargin(string sku)
        {
            var product = GetProductBySku(sku);
            if (product == null)
                return null;

            return CalculateGrossMargin(product.SalePrice, product.CostPrice);
        }

        /// <summary>
        /// Calcule la valeur totale du stock selon la formule spécifiée
        /// Exigence 2.2: Calcul de la valeur totale du stock comme la somme de (Quantité × Coût d'achat) pour tous les produits
        /// </summary>
        /// <returns>Valeur totale du stock</returns>
        public static decimal CalculateTotalStockValue()
        {
            try
            {
                var totalValue = _products.Sum(p => p.Quantity * p.CostPrice);
                ServiceLogger.LogInfo("ProductService", "CalculateTotalStockValue", 
                    $"Valeur totale du stock calculée: {totalValue:C}");
                return totalValue;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("ProductService", "CalculateTotalStockValue", 
                    "Erreur lors du calcul de la valeur totale du stock", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul de la valeur totale du stock", ex);
            }
        }

        /// <summary>
        /// Calcule la valeur totale du stock par catégorie
        /// </summary>
        /// <returns>Dictionnaire avec la valeur du stock par catégorie</returns>
        public static Dictionary<string, decimal> CalculateStockValueByCategory()
        {
            try
            {
                var valueByCategory = _products
                    .GroupBy(p => p.Category)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(p => p.Quantity * p.CostPrice)
                    );

                ServiceLogger.LogInfo("ProductService", "CalculateStockValueByCategory", 
                    $"Valeur du stock calculée pour {valueByCategory.Count} catégories");
                return valueByCategory;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("ProductService", "CalculateStockValueByCategory", 
                    "Erreur lors du calcul de la valeur du stock par catégorie", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul de la valeur du stock par catégorie", ex);
            }
        }

        /// <summary>
        /// Valide toutes les règles métier avant la création ou mise à jour d'un produit
        /// Exigences 1.1, 1.2, 1.3: Validation complète des règles métier
        /// </summary>
        /// <param name="product">Produit à valider</param>
        /// <param name="isUpdate">True si c'est une mise à jour</param>
        /// <returns>Résultat de validation</returns>
        public static async Task<ValidationResult> ValidateProductBusinessRulesAsync(Product product, bool isUpdate = false)
        {
            return await ValidationService.ValidateProductAsync(product, isUpdate);
        }

        /// <summary>
        /// Crée un nouveau produit avec validation complète des règles métier
        /// Exigences 1.1, 1.2, 1.3: Application de toutes les règles de validation
        /// </summary>
        /// <param name="product">Produit à créer</param>
        /// <returns>True si le produit a été créé avec succès</returns>
        public static async Task<bool> CreateProductAsync(Product product)
        {
            try
            {
                // Valider toutes les règles métier
                var validationResult = await ValidateProductBusinessRulesAsync(product, false);
                if (!validationResult.IsValid)
                {
                    ServiceLogger.LogWarning("ProductService", "CreateProduct", 
                        $"Validation échouée pour le produit {product.SKU}: {string.Join(", ", validationResult.Errors)}");
                    return false;
                }

                // Ajouter le produit
                _products.Add(product);
                ServiceLogger.LogInfo("ProductService", "CreateProduct", 
                    $"Produit {product.SKU} créé avec succès");
                return true;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("ProductService", "CreateProduct", 
                    $"Erreur lors de la création du produit {product.SKU}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Erreur lors de la création du produit", ex);
            }
        }

        /// <summary>
        /// Met à jour un produit avec validation complète des règles métier
        /// Exigences 1.1, 1.2, 1.3: Application de toutes les règles de validation
        /// </summary>
        /// <param name="product">Produit à mettre à jour</param>
        /// <returns>True si le produit a été mis à jour avec succès</returns>
        public static async Task<bool> UpdateProductAsync(Product product)
        {
            try
            {
                // Valider toutes les règles métier
                var validationResult = await ValidateProductBusinessRulesAsync(product, true);
                if (!validationResult.IsValid)
                {
                    ServiceLogger.LogWarning("ProductService", "UpdateProduct", 
                        $"Validation échouée pour le produit {product.SKU}: {string.Join(", ", validationResult.Errors)}");
                    return false;
                }

                // Mettre à jour le produit
                var existingProduct = GetProductBySku(product.SKU);
                if (existingProduct != null)
                {
                    existingProduct.Name = product.Name;
                    existingProduct.Category = product.Category;
                    existingProduct.Supplier = product.Supplier;
                    existingProduct.SalePrice = product.SalePrice;
                    existingProduct.CostPrice = product.CostPrice;
                    existingProduct.Threshold = product.Threshold;
                    existingProduct.MinimumStock = product.MinimumStock;
                    existingProduct.Status = product.Status;
                    existingProduct.LastUpdated = DateTime.Now;
                    
                    ServiceLogger.LogInfo("ProductService", "UpdateProduct", 
                        $"Produit {product.SKU} mis à jour avec succès");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("ProductService", "UpdateProduct", 
                    $"Erreur lors de la mise à jour du produit {product.SKU}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Erreur lors de la mise à jour du produit", ex);
            }
        }

        // ===== MÉTHODES DE RECHERCHE ET FILTRAGE AVANCÉES =====

        /// <summary>
        /// Recherche des produits par nom ou SKU
        /// </summary>
        public static List<Product> SearchProducts(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllProducts();

            searchTerm = searchTerm.ToLowerInvariant();
            return _products.Where(p => 
                p.Name.ToLowerInvariant().Contains(searchTerm) ||
                p.SKU.ToLowerInvariant().Contains(searchTerm)
            ).ToList();
        }

        /// <summary>
        /// Filtre les produits par catégorie
        /// </summary>
        public static List<Product> GetProductsByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return GetAllProducts();

            return _products.Where(p => p.Category.Equals(category, System.StringComparison.OrdinalIgnoreCase)).ToList();
        }

        /// <summary>
        /// Filtre les produits par fournisseur
        /// </summary>
        public static List<Product> GetProductsBySupplier(string supplier)
        {
            if (string.IsNullOrWhiteSpace(supplier))
                return GetAllProducts();

            return _products.Where(p => p.Supplier.Equals(supplier, System.StringComparison.OrdinalIgnoreCase)).ToList();
        }

        /// <summary>
        /// Filtre les produits par statut
        /// </summary>
        public static List<Product> GetProductsByStatus(ProductStatus status)
        {
            return _products.Where(p => p.Status == status).ToList();
        }

        /// <summary>
        /// Obtient les produits en stock faible
        /// </summary>
        public static List<Product> GetLowStockProducts()
        {
            return _products.Where(p => p.IsLowStock && p.Status != ProductStatus.Discontinué).ToList();
        }

        /// <summary>
        /// Obtient les produits en rupture de stock
        /// </summary>
        public static List<Product> GetOutOfStockProducts()
        {
            return _products.Where(p => p.Quantity == 0 && p.Status != ProductStatus.Discontinué).ToList();
        }

        /// <summary>
        /// Filtre les produits par plage de prix
        /// </summary>
        public static List<Product> GetProductsByPriceRange(decimal minPrice, decimal maxPrice)
        {
            return _products.Where(p => p.SalePrice >= minPrice && p.SalePrice <= maxPrice).ToList();
        }

        /// <summary>
        /// Obtient toutes les catégories disponibles
        /// </summary>
        public static List<string> GetAllCategories()
        {
            return _products.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
        }

        /// <summary>
        /// Obtient tous les fournisseurs disponibles
        /// </summary>
        public static List<string> GetAllSuppliers()
        {
            return _products.Select(p => p.Supplier).Distinct().OrderBy(s => s).ToList();
        }

        /// <summary>
        /// Recherche avancée avec critères multiples
        /// </summary>
        public static List<Product> AdvancedSearch(string? searchTerm = null, string? category = null, 
            string? supplier = null, ProductStatus? status = null, decimal? minPrice = null, 
            decimal? maxPrice = null, bool? lowStockOnly = null)
        {
            var query = _products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.ToLowerInvariant();
                query = query.Where(p => p.Name.ToLowerInvariant().Contains(term) || 
                                        p.SKU.ToLowerInvariant().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(p => p.Category.Equals(category, System.StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(supplier))
            {
                query = query.Where(p => p.Supplier.Equals(supplier, System.StringComparison.OrdinalIgnoreCase));
            }

            if (status.HasValue)
            {
                query = query.Where(p => p.Status == status.Value);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.SalePrice >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.SalePrice <= maxPrice.Value);
            }

            if (lowStockOnly.HasValue && lowStockOnly.Value)
            {
                query = query.Where(p => p.IsLowStock);
            }

            return query.ToList();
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
                
                // Créer un mouvement de stock pour tracer la sortie
                CreateStockMovement(sku, quantitySold, MovementType.OUT, "SALE", "Vente de produit");
                
                // Mettre à jour le statut si nécessaire
                UpdateProductStatus(product);
            }
        }

        /// <summary>
        /// Vérifie et corrige la cohérence des stocks avec les ventes
        /// </summary>
        public static void ValidateStockConsistency()
        {
            try
            {
                var sales = SaleService.GetAllSales();
                
                foreach (var product in _products)
                {
                    // Calculer la quantité théorique vendue
                    var totalSold = sales
                        .SelectMany(s => s.Items)
                        .Where(item => item.ProductSku.Equals(product.SKU, StringComparison.OrdinalIgnoreCase))
                        .Sum(item => item.Quantity);

                    // Vérifier avec les mouvements de stock
                    var outMovements = _stockMovements
                        .Where(m => m.ProductSKU.Equals(product.SKU, StringComparison.OrdinalIgnoreCase) && 
                                   m.Type == MovementType.OUT)
                        .Sum(m => m.Quantity);

                    if (totalSold != outMovements)
                    {
                        // Créer un mouvement d'ajustement
                        var difference = totalSold - outMovements;
                        if (difference != 0)
                        {
                            CreateStockMovement(product.SKU, Math.Abs(difference), 
                                difference > 0 ? MovementType.OUT : MovementType.IN, 
                                "CONSISTENCY", "Ajustement de cohérence automatique");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("ProductService", "ValidateStockConsistency", "Erreur lors de la validation de cohérence des stocks", ex);
                throw;
            }
        }

        /// <summary>
        /// Synchronise les stocks avec les ventes enregistrées (utilisé par DataConsistencyService)
        /// </summary>
        public static void SynchronizeStockWithSales()
        {
            ValidateStockConsistency();
        }

        /// <summary>
        /// Met à jour le stock d'un produit (entrée ou sortie)
        /// </summary>
        public static bool UpdateStock(string sku, int quantity, MovementType movementType, string reference = "", string description = "")
        {
            var product = GetProductBySku(sku);
            if (product == null)
                return false;

            // Vérifier si on a assez de stock pour une sortie
            if (movementType == MovementType.OUT && product.Quantity < quantity)
                return false;

            // Mettre à jour la quantité
            if (movementType == MovementType.IN)
            {
                product.Quantity += quantity;
            }
            else
            {
                product.Quantity -= quantity;
            }

            // Créer le mouvement de stock
            CreateStockMovement(sku, quantity, movementType, reference, description);
            
            // Mettre à jour le statut du produit
            UpdateProductStatus(product);

            return true;
        }

        /// <summary>
        /// Restaure le stock d'un produit (utilisé lors de l'annulation d'une vente)
        /// </summary>
        public static void RestoreProductQuantity(string sku, int quantityToRestore)
        {
            var product = GetProductBySku(sku);
            if (product != null)
            {
                product.Quantity += quantityToRestore;
                
                // Créer un mouvement de stock pour tracer la restauration
                CreateStockMovement(sku, quantityToRestore, MovementType.IN, "RESTORE", "Restauration de stock");
                
                // Mettre à jour le statut si nécessaire
                UpdateProductStatus(product);
            }
        }

        /// <summary>
        /// Met à jour le statut d'un produit en fonction de sa quantité
        /// </summary>
        private static void UpdateProductStatus(Product product)
        {
            // Avec les nouveaux statuts, on ne change que si le produit n'est pas discontinué
            if (product.Status != ProductStatus.Discontinué)
            {
                product.Status = ProductStatus.Actif;
            }
        }

        // ===== GESTION DES MOUVEMENTS DE STOCK =====

        /// <summary>
        /// Crée un nouveau mouvement de stock
        /// </summary>
        private static void CreateStockMovement(string sku, int quantity, MovementType type, string reference, string description)
        {
            var product = GetProductBySku(sku);
            if (product == null) return;

            var movement = new StockMovement
            {
                Date = DateTime.Now,
                ProductSKU = sku,
                ProductName = product.Name,
                Quantity = quantity,
                Type = type,
                Reference = reference,
                Description = description
            };

            _stockMovements.Add(movement);
        }

        /// <summary>
        /// Obtient tous les mouvements de stock
        /// </summary>
        public static List<StockMovement> GetAllStockMovements()
        {
            return _stockMovements.OrderByDescending(m => m.Date).ToList();
        }

        /// <summary>
        /// Obtient les mouvements de stock pour un produit spécifique
        /// </summary>
        public static List<StockMovement> GetStockMovementsByProduct(string sku)
        {
            return _stockMovements
                .Where(m => m.ProductSKU.Equals(sku, System.StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(m => m.Date)
                .ToList();
        }

        /// <summary>
        /// Obtient les mouvements de stock par plage de dates
        /// </summary>
        public static List<StockMovement> GetStockMovementsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _stockMovements
                .Where(m => m.Date >= startDate && m.Date <= endDate)
                .OrderByDescending(m => m.Date)
                .ToList();
        }

        /// <summary>
        /// Obtient les mouvements de stock par type
        /// </summary>
        public static List<StockMovement> GetStockMovementsByType(MovementType type)
        {
            return _stockMovements
                .Where(m => m.Type == type)
                .OrderByDescending(m => m.Date)
                .ToList();
        }

        /// <summary>
        /// Obtient les mouvements récents (derniers N mouvements)
        /// </summary>
        public static List<StockMovement> GetRecentStockMovements(int count = 10)
        {
            return _stockMovements
                .OrderByDescending(m => m.Date)
                .Take(count)
                .ToList();
        }

        /// <summary>
        /// Effectue un réapprovisionnement de stock
        /// </summary>
        public static bool RestockProduct(string sku, int quantity, string reference = "", string description = "Réapprovisionnement")
        {
            return UpdateStock(sku, quantity, MovementType.IN, reference, description);
        }

        /// <summary>
        /// Effectue un ajustement de stock (correction d'inventaire)
        /// </summary>
        public static bool AdjustStock(string sku, int newQuantity, string reason = "Ajustement d'inventaire")
        {
            var product = GetProductBySku(sku);
            if (product == null) return false;

            int difference = newQuantity - product.Quantity;
            if (difference == 0) return true;

            MovementType movementType = difference > 0 ? MovementType.IN : MovementType.OUT;
            int movementQuantity = Math.Abs(difference);

            product.Quantity = newQuantity;
            CreateStockMovement(sku, movementQuantity, movementType, "ADJ", reason);
            UpdateProductStatus(product);

            return true;
        }

        // ===== INTÉGRATION AVEC SALESERVICE =====

        /// <summary>
        /// Vérifie la disponibilité des produits pour une vente
        /// </summary>
        public static bool CheckProductAvailability(List<SaleItem> items)
        {
            foreach (var item in items)
            {
                var product = GetProductBySku(item.ProductSku);
                if (product == null || product.Quantity < item.Quantity)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Réserve temporairement des produits pour une vente (optionnel)
        /// </summary>
        public static Dictionary<string, bool> ReserveProductsForSale(List<SaleItem> items)
        {
            var results = new Dictionary<string, bool>();
            
            foreach (var item in items)
            {
                var product = GetProductBySku(item.ProductSku);
                if (product != null && product.Quantity >= item.Quantity)
                {
                    results[item.ProductSku] = true;
                }
                else
                {
                    results[item.ProductSku] = false;
                }
            }
            
            return results;
        }

        /// <summary>
        /// Traite les mouvements de stock pour une vente confirmée
        /// </summary>
        public static void ProcessSaleStockMovements(string saleId, List<SaleItem> items)
        {
            foreach (var item in items)
            {
                UpdateStock(item.ProductSku, item.Quantity, MovementType.OUT, saleId, $"Vente - {item.ProductName}");
            }
        }

        /// <summary>
        /// Annule les mouvements de stock d'une vente (en cas d'annulation)
        /// </summary>
        public static void ReverseSaleStockMovements(string saleId, List<SaleItem> items)
        {
            foreach (var item in items)
            {
                UpdateStock(item.ProductSku, item.Quantity, MovementType.IN, saleId, $"Annulation vente - {item.ProductName}");
            }
        }

        /// <summary>
        /// Obtient les statistiques de performance des produits
        /// </summary>
        public static Dictionary<string, int> GetProductSalesStatistics()
        {
            var salesStats = new Dictionary<string, int>();
            
            // Compter les sorties de stock liées aux ventes
            var salesMovements = _stockMovements
                .Where(m => m.Type == MovementType.OUT && m.Reference.StartsWith("SALE"))
                .GroupBy(m => m.ProductSKU)
                .ToDictionary(g => g.Key, g => g.Sum(m => m.Quantity));

            return salesStats;
        }

        /// <summary>
        /// Obtient les produits nécessitant un réapprovisionnement urgent
        /// </summary>
        public static List<Product> GetProductsNeedingRestock()
        {
            return _products
                .Where(p => p.Status == ProductStatus.Actif && p.IsLowStock)
                .OrderBy(p => p.Quantity)
                .ToList();
        }

        /// <summary>
        /// Calcule la valeur totale du stock (méthode héritée)
        /// </summary>
        [Obsolete("Utiliser CalculateTotalStockValue() pour une gestion d'erreur complète")]
        public static decimal GetTotalStockValue()
        {
            return _products.Sum(p => p.TotalStockValue);
        }

        /// <summary>
        /// Obtient un rapport de rotation des stocks
        /// </summary>
        public static Dictionary<string, decimal> GetStockTurnoverReport()
        {
            var turnover = new Dictionary<string, decimal>();
            
            foreach (var product in _products)
            {
                var salesMovements = _stockMovements
                    .Where(m => m.ProductSKU == product.SKU && 
                               m.Type == MovementType.OUT && 
                               m.Date >= DateTime.Now.AddMonths(-12))
                    .Sum(m => m.Quantity);
                
                // Calcul simple du taux de rotation (ventes annuelles / stock moyen)
                var averageStock = product.Quantity + (salesMovements / 2);
                turnover[product.SKU] = averageStock > 0 ? salesMovements / averageStock : 0;
            }
            
            return turnover;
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
                    Status = ProductStatus.Actif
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
                    Status = ProductStatus.Actif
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
                    Status = ProductStatus.Actif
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
                    Status = ProductStatus.Actif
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
                    Status = ProductStatus.Actif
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
                    Status = ProductStatus.Actif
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
                    Status = ProductStatus.Actif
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
                    Status = ProductStatus.Actif
                }
            };
        }

        /// <summary>
        /// Charge des mouvements de stock d'exemple
        /// </summary>
        private static void LoadSampleStockMovements()
        {
            _stockMovements = new List<StockMovement>
            {
                new StockMovement
                {
                    Date = DateTime.Now.AddDays(-5),
                    ProductSKU = "TENT-001",
                    ProductName = "Tente 4 saisons Nordik",
                    Quantity = 10,
                    Type = MovementType.IN,
                    Reference = "PO-2024-001",
                    Description = "Réception commande fournisseur"
                },
                new StockMovement
                {
                    Date = DateTime.Now.AddDays(-4),
                    ProductSKU = "BAG-001",
                    ProductName = "Sac de couchage -20°C",
                    Quantity = 15,
                    Type = MovementType.IN,
                    Reference = "PO-2024-002",
                    Description = "Réception commande fournisseur"
                },
                new StockMovement
                {
                    Date = DateTime.Now.AddDays(-3),
                    ProductSKU = "TENT-001",
                    ProductName = "Tente 4 saisons Nordik",
                    Quantity = 2,
                    Type = MovementType.OUT,
                    Reference = "SALE-001",
                    Description = "Vente - Commande client"
                },
                new StockMovement
                {
                    Date = DateTime.Now.AddDays(-2),
                    ProductSKU = "BOOT-001",
                    ProductName = "Bottes de randonnée imperméables",
                    Quantity = 1,
                    Type = MovementType.OUT,
                    Reference = "SALE-002",
                    Description = "Vente - Commande en ligne"
                },
                new StockMovement
                {
                    Date = DateTime.Now.AddDays(-1),
                    ProductSKU = "PACK-001",
                    ProductName = "Sac à dos 65L",
                    Quantity = 3,
                    Type = MovementType.OUT,
                    Reference = "SALE-003",
                    Description = "Vente - Commande magasin"
                },
                new StockMovement
                {
                    Date = DateTime.Now.AddHours(-12),
                    ProductSKU = "JACKET-001",
                    ProductName = "Veste imperméable 3 couches",
                    Quantity = 1,
                    Type = MovementType.OUT,
                    Reference = "ADJ",
                    Description = "Ajustement - Produit endommagé"
                },
                new StockMovement
                {
                    Date = DateTime.Now.AddHours(-6),
                    ProductSKU = "STOVE-001",
                    ProductName = "Réchaud portable gaz",
                    Quantity = 5,
                    Type = MovementType.IN,
                    Reference = "RET-001",
                    Description = "Retour client - Remboursement"
                },
                new StockMovement
                {
                    Date = DateTime.Now.AddHours(-2),
                    ProductSKU = "LIGHT-001",
                    ProductName = "Lampe frontale LED 500 lumens",
                    Quantity = 4,
                    Type = MovementType.OUT,
                    Reference = "SALE-004",
                    Description = "Vente - Commande express"
                }
            };
        }

        /// <summary>
        /// Remet à zéro les données de test (pour les tests unitaires)
        /// </summary>
        public static void ResetData()
        {
            _products.Clear();
            _stockMovements.Clear();
            LoadSampleProducts();
            LoadSampleStockMovements();
        }
    }
}