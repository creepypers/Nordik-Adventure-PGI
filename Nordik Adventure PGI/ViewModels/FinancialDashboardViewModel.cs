using System;
using System.Collections.ObjectModel;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.ViewModels
{
    /// <summary>
    /// ViewModel for the Financial Dashboard
    /// </summary>
    public class FinancialDashboardViewModel : ViewModelBase
    {
        private decimal _totalRevenue;
        private decimal _totalExpenses;
        private decimal _netProfit;
        private decimal _monthlyRevenue;
        private decimal _monthlyExpenses;
        private int _pendingInvoices;
        private ObservableCollection<Sale> _recentTransactions;

        public FinancialDashboardViewModel()
        {
            _recentTransactions = new ObservableCollection<Sale>();
            LoadFinancialData();
            UpdateStatistics();
        }

        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set => SetProperty(ref _totalRevenue, value);
        }

        public decimal TotalExpenses
        {
            get => _totalExpenses;
            set => SetProperty(ref _totalExpenses, value);
        }

        public decimal NetProfit
        {
            get => _netProfit;
            set => SetProperty(ref _netProfit, value);
        }

        public decimal MonthlyRevenue
        {
            get => _monthlyRevenue;
            set => SetProperty(ref _monthlyRevenue, value);
        }

        public decimal MonthlyExpenses
        {
            get => _monthlyExpenses;
            set => SetProperty(ref _monthlyExpenses, value);
        }

        public int PendingInvoices
        {
            get => _pendingInvoices;
            set => SetProperty(ref _pendingInvoices, value);
        }

        public ObservableCollection<Sale> RecentTransactions
        {
            get => _recentTransactions;
            set => SetProperty(ref _recentTransactions, value);
        }

        /// <summary>
        /// Loads financial data from services
        /// </summary>
        public void LoadFinancialData()
        {
            RecentTransactions.Clear();
            
            // Load recent sales
            var sales = SaleService.GetAllSales()
                .OrderByDescending(s => s.Date)
                .Take(10);
            
            foreach (var sale in sales)
            {
                RecentTransactions.Add(sale);
            }
        }

        /// <summary>
        /// Updates financial statistics
        /// </summary>
        public void UpdateStatistics()
        {
            var allSales = SaleService.GetAllSales();
            var allExpenses = ExpenseService.GetAllExpenses();
            var allInvoices = InvoiceService.GetAllInvoices();

            // Total revenue from all sales
            TotalRevenue = allSales.Sum(s => s.Total);

            // Total expenses
            TotalExpenses = allExpenses.Sum(e => e.Amount);

            // Net profit
            NetProfit = TotalRevenue - TotalExpenses;

            // Monthly calculations
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            MonthlyRevenue = allSales
                .Where(s => s.Date.Month == currentMonth && s.Date.Year == currentYear)
                .Sum(s => s.Total);

            MonthlyExpenses = allExpenses
                .Where(e => e.Date.Month == currentMonth && e.Date.Year == currentYear)
                .Sum(e => e.Amount);

            // Pending invoices
            PendingInvoices = allInvoices.Count(i => i.Status != "Payé");
        }

        /// <summary>
        /// Gets profit margin percentage
        /// </summary>
        public decimal ProfitMargin
        {
            get
            {
                if (TotalRevenue == 0)
                    return 0;
                return (NetProfit / TotalRevenue) * 100;
            }
        }
    }
}
