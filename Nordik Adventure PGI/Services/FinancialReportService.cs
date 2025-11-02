using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour générer les rapports financiers et analyses
    /// </summary>
    public static class FinancialReportService
    {
        /// <summary>
        /// Génère un résumé du tableau de bord avec calculs en temps réel
        /// </summary>
        public static FinancialDashboardSummary GetDashboardSummary()
        {
            var summary = new FinancialDashboardSummary();

            // Récupérer les données de tous les services
            var allSales = SaleService.GetAllSales();
            var allPayments = PaymentService.GetAllPayments();
            var allCustomers = CustomerService.GetAllCustomers();
            var allProducts = ProductService.GetAllProducts();

            // Calculer les totaux
            summary.TotalSales = allSales.Sum(s => s.Total);
            summary.TotalPayments = allPayments.Where(p => p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase))
                                              .Sum(p => p.Amount);

            // Calculer les factures impayées
            var allInvoices = InvoiceService.GetAllInvoices();
            summary.OutstandingInvoices = CalculateOutstandingInvoices(allInvoices, allPayments);

            // Statistiques générales
            summary.TotalCustomers = allCustomers.Count;
            summary.ActiveProducts = allProducts.Count(p => p.Status == ProductStatus.Active);
            summary.LowStockProducts = allProducts.Count(p => p.IsLowStock);

            // Ventes et paiements récents (derniers 30 jours)
            summary.RecentSales = SaleService.GetRecentSales(30);
            summary.RecentPayments = PaymentService.GetRecentPayments(30);

            return summary;
        }

        /// <summary>
        /// Génère un rapport de ventes pour une période donnée
        /// </summary>
        public static SalesReport GetSalesReport(DateTime startDate, DateTime endDate)
        {
            var report = new SalesReport
            {
                StartDate = startDate,
                EndDate = endDate
            };

            // Récupérer les ventes de la période
            var sales = SaleService.GetSalesByDateRange(startDate, endDate);
            report.Sales = sales;

            // Calculer les totaux
            report.TotalSales = sales.Sum(s => s.Total);
            report.TotalTransactions = sales.Count;
            report.AverageTransactionValue = report.TotalTransactions > 0 ? 
                report.TotalSales / report.TotalTransactions : 0;

            // Analyser par méthode de paiement
            report.SalesByPaymentMethod = sales
                .GroupBy(s => s.PaymentMethod)
                .ToDictionary(g => g.Key, g => g.Sum(s => s.Total));

            // Analyser par client
            report.SalesByCustomer = sales
                .GroupBy(s => s.CustomerName)
                .ToDictionary(g => g.Key, g => g.Sum(s => s.Total));

            // Analyser par produit (quantités vendues)
            report.SalesByProduct = sales
                .SelectMany(s => s.Items)
                .GroupBy(item => item.ProductName)
                .ToDictionary(g => g.Key, g => g.Sum(item => item.Quantity));

            return report;
        }

        /// <summary>
        /// Génère un rapport de paiements pour une période donnée
        /// </summary>
        public static PaymentReport GetPaymentReport(DateTime startDate, DateTime endDate)
        {
            var report = new PaymentReport
            {
                StartDate = startDate,
                EndDate = endDate
            };

            // Récupérer les paiements de la période
            var payments = PaymentService.GetPaymentsByDateRange(startDate, endDate);
            report.Payments = payments;

            // Calculer les totaux (seulement les paiements reçus)
            var receivedPayments = payments.Where(p => p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase)).ToList();
            report.TotalPayments = receivedPayments.Sum(p => p.Amount);
            report.TotalTransactions = receivedPayments.Count;
            report.AveragePaymentValue = report.TotalTransactions > 0 ? 
                report.TotalPayments / report.TotalTransactions : 0;

            // Analyser par méthode de paiement
            report.PaymentsByMethod = receivedPayments
                .GroupBy(p => p.PaymentMethod)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));

            // Analyser par client
            report.PaymentsByCustomer = receivedPayments
                .GroupBy(p => p.CustomerName)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));

            // Analyser par statut (tous les paiements)
            report.PaymentsByStatus = payments
                .GroupBy(p => p.Status)
                .ToDictionary(g => g.Key, g => g.Count());

            return report;
        }

        /// <summary>
        /// Génère des analyses client
        /// </summary>
        public static CustomerAnalytics GetCustomerAnalytics()
        {
            var analytics = new CustomerAnalytics();
            var allCustomers = CustomerService.GetAllCustomers();
            var allSales = SaleService.GetAllSales();

            // Calculer les performances par client
            var customerPerformances = allCustomers.Select(customer =>
            {
                var customerSales = allSales.Where(s => s.CustomerName.Equals(customer.Name, StringComparison.OrdinalIgnoreCase)).ToList();
                var lastSale = customerSales.OrderByDescending(s => s.Date).FirstOrDefault();

                return new CustomerPerformance
                {
                    CustomerName = customer.Name,
                    TotalPurchases = customer.TotalPurchases,
                    TotalOrders = customer.TotalOrders,
                    AverageOrderValue = customer.TotalOrders > 0 ? customer.TotalPurchases / customer.TotalOrders : 0,
                    LastOrderDate = lastSale?.Date.ToString("dd/MM/yyyy") ?? "Aucune commande"
                };
            }).ToList();

            // Top clients (par volume d'achat)
            analytics.TopCustomers = customerPerformances
                .Where(cp => cp.TotalPurchases > 0)
                .OrderByDescending(cp => cp.TotalPurchases)
                .Take(10)
                .ToList();

            // Nouveaux clients (clients avec une seule commande récente)
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);
            analytics.NewCustomers = customerPerformances
                .Where(cp => cp.TotalOrders == 1)
                .Where(cp => allSales.Any(s => s.CustomerName.Equals(cp.CustomerName, StringComparison.OrdinalIgnoreCase) && s.Date >= thirtyDaysAgo))
                .OrderByDescending(cp => cp.TotalPurchases)
                .ToList();

            // Statistiques générales
            var activeCustomers = customerPerformances.Where(cp => cp.TotalOrders > 0).ToList();
            analytics.TotalActiveCustomers = activeCustomers.Count;
            analytics.AverageOrderValue = activeCustomers.Count > 0 ? 
                activeCustomers.Average(cp => cp.AverageOrderValue) : 0;

            // Taux de rétention (clients avec plus d'une commande)
            var returningCustomers = activeCustomers.Count(cp => cp.TotalOrders > 1);
            analytics.CustomerRetentionRate = activeCustomers.Count > 0 ? 
                (decimal)returningCustomers / activeCustomers.Count * 100 : 0;

            // Répartition par région (basée sur la province)
            analytics.CustomersByRegion = allCustomers
                .GroupBy(c => c.Province)
                .ToDictionary(g => g.Key, g => g.Count());

            return analytics;
        }

        /// <summary>
        /// Génère des analyses de performance des produits
        /// </summary>
        public static ProductPerformance GetProductPerformance()
        {
            var performance = new ProductPerformance();
            var allProducts = ProductService.GetAllProducts();
            var allSales = SaleService.GetAllSales();

            // Calculer les données de vente par produit
            var productSalesData = allProducts.Select(product =>
            {
                var productSales = allSales
                    .SelectMany(s => s.Items)
                    .Where(item => item.ProductSku.Equals(product.SKU, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                var unitsSold = productSales.Sum(item => item.Quantity);
                var revenue = productSales.Sum(item => item.Total);
                var margin = product.SalePrice > 0 ? 
                    ((product.SalePrice - product.CostPrice) / product.SalePrice) * 100 : 0;

                return new ProductSalesData
                {
                    Name = product.Name,
                    SKU = product.SKU,
                    Category = product.Category,
                    UnitsSold = unitsSold,
                    Revenue = revenue,
                    Margin = margin,
                    CurrentStock = product.Quantity
                };
            }).ToList();

            // Produits les plus vendus (par quantité)
            performance.TopSellingProducts = productSalesData
                .Where(psd => psd.UnitsSold > 0)
                .OrderByDescending(psd => psd.UnitsSold)
                .Take(10)
                .ToList();

            // Produits peu performants (faibles ventes et stock élevé)
            performance.LowPerformingProducts = productSalesData
                .Where(psd => psd.UnitsSold < 5 && psd.CurrentStock > 10)
                .OrderBy(psd => psd.UnitsSold)
                .Take(10)
                .ToList();

            // Performance par catégorie
            performance.ProductsByCategory = productSalesData
                .GroupBy(psd => psd.Category)
                .Select(g => new ProductSalesData
                {
                    Name = g.Key,
                    Category = g.Key,
                    UnitsSold = g.Sum(psd => psd.UnitsSold),
                    Revenue = g.Sum(psd => psd.Revenue),
                    Margin = g.Average(psd => psd.Margin),
                    CurrentStock = g.Sum(psd => psd.CurrentStock)
                })
                .OrderByDescending(psd => psd.Revenue)
                .ToList();

            // Statistiques générales
            performance.TotalRevenue = productSalesData.Sum(psd => psd.Revenue);
            performance.TotalUnitsSold = productSalesData.Sum(psd => psd.UnitsSold);
            performance.AverageMargin = productSalesData.Count > 0 ? 
                productSalesData.Average(psd => psd.Margin) : 0;

            return performance;
        }

        /// <summary>
        /// Calcule le montant des factures impayées
        /// </summary>
        private static decimal CalculateOutstandingInvoices(List<Invoice> invoices, List<Payment> payments)
        {
            decimal outstanding = 0;

            foreach (var invoice in invoices)
            {
                var invoiceTotal = invoice.Sale?.Total ?? 0;
                var totalPayments = payments
                    .Where(p => p.InvoiceNumber.Equals(invoice.InvoiceNumber, StringComparison.OrdinalIgnoreCase) &&
                               p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase))
                    .Sum(p => p.Amount);

                var balance = invoiceTotal - totalPayments;
                if (balance > 0)
                {
                    outstanding += balance;
                }
            }

            return outstanding;
        }

        /// <summary>
        /// Génère un rapport de profit et perte pour une période
        /// </summary>
        public static Dictionary<string, decimal> GetProfitLossReport(DateTime startDate, DateTime endDate)
        {
            var report = new Dictionary<string, decimal>();

            // Revenus (ventes de la période)
            var sales = SaleService.GetSalesByDateRange(startDate, endDate);
            var totalRevenue = sales.Sum(s => s.Total);
            report["Revenus totaux"] = totalRevenue;

            // Coût des marchandises vendues
            var costOfGoodsSold = CalculateCostOfGoodsSold(sales);
            report["Coût des marchandises vendues"] = costOfGoodsSold;

            // Marge brute
            var grossMargin = totalRevenue - costOfGoodsSold;
            report["Marge brute"] = grossMargin;

            // Profit net (simplifié - sans frais d'exploitation)
            report["Profit net"] = grossMargin;

            return report;
        }

        /// <summary>
        /// Calcule le coût des marchandises vendues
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
        /// Obtient les métriques de performance pour une période
        /// </summary>
        public static Dictionary<string, object> GetPerformanceMetrics(DateTime startDate, DateTime endDate)
        {
            var metrics = new Dictionary<string, object>();

            var sales = SaleService.GetSalesByDateRange(startDate, endDate);
            var payments = PaymentService.GetPaymentsByDateRange(startDate, endDate);

            // Métriques de vente
            metrics["Nombre de ventes"] = sales.Count;
            metrics["Valeur moyenne des ventes"] = sales.Count > 0 ? sales.Average(s => s.Total) : 0;
            metrics["Plus grosse vente"] = sales.Count > 0 ? sales.Max(s => s.Total) : 0;

            // Métriques de paiement
            var receivedPayments = payments.Where(p => p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase)).ToList();
            metrics["Nombre de paiements"] = receivedPayments.Count;
            metrics["Valeur moyenne des paiements"] = receivedPayments.Count > 0 ? receivedPayments.Average(p => p.Amount) : 0;

            // Taux de conversion (paiements reçus vs total des paiements)
            metrics["Taux de réussite des paiements"] = payments.Count > 0 ? 
                (decimal)receivedPayments.Count / payments.Count * 100 : 0;

            return metrics;
        }
    }
}