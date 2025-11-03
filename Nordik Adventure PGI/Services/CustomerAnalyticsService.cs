using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service d'analytiques client pour tous les calculs CRM
    /// Implémente les exigences 7.1, 7.2, 7.3, 7.4, 7.5
    /// </summary>
    public static class CustomerAnalyticsService
    {
        /// <summary>
        /// Calcule le taux de fidélisation
        /// Exigence 7.1: (Clients récurrents ÷ Total clients actifs) × 100
        /// </summary>
        public static decimal CalculateRetentionRate()
        {
            try
            {
                var allCustomers = CustomerService.GetAllCustomers();
                var activeCustomers = allCustomers.Where(c => c.Status == CustomerStatus.Actif || c.Status == CustomerStatus.Fidèle).ToList();
                
                if (!activeCustomers.Any())
                    return 0;

                // Clients récurrents = clients avec plus d'une commande
                var recurringCustomers = activeCustomers.Where(c => c.TotalOrderCount > 1).ToList();
                
                var retentionRate = Math.Round((decimal)recurringCustomers.Count / activeCustomers.Count * 100, 2);
                
                ServiceLogger.LogInfo("CustomerAnalyticsService", "CalculateRetentionRate", 
                    $"Taux de fidélisation calculé: {retentionRate}% ({recurringCustomers.Count}/{activeCustomers.Count})");
                
                return retentionRate;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("CustomerAnalyticsService", "CalculateRetentionRate", 
                    "Erreur lors du calcul du taux de fidélisation", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul du taux de fidélisation", ex);
            }
        }

        /// <summary>
        /// Calcule le taux de conversion
        /// Exigence 7.2: (Prospects convertis ÷ Total prospects) × 100
        /// </summary>
        public static decimal CalculateConversionRate()
        {
            try
            {
                var allCustomers = CustomerService.GetAllCustomers();
                
                // Total des prospects actuels + clients convertis (qui étaient prospects)
                var currentProspects = allCustomers.Where(c => c.Status == CustomerStatus.Prospect).ToList();
                var convertedCustomers = allCustomers.Where(c => c.Status != CustomerStatus.Prospect && c.TotalOrderCount > 0).ToList();
                
                var totalProspects = currentProspects.Count + convertedCustomers.Count;
                
                if (totalProspects == 0)
                    return 0;

                var conversionRate = Math.Round((decimal)convertedCustomers.Count / totalProspects * 100, 2);
                
                ServiceLogger.LogInfo("CustomerAnalyticsService", "CalculateConversionRate", 
                    $"Taux de conversion calculé: {conversionRate}% ({convertedCustomers.Count}/{totalProspects})");
                
                return conversionRate;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("CustomerAnalyticsService", "CalculateConversionRate", 
                    "Erreur lors du calcul du taux de conversion", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul du taux de conversion", ex);
            }
        }

        /// <summary>
        /// Calcule le panier moyen global
        /// Exigence 7.3: Total ventes ÷ Nombre commandes
        /// </summary>
        public static decimal CalculateAverageBasket()
        {
            try
            {
                var allSales = SaleService.GetAllSales();
                
                if (!allSales.Any())
                    return 0;

                var totalSales = allSales.Sum(s => s.Total);
                var totalOrders = allSales.Count;
                
                var averageBasket = Math.Round(totalSales / totalOrders, 2);
                
                ServiceLogger.LogInfo("CustomerAnalyticsService", "CalculateAverageBasket", 
                    $"Panier moyen calculé: {averageBasket:C} ({totalSales:C}/{totalOrders})");
                
                return averageBasket;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("CustomerAnalyticsService", "CalculateAverageBasket", 
                    "Erreur lors du calcul du panier moyen", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul du panier moyen", ex);
            }
        }

        /// <summary>
        /// Calcule le chiffre d'affaires par client sur une période donnée
        /// Exigence 7.4: Somme des ventes sur la période donnée
        /// </summary>
        public static decimal CalculateCustomerRevenue(string customerId, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(customerId, nameof(customerId));
                
                var customer = CustomerService.GetCustomerById(customerId);
                if (customer == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Client non trouvé avec l'ID {customerId}");
                }

                var customerSales = SaleService.GetSalesByCustomer(customer.Name);
                
                // Filtrer par période si spécifiée
                if (startDate.HasValue)
                {
                    customerSales = customerSales.Where(s => s.Date >= startDate.Value).ToList();
                }
                
                if (endDate.HasValue)
                {
                    customerSales = customerSales.Where(s => s.Date <= endDate.Value).ToList();
                }

                var revenue = customerSales.Sum(s => s.Total);
                
                ServiceLogger.LogInfo("CustomerAnalyticsService", "CalculateCustomerRevenue", 
                    $"Chiffre d'affaires calculé pour {customer.Name}: {revenue:C} ({customerSales.Count} ventes)");
                
                return revenue;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("CustomerAnalyticsService", "CalculateCustomerRevenue", 
                    $"Erreur lors du calcul du chiffre d'affaires pour le client {customerId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    $"Erreur lors du calcul du chiffre d'affaires pour le client {customerId}", ex);
            }
        }

        /// <summary>
        /// Calcule le score client selon la formule spécifiée
        /// Exigence 7.5: (poids d'achat + fréquence d'achat + satisfaction moyenne) ÷ 3
        /// </summary>
        public static decimal CalculateCustomerScore(string customerId)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(customerId, nameof(customerId));
                
                var customer = CustomerService.GetCustomerById(customerId);
                if (customer == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Client non trouvé avec l'ID {customerId}");
                }

                // Poids d'achat (sur 10) : TotalSalesAmount / 1000 (plafonné à 10)
                decimal purchaseWeight = Math.Min(customer.TotalSalesAmount / 1000m, 10);
                
                // Fréquence d'achat (sur 10) : TotalOrderCount (plafonné à 10)
                decimal frequencyWeight = Math.Min(customer.TotalOrderCount, 10);
                
                // Satisfaction moyenne (sur 10) : AverageRating * 2 (converti sur 10)
                decimal satisfactionWeight = customer.AverageRating * 2;
                
                var customerScore = Math.Round((purchaseWeight + frequencyWeight + satisfactionWeight) / 3, 2);
                
                ServiceLogger.LogInfo("CustomerAnalyticsService", "CalculateCustomerScore", 
                    $"Score calculé pour {customer.Name}: {customerScore} (Achat: {purchaseWeight}, Fréquence: {frequencyWeight}, Satisfaction: {satisfactionWeight})");
                
                return customerScore;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("CustomerAnalyticsService", "CalculateCustomerScore", 
                    $"Erreur lors du calcul du score pour le client {customerId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    $"Erreur lors du calcul du score pour le client {customerId}", ex);
            }
        }

        /// <summary>
        /// Calcule les métriques complètes pour un client spécifique
        /// </summary>
        public static CustomerMetrics CalculateCustomerMetrics(string customerId)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(customerId, nameof(customerId));
                
                var customer = CustomerService.GetCustomerById(customerId);
                if (customer == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Client non trouvé avec l'ID {customerId}");
                }

                var metrics = new CustomerMetrics
                {
                    CustomerId = customerId,
                    AverageBasket = customer.AverageOrderValue,
                    CustomerScore = CalculateCustomerScore(customerId),
                    CustomerLifetimeValue = customer.TotalSalesAmount,
                    CalculationDate = DateTime.Now,
                    PeriodStart = DateTime.Now.AddYears(-1),
                    PeriodEnd = DateTime.Now
                };

                ServiceLogger.LogInfo("CustomerAnalyticsService", "CalculateCustomerMetrics", 
                    $"Métriques calculées pour le client {customer.Name}");
                
                return metrics;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("CustomerAnalyticsService", "CalculateCustomerMetrics", 
                    $"Erreur lors du calcul des métriques pour le client {customerId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    $"Erreur lors du calcul des métriques pour le client {customerId}", ex);
            }
        }

        /// <summary>
        /// Calcule les métriques globales de tous les clients
        /// </summary>
        public static CustomerMetrics CalculateGlobalMetrics()
        {
            try
            {
                var allCustomers = CustomerService.GetAllCustomers();
                var currentMonth = DateTime.Now;
                var startOfMonth = new DateTime(currentMonth.Year, currentMonth.Month, 1);
                
                var metrics = new CustomerMetrics
                {
                    CustomerId = string.Empty, // Métriques globales
                    RetentionRate = CalculateRetentionRate(),
                    ConversionRate = CalculateConversionRate(),
                    AverageBasket = CalculateAverageBasket(),
                    TotalActiveCustomers = allCustomers.Count(c => c.Status == CustomerStatus.Actif),
                    TotalProspects = allCustomers.Count(c => c.Status == CustomerStatus.Prospect),
                    TotalLoyalCustomers = allCustomers.Count(c => c.Status == CustomerStatus.Fidèle),
                    TotalInactiveCustomers = allCustomers.Count(c => c.Status == CustomerStatus.Inactif),
                    NewCustomersThisMonth = allCustomers.Count(c => c.CreatedDate >= startOfMonth),
                    CalculationDate = DateTime.Now,
                    PeriodStart = startOfMonth,
                    PeriodEnd = DateTime.Now
                };

                // Calculer les ventes du mois
                var allSales = SaleService.GetAllSales();
                var salesThisMonth = allSales.Where(s => s.Date >= startOfMonth);
                metrics.TotalSalesThisMonth = salesThisMonth.Sum(s => s.Total);

                // Calculer la fréquence moyenne des commandes
                var customersWithOrders = allCustomers.Where(c => c.TotalOrderCount > 0).ToList();
                if (customersWithOrders.Any())
                {
                    var totalMonthsActive = customersWithOrders.Sum(c => 
                        Math.Max(1, (DateTime.Now - c.CreatedDate).Days / 30.0));
                    var totalOrders = customersWithOrders.Sum(c => c.TotalOrderCount);
                    metrics.AverageOrderFrequency = Math.Round((decimal)(totalOrders / totalMonthsActive), 2);
                }

                ServiceLogger.LogInfo("CustomerAnalyticsService", "CalculateGlobalMetrics", 
                    $"Métriques globales calculées - {metrics.TotalActiveCustomers} clients actifs, {metrics.TotalProspects} prospects");
                
                return metrics;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("CustomerAnalyticsService", "CalculateGlobalMetrics", 
                    "Erreur lors du calcul des métriques globales", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul des métriques globales", ex);
            }
        }

        /// <summary>
        /// Calcule la valeur vie client (Customer Lifetime Value)
        /// </summary>
        public static decimal CalculateCustomerLifetimeValue(string customerId)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(customerId, nameof(customerId));
                
                var customer = CustomerService.GetCustomerById(customerId);
                if (customer == null)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.NOT_FOUND, 
                        $"Client non trouvé avec l'ID {customerId}");
                }

                // CLV simple = Total des achats du client
                // Pour une version plus sophistiquée, on pourrait projeter les achats futurs
                var clv = customer.TotalSalesAmount;
                
                ServiceLogger.LogInfo("CustomerAnalyticsService", "CalculateCustomerLifetimeValue", 
                    $"CLV calculée pour {customer.Name}: {clv:C}");
                
                return clv;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("CustomerAnalyticsService", "CalculateCustomerLifetimeValue", 
                    $"Erreur lors du calcul de la CLV pour le client {customerId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    $"Erreur lors du calcul de la CLV pour le client {customerId}", ex);
            }
        }

        /// <summary>
        /// Obtient les top clients par chiffre d'affaires
        /// </summary>
        public static List<Customer> GetTopCustomersByRevenue(int count = 10)
        {
            try
            {
                var allCustomers = CustomerService.GetAllCustomers();
                
                var topCustomers = allCustomers
                    .Where(c => c.TotalSalesAmount > 0)
                    .OrderByDescending(c => c.TotalSalesAmount)
                    .Take(count)
                    .ToList();
                
                ServiceLogger.LogInfo("CustomerAnalyticsService", "GetTopCustomersByRevenue", 
                    $"Top {count} clients par chiffre d'affaires récupérés");
                
                return topCustomers;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("CustomerAnalyticsService", "GetTopCustomersByRevenue", 
                    "Erreur lors de la récupération des top clients", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la récupération des top clients", ex);
            }
        }

        /// <summary>
        /// Obtient les clients par score (du plus élevé au plus bas)
        /// </summary>
        public static List<Customer> GetCustomersByScore(int count = 10)
        {
            try
            {
                var allCustomers = CustomerService.GetAllCustomers();
                
                var customersByScore = allCustomers
                    .Where(c => c.TotalOrderCount > 0) // Seulement les clients avec des commandes
                    .OrderByDescending(c => c.CustomerScore)
                    .Take(count)
                    .ToList();
                
                ServiceLogger.LogInfo("CustomerAnalyticsService", "GetCustomersByScore", 
                    $"Top {count} clients par score récupérés");
                
                return customersByScore;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("CustomerAnalyticsService", "GetCustomersByScore", 
                    "Erreur lors de la récupération des clients par score", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la récupération des clients par score", ex);
            }
        }

        /// <summary>
        /// Calcule les métriques de performance pour une période donnée
        /// </summary>
        public static CustomerMetrics CalculatePerformanceMetrics(DateTime startDate, DateTime endDate)
        {
            try
            {
                ValidationHelper.ValidateDateRange(startDate, endDate);
                
                var allCustomers = CustomerService.GetAllCustomers();
                var allSales = SaleService.GetAllSales();
                
                // Filtrer les ventes par période
                var periodSales = allSales.Where(s => s.Date >= startDate && s.Date <= endDate).ToList();
                
                // Clients créés pendant la période
                var newCustomers = allCustomers.Where(c => c.CreatedDate >= startDate && c.CreatedDate <= endDate).ToList();
                
                var metrics = new CustomerMetrics
                {
                    CustomerId = string.Empty,
                    RetentionRate = CalculateRetentionRate(),
                    ConversionRate = CalculateConversionRate(),
                    AverageBasket = periodSales.Any() ? Math.Round(periodSales.Sum(s => s.Total) / periodSales.Count, 2) : 0,
                    TotalActiveCustomers = allCustomers.Count(c => c.Status == CustomerStatus.Actif),
                    TotalProspects = allCustomers.Count(c => c.Status == CustomerStatus.Prospect),
                    TotalLoyalCustomers = allCustomers.Count(c => c.Status == CustomerStatus.Fidèle),
                    TotalInactiveCustomers = allCustomers.Count(c => c.Status == CustomerStatus.Inactif),
                    NewCustomersThisMonth = newCustomers.Count,
                    TotalSalesThisMonth = periodSales.Sum(s => s.Total),
                    CalculationDate = DateTime.Now,
                    PeriodStart = startDate,
                    PeriodEnd = endDate
                };
                
                ServiceLogger.LogInfo("CustomerAnalyticsService", "CalculatePerformanceMetrics", 
                    $"Métriques de performance calculées pour la période {startDate:yyyy-MM-dd} à {endDate:yyyy-MM-dd}");
                
                return metrics;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("CustomerAnalyticsService", "CalculatePerformanceMetrics", 
                    "Erreur lors du calcul des métriques de performance", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul des métriques de performance", ex);
            }
        }
    }
}