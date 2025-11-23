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
            
            return new DashboardSummary
            {
                TotalSales = totalSales,
                TotalRevenue = totalSales, // Simplified
                TotalExpenses = totalExpenses,
                NetProfit = totalSales - totalExpenses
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
