using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour gérer tous les mouvements de stock et les alertes de réapprovisionnement
    /// Exigences : 1.6, 1.7, 1.8, 8.2, 8.3
    /// </summary>
    public static class StockMovementService
    {
        private static List<StockMovement> _stockMovements = new();
        private static List<StockAlert> _stockAlerts = new();
        private static readonly object _lockObject = new object();

        /// <summary>
        /// Événement déclenché lors d'un mouvement de stock
        /// </summary>
        public static event EventHandler<StockMovementEventArgs>? StockMovementProcessed;

        /// <summary>
        /// Événement déclenché lors de la création d'une alerte de stock
        /// </summary>
        public static event EventHandler<StockAlertEventArgs>? StockAlertCreated;

        static StockMovementService()
        {
            LoadSampleData();
        }

        #region Gestion des Mouvements de Stock

        /// <summary>
        /// Enregistre un mouvement de stock et met à jour automatiquement le stock du produit
        /// Exigences 1.7, 1.8: Mise à jour automatique du stock lors des achats (IN) et ventes (OUT)
        /// </summary>
        /// <param name="productSku">SKU du produit</param>
        /// <param name="quantity">Quantité du mouvement</param>
        /// <param name="movementType">Type de mouvement (IN/OUT/Adjustment)</param>
        /// <param name="reference">Référence du document (facture, bon de commande, etc.)</param>
        /// <param name="description">Description du mouvement</param>
        /// <param name="employeeId">ID de l'employé qui effectue le mouvement</param>
        /// <returns>True si le mouvement a été enregistré avec succès</returns>
        public static async Task<bool> ProcessStockMovementAsync(string productSku, int quantity, 
            MovementType movementType, string reference = "", string description = "", string employeeId = "")
        {
            try
            {
                lock (_lockObject)
                {
                    var product = ProductService.GetProductBySku(productSku);
                    if (product == null)
                    {
                        ServiceLogger.LogWarning("StockMovementService", "ProcessStockMovement", 
                            $"Produit non trouvé: {productSku}");
                        return false;
                    }

                    // Vérifier la disponibilité pour les sorties
                    if (movementType == MovementType.OUT && product.AvailableStock < quantity)
                    {
                        ServiceLogger.LogWarning("StockMovementService", "ProcessStockMovement", 
                            $"Stock insuffisant pour {productSku}. Disponible: {product.AvailableStock}, Demandé: {quantity}");
                        return false;
                    }

                    // Créer le mouvement de stock
                    var movement = new StockMovement
                    {
                        Date = DateTime.Now,
                        ProductSKU = productSku,
                        ProductName = product.Name,
                        Quantity = quantity,
                        Type = movementType,
                        Reference = reference,
                        Description = description
                    };

                    _stockMovements.Add(movement);

                    // Mettre à jour le stock du produit
                    UpdateProductStock(product, quantity, movementType);

                    // Vérifier les alertes de réapprovisionnement
                    CheckReorderAlerts(product);

                    ServiceLogger.LogInfo("StockMovementService", "ProcessStockMovement", 
                        $"Mouvement de stock traité: {productSku}, {movementType}, Quantité: {quantity}");

                    // Déclencher l'événement
                    StockMovementProcessed?.Invoke(null, new StockMovementEventArgs(movement, product));

                    return true;
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("StockMovementService", "ProcessStockMovement", 
                    $"Erreur lors du traitement du mouvement de stock pour {productSku}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Erreur lors du traitement du mouvement de stock", ex);
            }
        }

        /// <summary>
        /// Met à jour le stock d'un produit selon le type de mouvement
        /// </summary>
        private static void UpdateProductStock(Product product, int quantity, MovementType movementType)
        {
            switch (movementType)
            {
                case MovementType.IN:
                    product.Quantity += quantity;
                    break;
                case MovementType.OUT:
                    product.Quantity = Math.Max(0, product.Quantity - quantity);
                    break;
                case MovementType.Adjustment:
                    // Pour les ajustements, la quantité représente la nouvelle valeur
                    product.Quantity = quantity;
                    break;
            }

            product.LastUpdated = DateTime.Now;
        }

        /// <summary>
        /// Traite automatiquement les mouvements de stock lors d'un achat fournisseur
        /// Exigence 1.7: Mise à jour automatique du stock lors des achats (IN)
        /// </summary>
        /// <param name="purchaseOrderId">ID du bon de commande</param>
        /// <param name="items">Articles reçus</param>
        /// <returns>True si tous les mouvements ont été traités</returns>
        public static async Task<bool> ProcessPurchaseReceiptAsync(string purchaseOrderId, List<PurchaseItem> items)
        {
            try
            {
                var allSuccessful = true;

                foreach (var item in items)
                {
                    var success = await ProcessStockMovementAsync(
                        item.ProductSku,
                        item.Quantity,
                        MovementType.IN,
                        purchaseOrderId,
                        $"Réception achat - {item.ProductName}",
                        "SYSTEM"
                    );

                    if (!success)
                    {
                        allSuccessful = false;
                        ServiceLogger.LogWarning("StockMovementService", "ProcessPurchaseReceipt", 
                            $"Échec du traitement pour l'article {item.ProductSku}");
                    }
                }

                if (allSuccessful)
                {
                    ServiceLogger.LogInfo("StockMovementService", "ProcessPurchaseReceipt", 
                        $"Réception d'achat {purchaseOrderId} traitée avec succès");
                }

                return allSuccessful;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("StockMovementService", "ProcessPurchaseReceipt", 
                    $"Erreur lors du traitement de la réception d'achat {purchaseOrderId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Traite automatiquement les mouvements de stock lors d'une vente
        /// Exigence 1.8: Diminution automatique du stock lors des ventes (OUT)
        /// </summary>
        /// <param name="saleId">ID de la vente</param>
        /// <param name="items">Articles vendus</param>
        /// <returns>True si tous les mouvements ont été traités</returns>
        public static async Task<bool> ProcessSaleMovementsAsync(string saleId, List<SaleItem> items)
        {
            try
            {
                // Vérifier d'abord la disponibilité de tous les articles
                foreach (var item in items)
                {
                    var product = ProductService.GetProductBySku(item.ProductSku);
                    if (product == null || product.AvailableStock < item.Quantity)
                    {
                        ServiceLogger.LogWarning("StockMovementService", "ProcessSaleMovements", 
                            $"Stock insuffisant pour la vente {saleId}. Produit: {item.ProductSku}");
                        return false;
                    }
                }

                // Traiter tous les mouvements
                var allSuccessful = true;
                foreach (var item in items)
                {
                    var success = await ProcessStockMovementAsync(
                        item.ProductSku,
                        item.Quantity,
                        MovementType.OUT,
                        saleId,
                        $"Vente - {item.ProductName}",
                        "SYSTEM"
                    );

                    if (!success)
                    {
                        allSuccessful = false;
                        ServiceLogger.LogWarning("StockMovementService", "ProcessSaleMovements", 
                            $"Échec du traitement pour l'article {item.ProductSku}");
                    }
                }

                if (allSuccessful)
                {
                    ServiceLogger.LogInfo("StockMovementService", "ProcessSaleMovements", 
                        $"Vente {saleId} traitée avec succès");
                }

                return allSuccessful;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("StockMovementService", "ProcessSaleMovements", 
                    $"Erreur lors du traitement de la vente {saleId}", ex);
                throw;
            }
        }

        #endregion

        #region Système d'Alertes de Réapprovisionnement

        /// <summary>
        /// Vérifie et crée les alertes de réapprovisionnement pour un produit
        /// Exigence 1.6: Génération d'alerte "À commander" quand le stock atteint le seuil
        /// </summary>
        /// <param name="product">Produit à vérifier</param>
        private static void CheckReorderAlerts(Product product)
        {
            try
            {
                // Vérifier si une alerte active existe déjà pour ce produit
                var existingAlert = _stockAlerts.FirstOrDefault(a => 
                    a.ProductSKU == product.SKU && 
                    !a.IsResolved && 
                    (a.AlertType == StockAlertType.LowStock || a.AlertType == StockAlertType.ReorderRequired));

                if (product.Quantity <= 0)
                {
                    // Stock épuisé
                    if (existingAlert == null || existingAlert.AlertType != StockAlertType.OutOfStock)
                    {
                        CreateStockAlert(product, StockAlertType.OutOfStock, StockAlertSeverity.Critical,
                            $"Stock épuisé pour {product.Name}");
                    }
                }
                else if (product.NeedsReorder)
                {
                    // Réapprovisionnement nécessaire
                    if (existingAlert == null)
                    {
                        CreateStockAlert(product, StockAlertType.ReorderRequired, StockAlertSeverity.Warning,
                            $"Réapprovisionnement requis pour {product.Name} (Stock: {product.AvailableStock}, Minimum: {product.MinimumStock})");
                    }
                }
                else if (product.IsLowStock)
                {
                    // Stock faible
                    if (existingAlert == null)
                    {
                        CreateStockAlert(product, StockAlertType.LowStock, StockAlertSeverity.Info,
                            $"Stock faible pour {product.Name} (Stock: {product.Quantity}, Seuil: {product.Threshold})");
                    }
                }
                else if (existingAlert != null)
                {
                    // Le stock est revenu à un niveau acceptable, résoudre l'alerte
                    ResolveStockAlert(existingAlert.AlertId, "SYSTEM", "Stock reconstitué automatiquement");
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("StockMovementService", "CheckReorderAlerts", 
                    $"Erreur lors de la vérification des alertes pour {product.SKU}", ex);
            }
        }

        /// <summary>
        /// Crée une nouvelle alerte de stock
        /// </summary>
        /// <param name="product">Produit concerné</param>
        /// <param name="alertType">Type d'alerte</param>
        /// <param name="severity">Niveau de sévérité</param>
        /// <param name="message">Message de l'alerte</param>
        private static void CreateStockAlert(Product product, StockAlertType alertType, 
            StockAlertSeverity severity, string message)
        {
            var alert = new StockAlert
            {
                AlertId = Guid.NewGuid().ToString(),
                ProductSKU = product.SKU,
                ProductName = product.Name,
                AlertType = alertType,
                Severity = severity,
                Message = message,
                CreatedDate = DateTime.Now,
                CurrentStock = product.Quantity,
                ThresholdValue = alertType == StockAlertType.LowStock ? product.Threshold : product.MinimumStock,
                IsResolved = false
            };

            _stockAlerts.Add(alert);

            ServiceLogger.LogInfo("StockMovementService", "CreateStockAlert", 
                $"Alerte créée: {alertType} pour {product.SKU}");

            // Déclencher l'événement
            StockAlertCreated?.Invoke(null, new StockAlertEventArgs(alert, product));
        }

        /// <summary>
        /// Résout une alerte de stock
        /// </summary>
        /// <param name="alertId">ID de l'alerte</param>
        /// <param name="resolvedBy">Utilisateur qui résout l'alerte</param>
        /// <param name="resolutionNotes">Notes de résolution</param>
        /// <returns>True si l'alerte a été résolue</returns>
        public static bool ResolveStockAlert(string alertId, string resolvedBy, string resolutionNotes = "")
        {
            try
            {
                var alert = _stockAlerts.FirstOrDefault(a => a.AlertId == alertId);
                if (alert != null && !alert.IsResolved)
                {
                    alert.IsResolved = true;
                    alert.ResolvedDate = DateTime.Now;
                    alert.ResolvedBy = resolvedBy;
                    alert.ResolutionNotes = resolutionNotes;

                    ServiceLogger.LogInfo("StockMovementService", "ResolveStockAlert", 
                        $"Alerte {alertId} résolue par {resolvedBy}");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("StockMovementService", "ResolveStockAlert", 
                    $"Erreur lors de la résolution de l'alerte {alertId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Vérifie toutes les alertes de réapprovisionnement pour tous les produits
        /// </summary>
        public static async Task CheckAllReorderAlertsAsync()
        {
            try
            {
                var products = ProductService.GetAllProducts();
                foreach (var product in products.Where(p => p.Status == ProductStatus.Actif))
                {
                    CheckReorderAlerts(product);
                }

                ServiceLogger.LogInfo("StockMovementService", "CheckAllReorderAlerts", 
                    $"Vérification des alertes terminée pour {products.Count} produits");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("StockMovementService", "CheckAllReorderAlerts", 
                    "Erreur lors de la vérification globale des alertes", ex);
                throw;
            }
        }

        #endregion

        #region Méthodes de Consultation

        /// <summary>
        /// Obtient tous les mouvements de stock
        /// </summary>
        /// <returns>Liste des mouvements de stock triés par date décroissante</returns>
        public static List<StockMovement> GetAllStockMovements()
        {
            return _stockMovements.OrderByDescending(m => m.Date).ToList();
        }

        /// <summary>
        /// Obtient les mouvements de stock pour un produit spécifique
        /// </summary>
        /// <param name="productSku">SKU du produit</param>
        /// <returns>Liste des mouvements pour le produit</returns>
        public static List<StockMovement> GetStockMovementsByProduct(string productSku)
        {
            return _stockMovements
                .Where(m => m.ProductSKU.Equals(productSku, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(m => m.Date)
                .ToList();
        }

        /// <summary>
        /// Obtient les mouvements de stock par plage de dates
        /// </summary>
        /// <param name="startDate">Date de début</param>
        /// <param name="endDate">Date de fin</param>
        /// <returns>Liste des mouvements dans la plage</returns>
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
        /// <param name="movementType">Type de mouvement</param>
        /// <returns>Liste des mouvements du type spécifié</returns>
        public static List<StockMovement> GetStockMovementsByType(MovementType movementType)
        {
            return _stockMovements
                .Where(m => m.Type == movementType)
                .OrderByDescending(m => m.Date)
                .ToList();
        }

        /// <summary>
        /// Obtient les mouvements récents
        /// </summary>
        /// <param name="count">Nombre de mouvements à retourner</param>
        /// <returns>Liste des mouvements récents</returns>
        public static List<StockMovement> GetRecentStockMovements(int count = 10)
        {
            return _stockMovements
                .OrderByDescending(m => m.Date)
                .Take(count)
                .ToList();
        }

        /// <summary>
        /// Obtient toutes les alertes de stock actives
        /// </summary>
        /// <returns>Liste des alertes non résolues</returns>
        public static List<StockAlert> GetActiveStockAlerts()
        {
            return _stockAlerts
                .Where(a => !a.IsResolved)
                .OrderByDescending(a => a.Severity)
                .ThenByDescending(a => a.CreatedDate)
                .ToList();
        }

        /// <summary>
        /// Obtient toutes les alertes de stock (actives et résolues)
        /// </summary>
        /// <returns>Liste de toutes les alertes</returns>
        public static List<StockAlert> GetAllStockAlerts()
        {
            return _stockAlerts
                .OrderByDescending(a => a.CreatedDate)
                .ToList();
        }

        /// <summary>
        /// Obtient les alertes de stock par type
        /// </summary>
        /// <param name="alertType">Type d'alerte</param>
        /// <param name="activeOnly">Si true, retourne seulement les alertes actives</param>
        /// <returns>Liste des alertes du type spécifié</returns>
        public static List<StockAlert> GetStockAlertsByType(StockAlertType alertType, bool activeOnly = true)
        {
            var query = _stockAlerts.Where(a => a.AlertType == alertType);
            
            if (activeOnly)
            {
                query = query.Where(a => !a.IsResolved);
            }

            return query.OrderByDescending(a => a.CreatedDate).ToList();
        }

        #endregion

        #region Méthodes Utilitaires

        /// <summary>
        /// Effectue un ajustement de stock avec création de mouvement
        /// </summary>
        /// <param name="productSku">SKU du produit</param>
        /// <param name="newQuantity">Nouvelle quantité</param>
        /// <param name="reason">Raison de l'ajustement</param>
        /// <returns>True si l'ajustement a été effectué</returns>
        public static async Task<bool> AdjustStockAsync(string productSku, int newQuantity, string reason = "Ajustement d'inventaire")
        {
            try
            {
                var product = ProductService.GetProductBySku(productSku);
                if (product == null)
                    return false;

                var oldQuantity = product.Quantity;
                var success = await ProcessStockMovementAsync(productSku, newQuantity, MovementType.Adjustment, 
                    "ADJ", $"{reason} (Ancien: {oldQuantity}, Nouveau: {newQuantity})");

                if (success)
                {
                    ServiceLogger.LogInfo("StockMovementService", "AdjustStock", 
                        $"Ajustement de stock effectué pour {productSku}: {oldQuantity} → {newQuantity}");
                }

                return success;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("StockMovementService", "AdjustStock", 
                    $"Erreur lors de l'ajustement de stock pour {productSku}", ex);
                throw;
            }
        }

        /// <summary>
        /// Calcule les statistiques des mouvements de stock
        /// </summary>
        /// <returns>Statistiques des mouvements</returns>
        public static StockMovementStatistics GetStockMovementStatistics()
        {
            try
            {
                var today = DateTime.Today;
                var thisMonth = new DateTime(today.Year, today.Month, 1);
                var thisYear = new DateTime(today.Year, 1, 1);

                return new StockMovementStatistics
                {
                    TotalMovements = _stockMovements.Count,
                    MovementsToday = _stockMovements.Count(m => m.Date.Date == today),
                    MovementsThisMonth = _stockMovements.Count(m => m.Date >= thisMonth),
                    MovementsThisYear = _stockMovements.Count(m => m.Date >= thisYear),
                    InMovements = _stockMovements.Count(m => m.Type == MovementType.IN),
                    OutMovements = _stockMovements.Count(m => m.Type == MovementType.OUT),
                    AdjustmentMovements = _stockMovements.Count(m => m.Type == MovementType.Adjustment),
                    ActiveAlerts = _stockAlerts.Count(a => !a.IsResolved),
                    CriticalAlerts = _stockAlerts.Count(a => !a.IsResolved && a.Severity == StockAlertSeverity.Critical)
                };
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("StockMovementService", "GetStockMovementStatistics", 
                    "Erreur lors du calcul des statistiques", ex);
                throw;
            }
        }

        /// <summary>
        /// Nettoie les anciennes alertes résolues
        /// </summary>
        /// <param name="olderThanDays">Supprimer les alertes résolues plus anciennes que X jours</param>
        /// <returns>Nombre d'alertes supprimées</returns>
        public static int CleanupOldAlerts(int olderThanDays = 30)
        {
            try
            {
                var cutoffDate = DateTime.Now.AddDays(-olderThanDays);
                var alertsToRemove = _stockAlerts
                    .Where(a => a.IsResolved && a.ResolvedDate.HasValue && a.ResolvedDate.Value < cutoffDate)
                    .ToList();

                foreach (var alert in alertsToRemove)
                {
                    _stockAlerts.Remove(alert);
                }

                ServiceLogger.LogInfo("StockMovementService", "CleanupOldAlerts", 
                    $"{alertsToRemove.Count} anciennes alertes supprimées");

                return alertsToRemove.Count;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("StockMovementService", "CleanupOldAlerts", 
                    "Erreur lors du nettoyage des alertes", ex);
                throw;
            }
        }

        /// <summary>
        /// Obtient les mouvements de stock récents
        /// </summary>
        /// <param name="days">Nombre de jours à inclure (par défaut 30)</param>
        /// <returns>Liste des mouvements récents</returns>
        public static List<StockMovement> GetRecentMovements(int days = 30)
        {
            try
            {
                var cutoffDate = DateTime.Now.AddDays(-days);
                return _stockMovements
                    .Where(m => m.Date >= cutoffDate)
                    .OrderByDescending(m => m.Date)
                    .ToList();
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("StockMovementService", "GetRecentMovements", 
                    "Erreur lors de la récupération des mouvements récents", ex);
                return new List<StockMovement>();
            }
        }

        /// <summary>
        /// Obtient les mouvements de stock par période
        /// </summary>
        /// <param name="startDate">Date de début</param>
        /// <param name="endDate">Date de fin</param>
        /// <returns>Liste des mouvements dans la période</returns>
        public static List<StockMovement> GetMovementsByPeriod(DateTime startDate, DateTime endDate)
        {
            try
            {
                return _stockMovements
                    .Where(m => m.Date >= startDate && m.Date <= endDate)
                    .OrderByDescending(m => m.Date)
                    .ToList();
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("StockMovementService", "GetMovementsByPeriod", 
                    "Erreur lors de la récupération des mouvements par période", ex);
                return new List<StockMovement>();
            }
        }

        #endregion

        #region Données d'Exemple

        /// <summary>
        /// Charge des données d'exemple pour les tests
        /// </summary>
        private static void LoadSampleData()
        {
            // Quelques mouvements d'exemple
            _stockMovements.AddRange(new[]
            {
                new StockMovement
                {
                    Date = DateTime.Now.AddDays(-5),
                    ProductSKU = "SKU001",
                    ProductName = "Produit Test 1",
                    Quantity = 50,
                    Type = MovementType.IN,
                    Reference = "PO001",
                    Description = "Réception initiale"
                },
                new StockMovement
                {
                    Date = DateTime.Now.AddDays(-3),
                    ProductSKU = "SKU001",
                    ProductName = "Produit Test 1",
                    Quantity = 10,
                    Type = MovementType.OUT,
                    Reference = "SALE001",
                    Description = "Vente client"
                }
            });
        }

        #endregion
    }

    #region Classes d'Événements et de Statistiques

    /// <summary>
    /// Arguments d'événement pour les mouvements de stock
    /// </summary>
    public class StockMovementEventArgs : EventArgs
    {
        public StockMovement Movement { get; }
        public Product Product { get; }

        public StockMovementEventArgs(StockMovement movement, Product product)
        {
            Movement = movement;
            Product = product;
        }
    }

    /// <summary>
    /// Arguments d'événement pour les alertes de stock
    /// </summary>
    public class StockAlertEventArgs : EventArgs
    {
        public StockAlert Alert { get; }
        public Product Product { get; }

        public StockAlertEventArgs(StockAlert alert, Product product)
        {
            Alert = alert;
            Product = product;
        }
    }

    /// <summary>
    /// Statistiques des mouvements de stock
    /// </summary>
    public class StockMovementStatistics
    {
        public int TotalMovements { get; set; }
        public int MovementsToday { get; set; }
        public int MovementsThisMonth { get; set; }
        public int MovementsThisYear { get; set; }
        public int InMovements { get; set; }
        public int OutMovements { get; set; }
        public int AdjustmentMovements { get; set; }
        public int ActiveAlerts { get; set; }
        public int CriticalAlerts { get; set; }
    }

    /// <summary>
    /// Représente un article d'achat pour les réceptions
    /// </summary>
    public class PurchaseItem
    {
        public string ProductSku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
    }

    #endregion
}