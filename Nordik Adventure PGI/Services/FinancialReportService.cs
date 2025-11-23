using System;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;

namespace Nordik_Adventure_PGI.Services
{
    public static class FinancialReportService
    {
        public static DashboardSummary GetDashboardSummary()
        {
            using var context = new NordikContext();
            var totalSales = context.Sales.Sum(s => (decimal?)s.Total) ?? 0;
            var totalExpenses = context.Expenses.Sum(e => (decimal?)e.Amount) ?? 0;
            var totalPayments = context.Payments.Sum(p => (decimal?)p.Amount) ?? 0;
            var outstandingInvoices = context.Invoices.Where(i => i.Status != "Payée").Sum(i => (decimal?)(i.TotalAmount - i.AmountPaid)) ?? 0;
            var totalCustomers = context.Customers.Count();
            var activeProducts = context.Products.Count(p => p.IsActive);
            var lowStockProducts = context.Products.Count(p => p.StockQuantity <= p.MinimumStock);

            return new DashboardSummary
            {
                TotalSales = totalSales,
                TotalRevenue = totalSales,
                TotalExpenses = totalExpenses,
                NetProfit = totalSales - totalExpenses,
                TotalPayments = totalPayments,
                OutstandingInvoices = outstandingInvoices,
                TotalCustomers = totalCustomers,
                ActiveProducts = activeProducts,
                LowStockProducts = lowStockProducts
            };
        }

        public static CustomerAnalytics GetCustomerAnalytics()
        {
            using var context = new NordikContext();
            var topCustomers = context.Customers.OrderByDescending(c => c.TotalPurchases).Take(10).ToList();
            var totalOrders = context.Sales.Count();
            var totalSales = context.Sales.Sum(s => (decimal?)s.Total) ?? 0;
            var avgOrderValue = totalOrders > 0 ? totalSales / totalOrders : 0;

            return new CustomerAnalytics
            {
                TopCustomers = topCustomers,
                AverageOrderValue = avgOrderValue,
                CustomerRetentionRate = 0.85
            };
        }

        public static ProductPerformance GetProductPerformance()
        {
            using var context = new NordikContext();
            var topProducts = context.SaleItems
                .GroupBy(si => si.ProductName)
                .Select(g => new ProductPerformanceItem
                {
                    Name = g.Key,
                    UnitsSold = g.Sum(si => si.Quantity),
                    Revenue = g.Sum(si => si.Total)
                })
                .OrderByDescending(p => p.Revenue)
                .Take(10)
                .ToList();

            var totalRevenue = topProducts.Sum(p => p.Revenue);
            var totalUnits = topProducts.Sum(p => p.UnitsSold);

            return new ProductPerformance
            {
                TotalRevenue = totalRevenue,
                TotalUnitsSold = totalUnits,
                AverageMargin = 0.25,
                TopSellingProducts = topProducts
            };
        }

        public static ProfitLossReport GetProfitLossReport(DateTime startDate, DateTime endDate)
        {
            using var context = new NordikContext();
            var sales = context.Sales.Where(s => s.Date >= startDate && s.Date <= endDate).Sum(s => (decimal?)s.Total) ?? 0;
            var expenses = context.Expenses.Where(e => e.Date >= startDate && e.Date <= endDate).Sum(e => (decimal?)e.Amount) ?? 0;
            
            return new ProfitLossReport
            {
                TotalRevenue = sales,
                CostOfGoodsSold = 0, // Not implemented yet
                GrossProfit = sales,
                OperatingExpenses = expenses,
                NetProfit = sales - expenses
            };
        }
    }
}
