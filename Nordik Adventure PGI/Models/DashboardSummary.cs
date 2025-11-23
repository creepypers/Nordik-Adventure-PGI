namespace Nordik_Adventure_PGI.Models
{
    public class DashboardSummary
    {
        public decimal TotalSales { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetProfit { get; set; }
        public decimal TotalPayments { get; set; }
        public decimal OutstandingInvoices { get; set; }
        public int TotalCustomers { get; set; }
        public int ActiveProducts { get; set; }
        public int LowStockProducts { get; set; }
    }
}
