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

        private ObservableCollection<Payment> _payments;
        private int _receivedPaymentsCount;
        private int _pendingPaymentsCount;
        private decimal _totalPaymentsAmount;

        public FinancialDashboardViewModel()
        {
            _recentTransactions = new ObservableCollection<Sale>();
            _payments = new ObservableCollection<Payment>();
            LoadFinancialData();
            UpdateStatistics();
        }

        public ObservableCollection<Payment> Payments
        {
            get => _payments;
            set => SetProperty(ref _payments, value);
        }

        public int ReceivedPaymentsCount
        {
            get => _receivedPaymentsCount;
            set => SetProperty(ref _receivedPaymentsCount, value);
        }

        public int PendingPaymentsCount
        {
            get => _pendingPaymentsCount;
            set => SetProperty(ref _pendingPaymentsCount, value);
        }

        public decimal TotalPaymentsAmount
        {
            get => _totalPaymentsAmount;
            set => SetProperty(ref _totalPaymentsAmount, value);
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

            // Load payments
            Payments.Clear();
            var payments = PaymentService.GetAllPayments();
            foreach (var payment in payments)
            {
                Payments.Add(payment);
            }
        }

        private int _activeCustomers;
        private decimal _revenueChange;

        public int ActiveCustomers
        {
            get => _activeCustomers;
            set => SetProperty(ref _activeCustomers, value);
        }

        public decimal RevenueChange
        {
            get => _revenueChange;
            set => SetProperty(ref _revenueChange, value);
        }

        private decimal _stockValue;

        public decimal StockValue
        {
            get => _stockValue;
            set => SetProperty(ref _stockValue, value);
        }

        /// <summary>
        /// Updates financial statistics
        /// </summary>
        public void UpdateStatistics()
        {
            var allSales = SaleService.GetAllSales();
            var allExpenses = ExpenseService.GetAllExpenses();
            var allInvoices = InvoiceService.GetAllInvoices();
            var allCustomers = CustomerService.GetAllCustomers();
            var allProducts = ProductService.GetAllProducts();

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

            // Active customers
            ActiveCustomers = allCustomers.Count(c => c.Status == "Actif");

            // Stock value
            StockValue = allProducts.Sum(p => p.StockQuantity * p.Cost);

            // Revenue change (vs last month)
            var lastMonth = DateTime.Now.AddMonths(-1);
            var lastMonthRevenue = allSales
                .Where(s => s.Date.Month == lastMonth.Month && s.Date.Year == lastMonth.Year)
                .Sum(s => s.Total);

            if (lastMonthRevenue > 0)
            {
                RevenueChange = ((MonthlyRevenue - lastMonthRevenue) / lastMonthRevenue) * 100;
            }
            else
            {
                RevenueChange = MonthlyRevenue > 0 ? 100 : 0;
            }

            // Calculate Payment Statistics
            if (Payments != null)
            {
                ReceivedPaymentsCount = Payments.Count(p => p.Status == "Completed" || p.Status == "Paid");
                PendingPaymentsCount = Payments.Count(p => p.Status == "Pending");
                TotalPaymentsAmount = Payments.Sum(p => p.Amount);
            }
        }

        public void RefreshAllData()
        {
            LoadFinancialData();
            UpdateStatistics();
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

        public decimal StockTurnover
        {
            get
            {
                if (StockValue == 0) return 0;
                return TotalExpenses / StockValue;
            }
        }
    }
}
