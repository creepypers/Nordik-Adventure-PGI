using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour gérer les ventes
    /// </summary>
    public static class SaleService
    {
        private static List<Sale> _sales = new();
        private static int _nextSaleNumber = 1;

        static SaleService()
        {
            LoadSampleSales();
        }

        /// <summary>
        /// Obtient toutes les ventes
        /// </summary>
        public static List<Sale> GetAllSales()
        {
            try
            {
                ServiceLogger.LogInfo("SaleService", "GetAllSales", $"Récupération de {_sales.Count} ventes");
                return _sales.ToList();
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("SaleService", "GetAllSales", "Erreur lors de la récupération des ventes", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la récupération des ventes", ex);
            }
        }

        /// <summary>
        /// Trouve une vente par son ID
        /// </summary>
        public static Sale? GetSaleById(string saleId)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(saleId, nameof(saleId));
                
                var sale = _sales.FirstOrDefault(s => s.SaleId.Equals(saleId, StringComparison.OrdinalIgnoreCase));
                if (sale == null)
                {
                    ServiceLogger.LogWarning("SaleService", "GetSaleById", $"Vente non trouvée avec l'ID: {saleId}");
                }
                else
                {
                    ServiceLogger.LogInfo("SaleService", "GetSaleById", $"Vente trouvée: {saleId}");
                }
                
                return sale;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("SaleService", "GetSaleById", $"Erreur lors de la recherche de la vente {saleId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la recherche de la vente {saleId}", ex);
            }
        }

        /// <summary>
        /// Crée une nouvelle vente
        /// </summary>
        public static void CreateSale(Sale sale)
        {
            try
            {
                ValidationHelper.ValidateNotNull(sale, nameof(sale));

                // Générer un ID automatique si nécessaire
                if (string.IsNullOrEmpty(sale.SaleId))
                {
                    sale.SaleId = GenerateNextSaleId();
                }

                // Vérifier que l'ID n'existe pas déjà
                if (_sales.Any(s => s.SaleId.Equals(sale.SaleId, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.DUPLICATE_KEY, 
                        $"Une vente avec l'ID {sale.SaleId} existe déjà.");
                }

                // Valider les données de la vente
                ValidateSaleData(sale);

                _sales.Add(sale);

                // Déclencher la mise à jour de cohérence des données
                DataConsistencyService.OnSaleCreated(sale);
                
                ServiceLogger.LogCritical("SaleService", "CreateSale", 
                    $"Vente créée avec succès: {sale.SaleId} pour {sale.CustomerName}, montant: {sale.Total:C}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("SaleService", "CreateSale", "Erreur lors de la création de la vente", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la création de la vente", ex);
            }
        }

        /// <summary>
        /// Met à jour une vente existante
        /// </summary>
        public static void UpdateSale(Sale sale)
        {
            try
            {
                ValidationHelper.ValidateNotNull(sale, nameof(sale));
                ValidationHelper.ValidateNotNullOrWhiteSpace(sale.SaleId, nameof(sale.SaleId));

                var existingSale = GetSaleById(sale.SaleId);
                if (existingSale == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Aucune vente trouvée avec l'ID {sale.SaleId}.");
                }

                // Valider les données de la vente
                ValidateSaleData(sale);

                // Remplacer la vente existante
                var index = _sales.IndexOf(existingSale);
                _sales[index] = sale;

                // Déclencher la mise à jour de cohérence des données
                DataConsistencyService.OnSaleUpdated(existingSale, sale);
                
                ServiceLogger.LogCritical("SaleService", "UpdateSale", 
                    $"Vente mise à jour: {sale.SaleId}, nouveau montant: {sale.Total:C}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("SaleService", "UpdateSale", $"Erreur lors de la mise à jour de la vente {sale?.SaleId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la mise à jour de la vente {sale?.SaleId}", ex);
            }
        }

        /// <summary>
        /// Supprime une vente
        /// </summary>
        public static void DeleteSale(string saleId)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(saleId, nameof(saleId));
                
                var sale = GetSaleById(saleId);
                if (sale == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Aucune vente trouvée avec l'ID {saleId}.");
                }

                _sales.Remove(sale);

                // Déclencher la restauration de cohérence des données
                DataConsistencyService.OnSaleDeleted(sale);
                
                ServiceLogger.LogCritical("SaleService", "DeleteSale", 
                    $"Vente supprimée: {saleId}, montant restauré: {sale.Total:C}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("SaleService", "DeleteSale", $"Erreur lors de la suppression de la vente {saleId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la suppression de la vente {saleId}", ex);
            }
        }

        /// <summary>
        /// Obtient les ventes d'un client spécifique
        /// </summary>
        public static List<Sale> GetSalesByCustomer(string customerName)
        {
            try
            {
                if (string.IsNullOrEmpty(customerName))
                {
                    ServiceLogger.LogWarning("SaleService", "GetSalesByCustomer", "Nom de client vide fourni");
                    return new List<Sale>();
                }

                var sales = _sales.Where(s => s.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase))
                            .OrderByDescending(s => s.Date)
                            .ToList();

                ServiceLogger.LogInfo("SaleService", "GetSalesByCustomer", 
                    $"Trouvé {sales.Count} ventes pour le client: {customerName}");
                
                return sales;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("SaleService", "GetSalesByCustomer", $"Erreur lors de la recherche des ventes pour {customerName}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la recherche des ventes pour le client {customerName}", ex);
            }
        }

        /// <summary>
        /// Obtient les ventes dans une plage de dates
        /// </summary>
        public static List<Sale> GetSalesByDateRange(DateTime startDate, DateTime endDate)
        {
            try
            {
                ValidationHelper.ValidateDateRange(startDate, endDate, "plage de dates des ventes");

                var sales = _sales.Where(s => s.Date.Date >= startDate.Date && s.Date.Date <= endDate.Date)
                            .OrderByDescending(s => s.Date)
                            .ToList();

                ServiceLogger.LogInfo("SaleService", "GetSalesByDateRange", 
                    $"Trouvé {sales.Count} ventes entre {startDate:yyyy-MM-dd} et {endDate:yyyy-MM-dd}");
                
                return sales;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("SaleService", "GetSalesByDateRange", $"Erreur lors de la recherche des ventes par date", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la recherche des ventes par plage de dates", ex);
            }
        }

        /// <summary>
        /// Obtient les ventes par statut de paiement
        /// </summary>
        public static List<Sale> GetSalesByPaymentStatus(string paymentStatus)
        {
            try
            {
                if (string.IsNullOrEmpty(paymentStatus))
                {
                    ServiceLogger.LogWarning("SaleService", "GetSalesByPaymentStatus", "Statut de paiement vide fourni");
                    return new List<Sale>();
                }

                var sales = _sales.Where(s => s.PaymentStatus.Equals(paymentStatus, StringComparison.OrdinalIgnoreCase))
                            .OrderByDescending(s => s.Date)
                            .ToList();

                ServiceLogger.LogInfo("SaleService", "GetSalesByPaymentStatus", 
                    $"Trouvé {sales.Count} ventes avec le statut: {paymentStatus}");
                
                return sales;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("SaleService", "GetSalesByPaymentStatus", $"Erreur lors de la recherche des ventes par statut {paymentStatus}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la recherche des ventes par statut de paiement", ex);
            }
        }

        /// <summary>
        /// Obtient les ventes récentes (derniers 30 jours)
        /// </summary>
        public static List<Sale> GetRecentSales(int days = 30)
        {
            try
            {
                if (days <= 0)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                        $"Le nombre de jours doit être positif. Valeur reçue: {days}");
                }

                var cutoffDate = DateTime.Now.AddDays(-days);
                var sales = _sales.Where(s => s.Date >= cutoffDate)
                            .OrderByDescending(s => s.Date)
                            .ToList();

                ServiceLogger.LogInfo("SaleService", "GetRecentSales", 
                    $"Trouvé {sales.Count} ventes récentes (derniers {days} jours)");
                
                return sales;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("SaleService", "GetRecentSales", $"Erreur lors de la recherche des ventes récentes", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la recherche des ventes récentes", ex);
            }
        }

        /// <summary>
        /// Calcule le total des ventes pour une période
        /// </summary>
        public static decimal GetTotalSalesAmount(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                if (startDate.HasValue && endDate.HasValue)
                {
                    ValidationHelper.ValidateDateRange(startDate.Value, endDate.Value, "période de calcul des ventes");
                }

                var sales = _sales.AsQueryable();

                if (startDate.HasValue)
                    sales = sales.Where(s => s.Date.Date >= startDate.Value.Date);

                if (endDate.HasValue)
                    sales = sales.Where(s => s.Date.Date <= endDate.Value.Date);

                var total = sales.Sum(s => s.Total);
                var count = sales.Count();

                ServiceLogger.LogInfo("SaleService", "GetTotalSalesAmount", 
                    $"Calculé le total de {total:C} sur {count} ventes pour la période {startDate?.ToString("yyyy-MM-dd") ?? "début"} à {endDate?.ToString("yyyy-MM-dd") ?? "fin"}");
                
                return total;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("SaleService", "GetTotalSalesAmount", "Erreur lors du calcul du total des ventes", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors du calcul du total des ventes", ex);
            }
        }

        /// <summary>
        /// Génère le prochain ID de vente
        /// </summary>
        private static string GenerateNextSaleId()
        {
            var year = DateTime.Now.Year;
            string saleId;
            
            do
            {
                saleId = $"V-{year}-{_nextSaleNumber:D3}";
                _nextSaleNumber++;
            }
            while (_sales.Any(s => s.SaleId.Equals(saleId, StringComparison.OrdinalIgnoreCase)));

            return saleId;
        }

        /// <summary>
        /// Valide les données d'une vente avec gestion d'erreurs améliorée
        /// </summary>
        private static void ValidateSaleData(Sale sale)
        {
            try
            {
                // Validation du nom du client
                ValidationHelper.ValidateNotNullOrWhiteSpace(sale.CustomerName, nameof(sale.CustomerName));

                // Validation des articles
                if (sale.Items == null || !sale.Items.Any())
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                        "La vente doit contenir au moins un article.");
                }

                // Vérifier que le client existe
                var customer = CustomerService.GetCustomerByName(sale.CustomerName);
                if (customer == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Le client '{sale.CustomerName}' n'existe pas.");
                }

                // Vérifier la disponibilité des produits
                foreach (var item in sale.Items)
                {
                    if (item.Quantity <= 0)
                    {
                        throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                            $"La quantité pour le produit {item.ProductName} doit être positive. Quantité reçue: {item.Quantity}");
                    }

                    var product = ProductService.GetProductBySku(item.ProductSku);
                    if (product == null)
                    {
                        throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                            $"Le produit avec le SKU {item.ProductSku} n'existe pas.");
                    }

                    if (product.Quantity < item.Quantity)
                    {
                        throw new ServiceException(ServiceException.ErrorCodes.INSUFFICIENT_STOCK, 
                            $"Stock insuffisant pour le produit {item.ProductName}. Stock disponible: {product.Quantity}, quantité demandée: {item.Quantity}");
                    }

                    // Validation du prix unitaire
                    ValidationHelper.ValidatePositiveAmount(item.UnitPrice, $"Prix unitaire de {item.ProductName}");
                }

                // Validation des montants
                ValidationHelper.ValidateNonNegativeAmount(sale.Subtotal, nameof(sale.Subtotal));
                ValidationHelper.ValidateNonNegativeAmount(sale.TPS, nameof(sale.TPS));
                ValidationHelper.ValidateNonNegativeAmount(sale.TVQ, nameof(sale.TVQ));
                ValidationHelper.ValidateNonNegativeAmount(sale.Total, nameof(sale.Total));

                // Recalculer les totaux pour s'assurer de la cohérence
                sale.CalculateTotals();

                ServiceLogger.LogInfo("SaleService", "ValidateSaleData", 
                    $"Validation réussie pour la vente {sale.SaleId ?? "nouvelle"} - {sale.Items.Count} articles, total: {sale.Total:C}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("SaleService", "ValidateSaleData", "Erreur lors de la validation de la vente", ex);
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    "Erreur lors de la validation des données de la vente", ex);
            }
        }

        /// <summary>
        /// Charge des ventes d'exemple
        /// </summary>
        private static void LoadSampleSales()
        {
            _sales = new List<Sale>();

            // Vente 1 - Jean Tremblay
            var sale1 = new Sale
            {
                SaleId = "V-2025-001",
                Date = DateTime.Now.AddDays(-5),
                CustomerName = "Jean Tremblay",
                PaymentStatus = "Payé",
                PaymentMethod = "Carte de crédit"
            };
            sale1.Items = new List<SaleItem>
            {
                new SaleItem { ProductSku = "TENT-001", ProductName = "Tente 4 saisons Nordik", Quantity = 2, UnitPrice = 450.00m },
                new SaleItem { ProductSku = "BAG-001", ProductName = "Sac de couchage -20°C", Quantity = 2, UnitPrice = 120.00m }
            };
            sale1.CalculateTotals();
            _sales.Add(sale1);

            // Vente 2 - Marie Dubois
            var sale2 = new Sale
            {
                SaleId = "V-2025-002",
                Date = DateTime.Now.AddDays(-3),
                CustomerName = "Marie Dubois",
                PaymentStatus = "En attente",
                PaymentMethod = "Virement"
            };
            sale2.Items = new List<SaleItem>
            {
                new SaleItem { ProductSku = "BOOT-001", ProductName = "Bottes de randonnée imperméables", Quantity = 1, UnitPrice = 180.00m }
            };
            sale2.CalculateTotals();
            _sales.Add(sale2);

            // Vente 3 - Pierre Gagnon
            var sale3 = new Sale
            {
                SaleId = "V-2025-003",
                Date = DateTime.Now.AddDays(-7),
                CustomerName = "Pierre Gagnon",
                PaymentStatus = "Payé",
                PaymentMethod = "Comptant"
            };
            sale3.Items = new List<SaleItem>
            {
                new SaleItem { ProductSku = "PACK-001", ProductName = "Sac à dos 65L", Quantity = 1, UnitPrice = 220.00m },
                new SaleItem { ProductSku = "LIGHT-001", ProductName = "Lampe frontale LED 500 lumens", Quantity = 2, UnitPrice = 65.00m }
            };
            sale3.CalculateTotals();
            _sales.Add(sale3);

            // Vente 4 - Sophie Lavoie
            var sale4 = new Sale
            {
                SaleId = "V-2025-004",
                Date = DateTime.Now.AddDays(-2),
                CustomerName = "Sophie Lavoie",
                PaymentStatus = "Partiellement payé",
                PaymentMethod = "Carte de crédit"
            };
            sale4.Items = new List<SaleItem>
            {
                new SaleItem { ProductSku = "JACKET-001", ProductName = "Veste imperméable 3 couches", Quantity = 3, UnitPrice = 350.00m },
                new SaleItem { ProductSku = "STOVE-001", ProductName = "Réchaud portable gaz", Quantity = 2, UnitPrice = 85.00m }
            };
            sale4.CalculateTotals();
            _sales.Add(sale4);

            // Vente 5 - Marc Bouchard
            var sale5 = new Sale
            {
                SaleId = "V-2025-005",
                Date = DateTime.Now.AddDays(-1),
                CustomerName = "Marc Bouchard",
                PaymentStatus = "En attente",
                PaymentMethod = "Chèque"
            };
            sale5.Items = new List<SaleItem>
            {
                new SaleItem { ProductSku = "ROPE-001", ProductName = "Corde d'escalade 60m", Quantity = 1, UnitPrice = 280.00m },
                new SaleItem { ProductSku = "TENT-001", ProductName = "Tente 4 saisons Nordik", Quantity = 1, UnitPrice = 450.00m }
            };
            sale5.CalculateTotals();
            _sales.Add(sale5);

            // Vente 6 - Isabelle Roy
            var sale6 = new Sale
            {
                SaleId = "V-2025-006",
                Date = DateTime.Now.AddHours(-6),
                CustomerName = "Isabelle Roy",
                PaymentStatus = "Payé",
                PaymentMethod = "Carte de débit"
            };
            sale6.Items = new List<SaleItem>
            {
                new SaleItem { ProductSku = "BAG-001", ProductName = "Sac de couchage -20°C", Quantity = 1, UnitPrice = 120.00m },
                new SaleItem { ProductSku = "LIGHT-001", ProductName = "Lampe frontale LED 500 lumens", Quantity = 1, UnitPrice = 65.00m }
            };
            sale6.CalculateTotals();
            _sales.Add(sale6);

            // Mettre à jour le compteur pour les prochains IDs
            _nextSaleNumber = 7;
        }

        /// <summary>
        /// Remet à zéro les données de test (pour les tests unitaires)
        /// </summary>
        public static void ResetData()
        {
            _sales.Clear();
            _nextSaleNumber = 1;
            LoadSampleSales();
        }
    }
}