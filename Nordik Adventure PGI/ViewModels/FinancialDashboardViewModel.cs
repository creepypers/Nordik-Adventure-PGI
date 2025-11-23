using System;
using System.Collections.ObjectModel;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;
using System.Windows.Media;
using System.Windows;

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
        private ObservableCollection<TransactionData> _recentTransactions;

        private ObservableCollection<Payment> _payments;
        private int _receivedPaymentsCount;
        private int _pendingPaymentsCount;
        private decimal _totalPaymentsAmount;

        private ObservableCollection<StockAlertData> _stockAlerts;
        private ObservableCollection<CustomerAcquisitionData> _customerAcquisitionTrend;
        private ObservableCollection<CategoryRevenueData> _customerRatingDistribution;

        private int _activeCampaignsCount;
        private decimal _totalMarketingBudget;
        private decimal _marketingROI;
        private int _totalInteractions;
        private int _openInteractions;
        private ObservableCollection<CampaignPerformanceData> _campaignPerformance;
        private ObservableCollection<InteractionTypeData> _interactionTypeDistribution;

        private ObservableCollection<CampaignBudgetVsActualData> _campaignBudgetVsActual;
        private PointCollection _interactionsTrendPoints;

        public FinancialDashboardViewModel()
        {
            _recentTransactions = new ObservableCollection<TransactionData>();
            _payments = new ObservableCollection<Payment>();
            _salesTrendPoints = new PointCollection();
            _revenueVsExpensesData = new ObservableCollection<RevenueExpenseData>();
            _profitMarginPoints = new PointCollection();
            _revenueByCategory = new ObservableCollection<CategoryRevenueData>();
            _topExpenses = new ObservableCollection<ExpenseData>();
            _cashFlowForecast = new ObservableCollection<CashFlowData>();
            _stockAlerts = new ObservableCollection<StockAlertData>();
            _customerAcquisitionTrend = new ObservableCollection<CustomerAcquisitionData>();
            _customerRatingDistribution = new ObservableCollection<CategoryRevenueData>();
            _campaignPerformance = new ObservableCollection<CampaignPerformanceData>();
            _interactionTypeDistribution = new ObservableCollection<InteractionTypeData>();
            _campaignBudgetVsActual = new ObservableCollection<CampaignBudgetVsActualData>();
            _interactionsTrendPoints = new PointCollection();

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

        public ObservableCollection<TransactionData> RecentTransactions
        {
            get => _recentTransactions;
            set => SetProperty(ref _recentTransactions, value);
        }

        public ObservableCollection<StockAlertData> StockAlerts
        {
            get => _stockAlerts;
            set => SetProperty(ref _stockAlerts, value);
        }

        public ObservableCollection<CustomerAcquisitionData> CustomerAcquisitionTrend
        {
            get => _customerAcquisitionTrend;
            set => SetProperty(ref _customerAcquisitionTrend, value);
        }

        public ObservableCollection<CategoryRevenueData> CustomerRatingDistribution
        {
            get => _customerRatingDistribution;
            set => SetProperty(ref _customerRatingDistribution, value);
        }

        public int ActiveCampaignsCount
        {
            get => _activeCampaignsCount;
            set => SetProperty(ref _activeCampaignsCount, value);
        }

        public decimal TotalMarketingBudget
        {
            get => _totalMarketingBudget;
            set => SetProperty(ref _totalMarketingBudget, value);
        }

        public decimal MarketingROI
        {
            get => _marketingROI;
            set => SetProperty(ref _marketingROI, value);
        }

        public int TotalInteractions
        {
            get => _totalInteractions;
            set => SetProperty(ref _totalInteractions, value);
        }

        public int OpenInteractions
        {
            get => _openInteractions;
            set => SetProperty(ref _openInteractions, value);
        }

        public ObservableCollection<CampaignPerformanceData> CampaignPerformance
        {
            get => _campaignPerformance;
            set => SetProperty(ref _campaignPerformance, value);
        }

        public ObservableCollection<InteractionTypeData> InteractionTypeDistribution
        {
            get => _interactionTypeDistribution;
            set => SetProperty(ref _interactionTypeDistribution, value);
        }

        public ObservableCollection<CampaignBudgetVsActualData> CampaignBudgetVsActual
        {
            get => _campaignBudgetVsActual;
            set => SetProperty(ref _campaignBudgetVsActual, value);
        }

        public PointCollection InteractionsTrendPoints
        {
            get => _interactionsTrendPoints;
            set => SetProperty(ref _interactionsTrendPoints, value);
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
                RecentTransactions.Add(new TransactionData 
                { 
                    Date = sale.Date,
                    Customer = new Customer { Name = sale.CustomerName },
                    TotalAmount = sale.Total
                });
            }

            // Load payments
            Payments.Clear();
            var payments = PaymentService.GetAllPayments();
            foreach (var payment in payments)
            {
                Payments.Add(payment);
            }

            LoadChartData();
        }

        private void LoadChartData()
        {
            // Initialize collections
            SalesTrendPoints = new PointCollection();
            RevenueVsExpensesData = new ObservableCollection<RevenueExpenseData>();
            ProfitMarginPoints = new PointCollection();
            RevenueByCategory = new ObservableCollection<CategoryRevenueData>();
            TopExpenses = new ObservableCollection<ExpenseData>();
            CashFlowForecast = new ObservableCollection<CashFlowData>();
            StockAlerts = new ObservableCollection<StockAlertData>();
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

        private int _totalProducts;
        private int _lowStockItems;
        private string _topSellingProducts = string.Empty;
        private decimal _averageProductValue;

        public int TotalProducts
        {
            get => _totalProducts;
            set => SetProperty(ref _totalProducts, value);
        }

        public int LowStockItems
        {
            get => _lowStockItems;
            set => SetProperty(ref _lowStockItems, value);
        }

        public string TopSellingProducts
        {
            get => _topSellingProducts;
            set => SetProperty(ref _topSellingProducts, value);
        }

        public decimal AverageProductValue
        {
            get => _averageProductValue;
            set => SetProperty(ref _averageProductValue, value);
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

            // Populate Top Expenses
            TopExpenses.Clear();
            var expensesByCategory = allExpenses
                .GroupBy(e => e.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(e => e.Amount) })
                .OrderByDescending(x => x.Total)
                .Take(5)
                .ToList();

            if (expensesByCategory.Any())
            {
                double maxExpense = (double)expensesByCategory.Max(x => x.Total);
                foreach (var item in expensesByCategory)
                {
                    TopExpenses.Add(new ExpenseData 
                    { 
                        Name = item.Category, 
                        Amount = item.Total, 
                        Percentage = maxExpense > 0 ? (double)item.Total / maxExpense : 0 
                    });
                }
            }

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
            TotalProducts = allProducts.Count;
            LowStockItems = allProducts.Count(p => p.StockQuantity <= p.MinimumStock);
            AverageProductValue = allProducts.Any() ? allProducts.Average(p => p.Price) : 0;

            var topProduct = allSales.SelectMany(s => s.Items)
                                     .GroupBy(i => i.ProductId)
                                     .Select(g => new { ProductId = g.Key, TotalQty = g.Sum(i => i.Quantity) })
                                     .OrderByDescending(x => x.TotalQty)
                                     .FirstOrDefault();
            
            if (topProduct != null)
            {
                var prod = allProducts.FirstOrDefault(p => p.ProductId == topProduct.ProductId);
                TopSellingProducts = prod?.Name ?? "N/A";
            }
            else
            {
                TopSellingProducts = "N/A";
            }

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

            // Populate Revenue vs Expenses (Last 6 months)
            RevenueVsExpensesData.Clear();
            var last6MonthsData = new List<RevenueExpenseData>();
            decimal maxRevExp = 1; // Avoid division by zero

            for (int i = 5; i >= 0; i--)
            {
                var date = DateTime.Now.AddMonths(-i);
                var monthSales = allSales
                    .Where(s => s.Date.Month == date.Month && s.Date.Year == date.Year)
                    .Sum(s => s.Total);
                var monthExpenses = allExpenses
                    .Where(e => e.Date.Month == date.Month && e.Date.Year == date.Year)
                    .Sum(e => e.Amount);
                
                if (monthSales > maxRevExp) maxRevExp = monthSales;
                if (monthExpenses > maxRevExp) maxRevExp = monthExpenses;

                last6MonthsData.Add(new RevenueExpenseData
                {
                    Month = date.ToString("MMM"),
                    Revenue = (double)monthSales,
                    Expense = (double)monthExpenses
                });
            }

            foreach (var item in last6MonthsData)
            {
                item.RevenueHeight = (item.Revenue / (double)maxRevExp) * 140;
                item.ExpenseHeight = (item.Expense / (double)maxRevExp) * 140;
                RevenueVsExpensesData.Add(item);
            }

            // Populate Revenue by Category
            RevenueByCategory.Clear();
            
            var categoryRevenue = allSales
                .SelectMany(s => s.Items)
                .Join(allProducts, 
                    item => item.ProductId, 
                    prod => prod.ProductId, 
                    (item, prod) => new { CategoryName = prod.Category?.Name ?? "Inconnu", Amount = item.Total })
                .GroupBy(x => x.CategoryName)
                .Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount) })
                .OrderByDescending(x => x.Total)
                .ToList();

            decimal totalRevCat = categoryRevenue.Sum(x => x.Total);
            string[] colors = { "#FF6B6B", "#4ECDC4", "#45B7B8", "#96CEB4", "#FFEEAD", "#D4A5A5" };
            int colorIndex = 0;

            foreach (var item in categoryRevenue)
            {
                RevenueByCategory.Add(new CategoryRevenueData
                {
                    Name = item.Category,
                    Value = totalRevCat > 0 ? (double)((item.Total / totalRevCat) * 100) : 0,
                    Color = colors[colorIndex % colors.Length]
                });
                colorIndex++;
            }

            // Sales Trend (Last 12 months)
            SalesTrendPoints.Clear();
            double maxSalesTrend = 1;
            var salesTrendData = new List<double>();
            
            for (int i = 11; i >= 0; i--)
            {
                var date = DateTime.Now.AddMonths(-i);
                var monthSales = allSales
                    .Where(s => s.Date.Month == date.Month && s.Date.Year == date.Year)
                    .Sum(s => s.Total);
                salesTrendData.Add((double)monthSales);
                if ((double)monthSales > maxSalesTrend) maxSalesTrend = (double)monthSales;
            }

            for (int i = 0; i < salesTrendData.Count; i++)
            {
                double x = i * (250.0 / 11.0);
                double y = 160 - ((salesTrendData[i] / maxSalesTrend) * 140);
                SalesTrendPoints.Add(new Point(x, y));
            }

            // Profit Margin Evolution
            ProfitMarginPoints.Clear();
            ProfitMarginPoints.Add(new Point(0, 180)); // Start point
            
            for (int i = 0; i < 12; i++)
            {
                var date = DateTime.Now.AddMonths(-(11-i));
                var monthSales = allSales
                    .Where(s => s.Date.Month == date.Month && s.Date.Year == date.Year)
                    .Sum(s => s.Total);
                var monthExpenses = allExpenses
                    .Where(e => e.Date.Month == date.Month && e.Date.Year == date.Year)
                    .Sum(e => e.Amount);
                
                double margin = 0;
                if (monthSales > 0)
                {
                    margin = (double)((monthSales - monthExpenses) / monthSales) * 100;
                }
                
                // Scale margin: 0% -> 180, 50% -> 80, 100% -> 0 (approx)
                double y = 180 - ((margin + 50) / 150 * 160);
                y = Math.Clamp(y, 20, 180);
                
                double x = i * (270.0 / 11.0);
                ProfitMarginPoints.Add(new Point(x, y));
            }
            ProfitMarginPoints.Add(new Point(270, 180)); // End point

            // Cash Flow Forecast (Projected based on avg profit)
            CashFlowForecast.Clear();
            
            // Calculate average monthly profit (last 3 months)
            decimal totalProfit3M = 0;
            for(int i=1; i<=3; i++)
            {
                var date = DateTime.Now.AddMonths(-i);
                var s = allSales.Where(x => x.Date.Month == date.Month && x.Date.Year == date.Year).Sum(x => x.Total);
                var e = allExpenses.Where(x => x.Date.Month == date.Month && x.Date.Year == date.Year).Sum(x => x.Amount);
                totalProfit3M += (s - e);
            }
            decimal avgMonthlyProfit = totalProfit3M / 3;
            if (avgMonthlyProfit == 0) avgMonthlyProfit = 1000; // Fallback if no data

            decimal currentBalance = 0;
            var entries = AccountingService.GetAllEntries();
            if (entries.Any())
            {
                currentBalance = entries.OrderByDescending(e => e.Date).First().Balance;
            }
            else
            {
                currentBalance = NetProfit; // Fallback
            }

            double maxBalance = (double)currentBalance + ((double)avgMonthlyProfit * 6);
            if (maxBalance < (double)currentBalance) maxBalance = (double)currentBalance; // In case of loss
            if (maxBalance <= 0) maxBalance = 10000;

            for (int i = 1; i <= 6; i++)
            {
                currentBalance += avgMonthlyProfit;
                CashFlowForecast.Add(new CashFlowData 
                { 
                    Month = DateTime.Now.AddMonths(i).ToString("MMM"), 
                    Balance = (double)currentBalance,
                    Height = maxBalance > 0 ? ((double)currentBalance / maxBalance) * 100 : 0
                });
            }

            // Stock Alerts
            StockAlerts.Clear();
            var lowStockProducts = allProducts.Where(p => p.StockQuantity <= p.MinimumStock).ToList();
            foreach(var p in lowStockProducts)
            {
                string status = p.StockQuantity == 0 ? "Critical" : "Low";
                StockAlerts.Add(new StockAlertData 
                { 
                    ProductName = p.Name, 
                    CurrentStock = p.StockQuantity, 
                    MinStock = p.MinimumStock, 
                    Status = status 
                });
            }

            // CRM Data
            // Customer Acquisition (Last 6 months)
            CustomerAcquisitionTrend.Clear();
            int maxNewCustomers = 1;
            for (int i = 5; i >= 0; i--)
            {
                var date = DateTime.Now.AddMonths(-i);
                var count = allCustomers.Count(c => c.CreatedDate.Month == date.Month && c.CreatedDate.Year == date.Year);
                if (count > maxNewCustomers) maxNewCustomers = count;
                
                CustomerAcquisitionTrend.Add(new CustomerAcquisitionData
                {
                    Month = date.ToString("MMM"),
                    NewCustomers = count,
                    Height = 0 // Will calculate after
                });
            }
            
            foreach(var item in CustomerAcquisitionTrend)
            {
                item.Height = ((double)item.NewCustomers / maxNewCustomers) * 100;
            }

            // Customer Ratings
            CustomerRatingDistribution.Clear();
            var ratings = allCustomers.GroupBy(c => c.Rating)
                                      .Select(g => new { Rating = g.Key, Count = g.Count() })
                                      .OrderBy(x => x.Rating);
            
            string[] ratingColors = { "#FF6B6B", "#FF8E72", "#FFB07C", "#FFD289", "#4ECDC4" }; // Red to Greenish
            
            foreach(var r in ratings)
            {
                 int colorIdx = Math.Clamp(r.Rating - 1, 0, 4);
                 CustomerRatingDistribution.Add(new CategoryRevenueData 
                 { 
                     Name = $"{r.Rating} ★", 
                     Value = r.Count,
                     Color = ratingColors[colorIdx]
                 });
            }

            // Marketing & Interactions Data
            var allCampaigns = MarketingCampaignService.GetAllCampaigns();
            var allInteractions = CustomerInteractionService.GetAllInteractions();

            // KPIs
            ActiveCampaignsCount = allCampaigns.Count(c => c.IsActive);
            TotalMarketingBudget = allCampaigns.Sum(c => c.Budget);
            MarketingROI = allCampaigns.Any() ? allCampaigns.Average(c => c.ROI) : 0;
            
            TotalInteractions = allInteractions.Count;
            OpenInteractions = allInteractions.Count(i => i.Status != "Complété");

            // Campaign Performance (Top 5 by ROI)
            CampaignPerformance.Clear();
            var topCampaigns = allCampaigns.OrderByDescending(c => c.ROI).Take(5).ToList();
            double maxROI = topCampaigns.Any() ? (double)topCampaigns.Max(c => c.ROI) : 1;

            foreach (var c in topCampaigns)
            {
                CampaignPerformance.Add(new CampaignPerformanceData
                {
                    Name = c.Name,
                    ROI = c.ROI,
                    Height = maxROI > 0 ? ((double)c.ROI / maxROI) * 100 : 0
                });
            }

            // Interaction Types
            InteractionTypeDistribution.Clear();
            var interactionTypes = allInteractions
                .GroupBy(i => i.Type)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count);
            
            int totalInts = interactionTypes.Sum(x => x.Count);
            
            foreach(var it in interactionTypes)
            {
                InteractionTypeDistribution.Add(new InteractionTypeData 
                { 
                    Type = it.Type, 
                    Count = it.Count, 
                    Percentage = totalInts > 0 ? (double)it.Count / totalInts * 100 : 0,
                    Color = colors[colorIndex % colors.Length]
                });
                colorIndex++;
            }

            // Interactions Trend (Last 12 months)
            InteractionsTrendPoints.Clear();
            double maxInteractionTrend = 1;
            var interactionsTrendData = new List<double>();
            
            for (int i = 11; i >= 0; i--)
            {
                var date = DateTime.Now.AddMonths(-i);
                var monthInteractions = allInteractions
                    .Count(i => i.Date.Month == date.Month && i.Date.Year == date.Year);
                interactionsTrendData.Add((double)monthInteractions);
                if ((double)monthInteractions > maxInteractionTrend) maxInteractionTrend = (double)monthInteractions;
            }

            for (int i = 0; i < interactionsTrendData.Count; i++)
            {
                double x = i * (250.0 / 11.0);
                double y = 160 - ((interactionsTrendData[i] / maxInteractionTrend) * 140);
                InteractionsTrendPoints.Add(new Point(x, y));
            }

            // Campaigns Budget vs Actual (Active Campaigns)
            CampaignBudgetVsActual.Clear();
            var activeCampaigns = allCampaigns.Where(c => c.IsActive).Take(5).ToList();
            decimal maxBudgetActual = 1;
            
            foreach(var c in activeCampaigns)
            {
                if (c.Budget > maxBudgetActual) maxBudgetActual = c.Budget;
                if (c.ActualCost > maxBudgetActual) maxBudgetActual = c.ActualCost;
                
                CampaignBudgetVsActual.Add(new CampaignBudgetVsActualData
                {
                    Name = c.Name,
                    Budget = c.Budget,
                    Actual = c.ActualCost,
                    BudgetHeight = 0, // Calc later
                    ActualHeight = 0
                });
            }
            
            foreach(var item in CampaignBudgetVsActual)
            {
                item.BudgetHeight = (double)(item.Budget / maxBudgetActual) * 100;
                item.ActualHeight = (double)(item.Actual / maxBudgetActual) * 100;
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

        private PointCollection _salesTrendPoints;
        private ObservableCollection<RevenueExpenseData> _revenueVsExpensesData;
        private PointCollection _profitMarginPoints;
        private ObservableCollection<CategoryRevenueData> _revenueByCategory;
        private ObservableCollection<ExpenseData> _topExpenses;
        private ObservableCollection<CashFlowData> _cashFlowForecast;

        public PointCollection SalesTrendPoints
        {
            get => _salesTrendPoints;
            set => SetProperty(ref _salesTrendPoints, value);
        }

        public ObservableCollection<RevenueExpenseData> RevenueVsExpensesData
        {
            get => _revenueVsExpensesData;
            set => SetProperty(ref _revenueVsExpensesData, value);
        }

        public PointCollection ProfitMarginPoints
        {
            get => _profitMarginPoints;
            set => SetProperty(ref _profitMarginPoints, value);
        }

        public ObservableCollection<CategoryRevenueData> RevenueByCategory
        {
            get => _revenueByCategory;
            set => SetProperty(ref _revenueByCategory, value);
        }

        public ObservableCollection<ExpenseData> TopExpenses
        {
            get => _topExpenses;
            set => SetProperty(ref _topExpenses, value);
        }

        public ObservableCollection<CashFlowData> CashFlowForecast
        {
            get => _cashFlowForecast;
            set => SetProperty(ref _cashFlowForecast, value);
        }
    }

    public class RevenueExpenseData
    {
        public string Month { get; set; } = string.Empty;
        public double Revenue { get; set; }
        public double Expense { get; set; }
        public double RevenueHeight { get; set; }
        public double ExpenseHeight { get; set; }
    }

    public class CategoryRevenueData
    {
        public string Name { get; set; } = string.Empty;
        public double Value { get; set; }
        public string Color { get; set; } = "#000000";
    }

    public class ExpenseData
    {
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public double Percentage { get; set; } // 0 to 1 for bar width
    }

    public class CashFlowData
    {
        public string Month { get; set; } = string.Empty;
        public double Balance { get; set; }
        public double Height { get; set; }
    }

    public class TransactionData
    {
        public DateTime Date { get; set; }
        public Customer Customer { get; set; } = new Customer();
        public decimal TotalAmount { get; set; }
    }

    public class StockAlertData
    {
        public string ProductName { get; set; } = "";
        public int CurrentStock { get; set; }
        public int MinStock { get; set; }
        public string Status { get; set; } = "Low"; // Low, Critical, Overstock
    }

    public class CustomerAcquisitionData
    {
        public string Month { get; set; } = string.Empty;
        public int NewCustomers { get; set; }
        public double Height { get; set; }
    }

    public class CampaignPerformanceData
    {
        public string Name { get; set; } = string.Empty;
        public decimal ROI { get; set; }
        public double Height { get; set; }
    }

    public class InteractionTypeData
    {
        public string Type { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
        public string Color { get; set; } = "#000000";
    }

    public class CampaignBudgetVsActualData
    {
        public string Name { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public decimal Actual { get; set; }
        public double BudgetHeight { get; set; }
        public double ActualHeight { get; set; }
    }
}
