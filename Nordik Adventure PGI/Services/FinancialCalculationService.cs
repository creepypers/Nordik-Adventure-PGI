using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service dédié aux calculs financiers métier selon les exigences 4.3 et 4.4
    /// </summary>
    public static class FinancialCalculationService
    {
        // Constantes pour les taux de taxes québécoises
        private const decimal TPS_RATE = 5.0m;
        private const decimal TVQ_RATE = 9.975m;

        /// <summary>
        /// Calcule la TPS (5% du sous-total)
        /// Exigence 4.1: QUAND une facture est calculée ALORS le système DOIT appliquer TPS = 5% du sous-total
        /// </summary>
        /// <param name="subtotal">Sous-total avant taxes</param>
        /// <returns>Montant de TPS</returns>
        public static decimal CalculateTPS(decimal subtotal)
        {
            try
            {
                ValidationHelper.ValidatePositiveAmount(subtotal, nameof(subtotal));
                
                var tps = Math.Round(subtotal * (TPS_RATE / 100), 2);
                
                ServiceLogger.LogInfo("FinancialCalculationService", "CalculateTPS", 
                    $"Calcul TPS: {subtotal:C} × {TPS_RATE}% = {tps:C}");
                
                return tps;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("FinancialCalculationService", "CalculateTPS", 
                    $"Erreur lors du calcul de la TPS pour le montant {subtotal:C}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul de la TPS", ex);
            }
        }

        /// <summary>
        /// Calcule la TVQ (9.975% du sous-total)
        /// Exigence 4.1: QUAND une facture est calculée ALORS le système DOIT appliquer TVQ = 9.975% du sous-total
        /// </summary>
        /// <param name="subtotal">Sous-total avant taxes</param>
        /// <returns>Montant de TVQ</returns>
        public static decimal CalculateTVQ(decimal subtotal)
        {
            try
            {
                ValidationHelper.ValidatePositiveAmount(subtotal, nameof(subtotal));
                
                var tvq = Math.Round(subtotal * (TVQ_RATE / 100), 2);
                
                ServiceLogger.LogInfo("FinancialCalculationService", "CalculateTVQ", 
                    $"Calcul TVQ: {subtotal:C} × {TVQ_RATE}% = {tvq:C}");
                
                return tvq;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("FinancialCalculationService", "CalculateTVQ", 
                    $"Erreur lors du calcul de la TVQ pour le montant {subtotal:C}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul de la TVQ", ex);
            }
        }

        /// <summary>
        /// Calcule le montant total d'une facture
        /// Exigence 4.2: QUAND le montant total est calculé ALORS le système DOIT utiliser : Sous-total + TPS + TVQ
        /// </summary>
        /// <param name="subtotal">Sous-total avant taxes</param>
        /// <returns>Montant total incluant les taxes</returns>
        public static decimal CalculateTotalWithTaxes(decimal subtotal)
        {
            try
            {
                ValidationHelper.ValidatePositiveAmount(subtotal, nameof(subtotal));
                
                var tps = CalculateTPS(subtotal);
                var tvq = CalculateTVQ(subtotal);
                var total = subtotal + tps + tvq;
                
                ServiceLogger.LogInfo("FinancialCalculationService", "CalculateTotalWithTaxes", 
                    $"Calcul total: {subtotal:C} + {tps:C} (TPS) + {tvq:C} (TVQ) = {total:C}");
                
                return total;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("FinancialCalculationService", "CalculateTotalWithTaxes", 
                    $"Erreur lors du calcul du total avec taxes pour le montant {subtotal:C}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul du total avec taxes", ex);
            }
        }

        /// <summary>
        /// Calcule le profit brut selon la formule métier
        /// Exigence 4.3: QUAND les rapports financiers sont générés ALORS le système DOIT calculer le profit brut comme : Ventes totales − Coût des produits vendus
        /// </summary>
        /// <param name="totalSales">Ventes totales</param>
        /// <param name="costOfGoodsSold">Coût des produits vendus</param>
        /// <returns>Profit brut</returns>
        public static decimal CalculateGrossProfit(decimal totalSales, decimal costOfGoodsSold)
        {
            try
            {
                ValidationHelper.ValidatePositiveAmount(totalSales, nameof(totalSales));
                ValidationHelper.ValidatePositiveAmount(costOfGoodsSold, nameof(costOfGoodsSold));
                
                var grossProfit = totalSales - costOfGoodsSold;
                
                ServiceLogger.LogInfo("FinancialCalculationService", "CalculateGrossProfit", 
                    $"Calcul profit brut: {totalSales:C} - {costOfGoodsSold:C} = {grossProfit:C}");
                
                return grossProfit;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("FinancialCalculationService", "CalculateGrossProfit", 
                    $"Erreur lors du calcul du profit brut (Ventes: {totalSales:C}, Coûts: {costOfGoodsSold:C})", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul du profit brut", ex);
            }
        }

        /// <summary>
        /// Calcule le profit net selon la formule métier
        /// Exigence 4.4: QUAND les rapports financiers sont générés ALORS le système DOIT calculer le profit net comme : Profit brut − (Salaires + Dépenses d'exploitation)
        /// </summary>
        /// <param name="grossProfit">Profit brut</param>
        /// <param name="salaries">Salaires</param>
        /// <param name="operatingExpenses">Dépenses d'exploitation</param>
        /// <returns>Profit net</returns>
        public static decimal CalculateNetProfit(decimal grossProfit, decimal salaries, decimal operatingExpenses)
        {
            try
            {
                // Le profit brut peut être négatif, mais les salaires et dépenses doivent être positifs
                ValidationHelper.ValidatePositiveAmount(salaries, nameof(salaries));
                ValidationHelper.ValidatePositiveAmount(operatingExpenses, nameof(operatingExpenses));
                
                var netProfit = grossProfit - (salaries + operatingExpenses);
                
                ServiceLogger.LogInfo("FinancialCalculationService", "CalculateNetProfit", 
                    $"Calcul profit net: {grossProfit:C} - ({salaries:C} + {operatingExpenses:C}) = {netProfit:C}");
                
                return netProfit;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("FinancialCalculationService", "CalculateNetProfit", 
                    $"Erreur lors du calcul du profit net (Profit brut: {grossProfit:C}, Salaires: {salaries:C}, Dépenses: {operatingExpenses:C})", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul du profit net", ex);
            }
        }

        /// <summary>
        /// Génère automatiquement un rapport financier mensuel
        /// Exigence 4.3: Ajouter la génération automatique des rapports mensuels
        /// </summary>
        /// <param name="year">Année du rapport</param>
        /// <param name="month">Mois du rapport (1-12)</param>
        /// <returns>Rapport financier mensuel</returns>
        public static FinancialReport GenerateMonthlyReport(int year, int month)
        {
            try
            {
                ValidationHelper.ValidateRange(year, 2000, 2100, nameof(year));
                ValidationHelper.ValidateRange(month, 1, 12, nameof(month));

                var startDate = new DateTime(year, month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                ServiceLogger.LogInfo("FinancialCalculationService", "GenerateMonthlyReport", 
                    $"Génération du rapport mensuel pour {month:D2}/{year} ({startDate:d} - {endDate:d})");

                var report = new FinancialReport
                {
                    ReportId = Guid.NewGuid().ToString(),
                    ReportName = $"Rapport Mensuel - {month:D2}/{year}",
                    ReportDate = DateTime.Now,
                    PeriodStart = startDate,
                    PeriodEnd = endDate,
                    GeneratedBy = "Système",
                    GeneratedDate = DateTime.Now
                };

                // Récupérer les données de la période
                var sales = SaleService.GetSalesByDateRange(startDate, endDate);
                var payments = PaymentService.GetPaymentsByDateRange(startDate, endDate)
                    .Where(p => p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                // Calculer les ventes totales
                report.TotalSales = sales.Sum(s => s.Total);
                report.TotalOrders = sales.Count;

                // Calculer le coût des produits vendus
                report.CostOfGoodsSold = CalculateCostOfGoodsSold(sales);

                // Calculer les taxes collectées
                var taxCalculations = CalculateTaxesFromSales(sales);
                report.TotalTPS = taxCalculations.TotalTPS;
                report.TotalTVQ = taxCalculations.TotalTVQ;
                report.TotalTaxes = report.TotalTPS + report.TotalTVQ;

                // Calculer les profits (utilisation de valeurs par défaut pour salaires et dépenses)
                report.GrossProfit = CalculateGrossProfit(report.TotalSales, report.CostOfGoodsSold);
                
                // Pour les salaires et dépenses, utiliser des valeurs par défaut ou récupérer depuis la configuration
                report.Salaries = GetMonthlySalaries(year, month);
                report.OperatingExpenses = GetMonthlyOperatingExpenses(year, month);
                report.NetProfit = CalculateNetProfit(report.GrossProfit, report.Salaries, report.OperatingExpenses);

                // Calculer les métriques clients
                var uniqueCustomers = sales.Select(s => s.CustomerName).Distinct().Count();
                report.TotalCustomers = uniqueCustomers;

                // Calculer automatiquement les valeurs dérivées
                report.CalculateValues();

                ServiceLogger.LogInfo("FinancialCalculationService", "GenerateMonthlyReport", 
                    $"Rapport généré avec succès - Ventes: {report.TotalSales:C}, Profit net: {report.NetProfit:C}");

                return report;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("FinancialCalculationService", "GenerateMonthlyReport", 
                    $"Erreur lors de la génération du rapport mensuel {month:D2}/{year}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.REPORT_GENERATION_ERROR, 
                    "Erreur lors de la génération du rapport mensuel", ex);
            }
        }

        /// <summary>
        /// Calcule les métriques de performance financière
        /// </summary>
        /// <param name="startDate">Date de début</param>
        /// <param name="endDate">Date de fin</param>
        /// <returns>Métriques de performance</returns>
        public static FinancialPerformanceMetrics CalculatePerformanceMetrics(DateTime startDate, DateTime endDate)
        {
            try
            {
                ValidationHelper.ValidateDateRange(startDate, endDate);

                ServiceLogger.LogInfo("FinancialCalculationService", "CalculatePerformanceMetrics", 
                    $"Calcul des métriques de performance pour la période {startDate:d} - {endDate:d}");

                var metrics = new FinancialPerformanceMetrics
                {
                    PeriodStart = startDate,
                    PeriodEnd = endDate,
                    CalculatedDate = DateTime.Now
                };

                // Récupérer les données
                var sales = SaleService.GetSalesByDateRange(startDate, endDate);
                var payments = PaymentService.GetPaymentsByDateRange(startDate, endDate)
                    .Where(p => p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                // Métriques de base
                metrics.TotalRevenue = sales.Sum(s => s.Total);
                metrics.TotalTransactions = sales.Count;
                metrics.AverageTransactionValue = metrics.TotalTransactions > 0 ? 
                    metrics.TotalRevenue / metrics.TotalTransactions : 0;

                // Métriques de rentabilité
                var costOfGoodsSold = CalculateCostOfGoodsSold(sales);
                metrics.GrossProfit = CalculateGrossProfit(metrics.TotalRevenue, costOfGoodsSold);
                metrics.GrossMarginPercent = metrics.TotalRevenue > 0 ? 
                    (metrics.GrossProfit / metrics.TotalRevenue) * 100 : 0;

                // Métriques de paiement
                metrics.TotalPaymentsReceived = payments.Sum(p => p.Amount);
                metrics.PaymentSuccessRate = sales.Count > 0 ? 
                    (decimal)payments.Count / sales.Count * 100 : 0;

                // Métriques de croissance (comparaison avec la période précédente)
                var previousPeriodDays = (endDate - startDate).Days;
                var previousStartDate = startDate.AddDays(-previousPeriodDays);
                var previousEndDate = startDate.AddDays(-1);
                
                var previousSales = SaleService.GetSalesByDateRange(previousStartDate, previousEndDate);
                var previousRevenue = previousSales.Sum(s => s.Total);
                
                metrics.RevenueGrowthPercent = previousRevenue > 0 ? 
                    ((metrics.TotalRevenue - previousRevenue) / previousRevenue) * 100 : 0;

                ServiceLogger.LogInfo("FinancialCalculationService", "CalculatePerformanceMetrics", 
                    $"Métriques calculées - Revenus: {metrics.TotalRevenue:C}, Marge brute: {metrics.GrossMarginPercent:F2}%");

                return metrics;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("FinancialCalculationService", "CalculatePerformanceMetrics", 
                    $"Erreur lors du calcul des métriques de performance", ex);
                throw new ServiceException(ServiceException.ErrorCodes.CALCULATION_ERROR, 
                    "Erreur lors du calcul des métriques de performance", ex);
            }
        }

        #region Méthodes privées d'assistance

        /// <summary>
        /// Calcule le coût des produits vendus pour une liste de ventes
        /// </summary>
        private static decimal CalculateCostOfGoodsSold(List<Sale> sales)
        {
            decimal totalCost = 0;

            foreach (var sale in sales)
            {
                foreach (var item in sale.Items)
                {
                    var product = ProductService.GetProductBySku(item.ProductSku);
                    if (product != null)
                    {
                        totalCost += item.Quantity * product.CostPrice;
                    }
                }
            }

            return totalCost;
        }

        /// <summary>
        /// Calcule les taxes collectées à partir des ventes
        /// </summary>
        private static (decimal TotalTPS, decimal TotalTVQ) CalculateTaxesFromSales(List<Sale> sales)
        {
            decimal totalTPS = 0;
            decimal totalTVQ = 0;

            foreach (var sale in sales)
            {
                // Calculer le sous-total (total sans taxes)
                var subtotal = sale.Total / (1 + (TPS_RATE + TVQ_RATE) / 100);
                totalTPS += CalculateTPS(subtotal);
                totalTVQ += CalculateTVQ(subtotal);
            }

            return (totalTPS, totalTVQ);
        }

        /// <summary>
        /// Obtient les salaires mensuels (valeur par défaut ou depuis configuration)
        /// </summary>
        private static decimal GetMonthlySalaries(int year, int month)
        {
            // Pour l'instant, retourner une valeur par défaut
            // Dans une implémentation complète, ceci pourrait venir d'une base de données ou configuration
            return 15000m; // Exemple: 15,000$ par mois
        }

        /// <summary>
        /// Obtient les dépenses d'exploitation mensuelles (valeur par défaut ou depuis configuration)
        /// </summary>
        private static decimal GetMonthlyOperatingExpenses(int year, int month)
        {
            // Pour l'instant, retourner une valeur par défaut
            // Dans une implémentation complète, ceci pourrait venir d'une base de données ou configuration
            return 8000m; // Exemple: 8,000$ par mois
        }

        #endregion
    }

    /// <summary>
    /// Classe pour les métriques de performance financière
    /// </summary>
    public class FinancialPerformanceMetrics
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public DateTime CalculatedDate { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalTransactions { get; set; }
        public decimal AverageTransactionValue { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal GrossMarginPercent { get; set; }
        public decimal TotalPaymentsReceived { get; set; }
        public decimal PaymentSuccessRate { get; set; }
        public decimal RevenueGrowthPercent { get; set; }
    }
}