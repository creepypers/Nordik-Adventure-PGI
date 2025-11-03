using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;
using System;
using System.Linq;
using System.Collections.Generic;

namespace Nordik_Adventure_PGI.ViewModels;

/// <summary>
/// ViewModel pour le dashboard financier global
/// Centralise toutes les données de stocks, finances et CRM
/// </summary>
public class FinancialDashboardViewModel : INotifyPropertyChanged
{
    #region Propriétés principales

    private decimal _totalRevenue;
    public decimal TotalRevenue
    {
        get => _totalRevenue;
        set => SetProperty(ref _totalRevenue, value);
    }

    private decimal _netProfit;
    public decimal NetProfit
    {
        get => _netProfit;
        set => SetProperty(ref _netProfit, value);
    }

    private decimal _stockValue;
    public decimal StockValue
    {
        get => _stockValue;
        set => SetProperty(ref _stockValue, value);
    }

    private int _activeCustomers;
    public int ActiveCustomers
    {
        get => _activeCustomers;
        set => SetProperty(ref _activeCustomers, value);
    }

    #endregion

    #region Métriques financières

    private decimal _grossMargin;
    public decimal GrossMargin
    {
        get => _grossMargin;
        set => SetProperty(ref _grossMargin, value);
    }

    private decimal _monthlyExpenses;
    public decimal MonthlyExpenses
    {
        get => _monthlyExpenses;
        set => SetProperty(ref _monthlyExpenses, value);
    }

    private double _growthRate;
    public double GrowthRate
    {
        get => _growthRate;
        set => SetProperty(ref _growthRate, value);
    }

    private decimal _currentMonthRevenue;
    public decimal CurrentMonthRevenue
    {
        get => _currentMonthRevenue;
        set => SetProperty(ref _currentMonthRevenue, value);
    }

    private double _revenueChange;
    public double RevenueChange
    {
        get => _revenueChange;
        set => SetProperty(ref _revenueChange, value);
    }

    #endregion

    #region Métriques de stock

    private int _totalProducts;
    public int TotalProducts
    {
        get => _totalProducts;
        set => SetProperty(ref _totalProducts, value);
    }

    private int _lowStockItems;
    public int LowStockItems
    {
        get => _lowStockItems;
        set => SetProperty(ref _lowStockItems, value);
    }

    private double _stockTurnover;
    public double StockTurnover
    {
        get => _stockTurnover;
        set => SetProperty(ref _stockTurnover, value);
    }

    private int _topSellingProducts;
    public int TopSellingProducts
    {
        get => _topSellingProducts;
        set => SetProperty(ref _topSellingProducts, value);
    }

    private decimal _averageProductValue;
    public decimal AverageProductValue
    {
        get => _averageProductValue;
        set => SetProperty(ref _averageProductValue, value);
    }

    private double _stockChange;
    public double StockChange
    {
        get => _stockChange;
        set => SetProperty(ref _stockChange, value);
    }

    #endregion

    #region Métriques CRM

    private int _newCustomersThisMonth;
    public int NewCustomersThisMonth
    {
        get => _newCustomersThisMonth;
        set => SetProperty(ref _newCustomersThisMonth, value);
    }

    private int _returningCustomers;
    public int ReturningCustomers
    {
        get => _returningCustomers;
        set => SetProperty(ref _returningCustomers, value);
    }

    private int _vipCustomers;
    public int VipCustomers
    {
        get => _vipCustomers;
        set => SetProperty(ref _vipCustomers, value);
    }

    private decimal _averageOrderValue;
    public decimal AverageOrderValue
    {
        get => _averageOrderValue;
        set => SetProperty(ref _averageOrderValue, value);
    }

    private int _monthlyInteractions;
    public int MonthlyInteractions
    {
        get => _monthlyInteractions;
        set => SetProperty(ref _monthlyInteractions, value);
    }

    private int _customersChange;
    public int CustomersChange
    {
        get => _customersChange;
        set => SetProperty(ref _customersChange, value);
    }

    private int _monthlyOrders;
    public int MonthlyOrders
    {
        get => _monthlyOrders;
        set => SetProperty(ref _monthlyOrders, value);
    }

    private int _ordersChange;
    public int OrdersChange
    {
        get => _ordersChange;
        set => SetProperty(ref _ordersChange, value);
    }

    #endregion

    #region Collections

    public ObservableCollection<TopCustomerModel> TopCustomers { get; set; }
    public ObservableCollection<AlertModel> Alerts { get; set; }
    
    // Collections pour les autres pages financières
    public ObservableCollection<Nordik_Adventure_PGI.Models.PurchaseOrder> PurchaseOrders { get; set; }
    public ObservableCollection<Nordik_Adventure_PGI.Models.Payment> Payments { get; set; }
    public ObservableCollection<Nordik_Adventure_PGI.Models.Invoice> Invoices { get; set; }

    #region Propriétés pour les pages financières

    // Propriétés pour PurchasesPage
    private int _pendingOrdersCount;
    public int PendingOrdersCount
    {
        get => _pendingOrdersCount;
        set => SetProperty(ref _pendingOrdersCount, value);
    }

    private int _confirmedOrdersCount;
    public int ConfirmedOrdersCount
    {
        get => _confirmedOrdersCount;
        set => SetProperty(ref _confirmedOrdersCount, value);
    }

    private decimal _totalOrdersAmount;
    public decimal TotalOrdersAmount
    {
        get => _totalOrdersAmount;
        set => SetProperty(ref _totalOrdersAmount, value);
    }

    // Propriétés pour InvoicesPage
    private int _paidInvoicesCount;
    public int PaidInvoicesCount
    {
        get => _paidInvoicesCount;
        set => SetProperty(ref _paidInvoicesCount, value);
    }

    private int _unpaidInvoicesCount;
    public int UnpaidInvoicesCount
    {
        get => _unpaidInvoicesCount;
        set => SetProperty(ref _unpaidInvoicesCount, value);
    }

    private decimal _totalInvoicesAmount;
    public decimal TotalInvoicesAmount
    {
        get => _totalInvoicesAmount;
        set => SetProperty(ref _totalInvoicesAmount, value);
    }

    // Propriétés pour PaymentsPage
    private int _receivedPaymentsCount;
    public int ReceivedPaymentsCount
    {
        get => _receivedPaymentsCount;
        set => SetProperty(ref _receivedPaymentsCount, value);
    }

    private int _pendingPaymentsCount;
    public int PendingPaymentsCount
    {
        get => _pendingPaymentsCount;
        set => SetProperty(ref _pendingPaymentsCount, value);
    }

    private decimal _totalPaymentsAmount;
    public decimal TotalPaymentsAmount
    {
        get => _totalPaymentsAmount;
        set => SetProperty(ref _totalPaymentsAmount, value);
    }

    #endregion

    #endregion

    #region Constructeur

    public FinancialDashboardViewModel()
    {
        TopCustomers = new ObservableCollection<TopCustomerModel>();
        Alerts = new ObservableCollection<AlertModel>();
        PurchaseOrders = new ObservableCollection<Nordik_Adventure_PGI.Models.PurchaseOrder>();
        Payments = new ObservableCollection<Nordik_Adventure_PGI.Models.Payment>();
        Invoices = new ObservableCollection<Nordik_Adventure_PGI.Models.Invoice>();
        
        InitializeData();
        LoadRealTimeData();
    }

    #endregion

    #region Méthodes publiques

    /// <summary>
    /// Actualise toutes les données du dashboard
    /// </summary>
    public void RefreshAllData()
    {
        LoadRealTimeData();
    }

    #endregion

    #region Méthodes privées

    /// <summary>
    /// Initialise les données par défaut
    /// </summary>
    private void InitializeData()
    {
        // Initialiser avec des valeurs par défaut
        TotalRevenue = 0;
        NetProfit = 0;
        StockValue = 0;
        ActiveCustomers = 0;
        GrossMargin = 0;
        MonthlyExpenses = 0;
        GrowthRate = 0;
    }

    /// <summary>
    /// Charge les données en temps réel depuis les services
    /// </summary>
    private void LoadRealTimeData()
    {
        try
        {
            // Obtenir le résumé du tableau de bord depuis FinancialReportService
            var dashboardSummary = FinancialReportService.GetDashboardSummary();
            
            // Mettre à jour les métriques principales
            TotalRevenue = dashboardSummary.TotalSales;
            StockValue = CalculateStockValue();
            ActiveCustomers = dashboardSummary.TotalCustomers;
            
            // Calculer le profit net (revenus - coût des marchandises vendues)
            var profitLossReport = FinancialReportService.GetProfitLossReport(DateTime.Now.AddMonths(-1), DateTime.Now);
            NetProfit = profitLossReport.ContainsKey("Profit net") ? profitLossReport["Profit net"] : 0;
            
            // Obtenir les analyses client
            var customerAnalytics = FinancialReportService.GetCustomerAnalytics();
            AverageOrderValue = customerAnalytics.AverageOrderValue;
            
            // Obtenir les performances produit
            var productPerformance = FinancialReportService.GetProductPerformance();
            
            // Calculer les métriques de stock
            var allProducts = ProductService.GetAllProducts();
            TotalProducts = allProducts.Count;
            LowStockItems = dashboardSummary.LowStockProducts;
            
            // Calculer les métriques financières
            var currentMonth = DateTime.Now.AddDays(-30);
            var salesReport = FinancialReportService.GetSalesReport(currentMonth, DateTime.Now);
            CurrentMonthRevenue = salesReport.TotalSales;
            
            // Calculer les métriques CRM
            NewCustomersThisMonth = customerAnalytics.NewCustomers.Count;
            ReturningCustomers = customerAnalytics.TotalActiveCustomers - customerAnalytics.NewCustomers.Count;
            VipCustomers = customerAnalytics.TopCustomers.Count;
            MonthlyOrders = salesReport.TotalTransactions;
            
            // Calculer les métriques de croissance
            var previousMonth = DateTime.Now.AddDays(-60);
            var previousSalesReport = FinancialReportService.GetSalesReport(previousMonth, currentMonth);
            if (previousSalesReport.TotalSales > 0)
            {
                RevenueChange = (double)((salesReport.TotalSales - previousSalesReport.TotalSales) / previousSalesReport.TotalSales * 100);
                GrowthRate = RevenueChange;
            }
            
            // Calculer les autres métriques
            var allPayments = PaymentService.GetAllPayments();
            var allInvoices = InvoiceService.GetAllInvoices();
            
            PaidInvoicesCount = allInvoices.Count(i => i.Status.Equals("Payée", StringComparison.OrdinalIgnoreCase));
            UnpaidInvoicesCount = allInvoices.Count(i => !i.Status.Equals("Payée", StringComparison.OrdinalIgnoreCase));
            TotalInvoicesAmount = allInvoices.Sum(i => i.Sale?.Total ?? 0);
            
            ReceivedPaymentsCount = allPayments.Count(p => p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase));
            PendingPaymentsCount = allPayments.Count(p => !p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase));
            TotalPaymentsAmount = allPayments.Where(p => p.Status.Equals("Reçu", StringComparison.OrdinalIgnoreCase)).Sum(p => p.Amount);
            
            // Charger les top clients et alertes
            LoadRealTimeTopCustomers(customerAnalytics);
            LoadRealTimeAlerts(dashboardSummary);
            
            // Calculer les métriques dérivées
            CalculateDerivedMetrics();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erreur lors du chargement des données en temps réel: {ex.Message}");
            // En cas d'erreur, charger des données par défaut
            LoadFallbackData();
        }
    }

    /// <summary>
    /// Calcule la valeur totale du stock
    /// </summary>
    private decimal CalculateStockValue()
    {
        var allProducts = ProductService.GetAllProducts();
        return allProducts.Sum(p => p.Quantity * p.SalePrice);
    }

    /// <summary>
    /// Charge les top clients en temps réel
    /// </summary>
    private void LoadRealTimeTopCustomers(CustomerAnalytics analytics)
    {
        TopCustomers.Clear();
        
        for (int i = 0; i < Math.Min(5, analytics.TopCustomers.Count); i++)
        {
            var customer = analytics.TopCustomers[i];
            var customerDetails = CustomerService.GetAllCustomers()
                .FirstOrDefault(c => c.Name.Equals(customer.CustomerName, StringComparison.OrdinalIgnoreCase));
            
            TopCustomers.Add(new TopCustomerModel
            {
                Rank = (i + 1).ToString(),
                Name = customer.CustomerName,
                Company = customerDetails?.Company ?? "N/A",
                TotalPurchases = customer.TotalPurchases
            });
        }
    }

    /// <summary>
    /// Charge les alertes en temps réel
    /// </summary>
    private void LoadRealTimeAlerts(FinancialDashboardSummary summary)
    {
        Alerts.Clear();
        
        // Alerte pour stock faible
        // Charger les alertes réelles depuis les services
        LoadRealAlertsFromSummary(summary);
    }

    /// <summary>
    /// Calcule les métriques dérivées
    /// </summary>
    private void CalculateDerivedMetrics()
    {
        // Calculer la marge brute
        if (TotalRevenue > 0)
        {
            GrossMargin = NetProfit / TotalRevenue;
        }
        
        // Calculer la rotation du stock
        if (StockValue > 0)
        {
            var costOfGoodsSold = TotalRevenue * 0.65m; // Estimation basée sur une marge de 35%
            StockTurnover = (double)(costOfGoodsSold / StockValue);
        }
        
        // Calculer la valeur moyenne des produits
        if (TotalProducts > 0)
        {
            AverageProductValue = StockValue / TotalProducts;
        }
        
        // Calculer les changements
        StockChange = LowStockItems > 0 ? -2.1 : 1.5; // Simulation basée sur les alertes
        CustomersChange = NewCustomersThisMonth;
        OrdersChange = MonthlyOrders > 50 ? 12 : -5; // Simulation
    }

    /// <summary>
    /// Charge les alertes réelles depuis les services
    /// </summary>
    private void LoadRealAlertsFromSummary(FinancialDashboardSummary summary)
    {
        try
        {
            // Alertes de stock depuis StockMovementService
            var stockAlerts = StockMovementService.GetActiveStockAlerts();
            foreach (var stockAlert in stockAlerts.Take(5)) // Limiter à 5 alertes
            {
                var priority = stockAlert.Severity switch
                {
                    StockAlertSeverity.Critical => "CRITIQUE",
                    StockAlertSeverity.Warning => "HAUTE",
                    StockAlertSeverity.Info => "INFO",
                    _ => "MOYENNE"
                };

                var color = stockAlert.Severity switch
                {
                    StockAlertSeverity.Critical => "#F8D7DA",
                    StockAlertSeverity.Warning => "#FFF3CD",
                    StockAlertSeverity.Info => "#D1ECF1",
                    _ => "#F8F9FA"
                };

                var icon = stockAlert.AlertType switch
                {
                    StockAlertType.OutOfStock => "🚫",
                    StockAlertType.ReorderRequired => "⚠️",
                    StockAlertType.LowStock => "📦",
                    _ => "ℹ️"
                };

                Alerts.Add(new AlertModel
                {
                    Icon = icon,
                    Priority = priority,
                    Title = GetStockAlertTitle(stockAlert.AlertType),
                    Description = stockAlert.Message,
                    AlertColor = color
                });
            }

            // Alertes financières basées sur les données réelles
            if (RevenueChange > 0)
            {
                Alerts.Add(new AlertModel
                {
                    Icon = "📈",
                    Priority = "INFO",
                    Title = "Croissance positive",
                    Description = $"Revenus en hausse de {RevenueChange:F1}% ce mois",
                    AlertColor = "#D4EDDA"
                });
            }
            else if (RevenueChange < -10)
            {
                Alerts.Add(new AlertModel
                {
                    Icon = "📉",
                    Priority = "HAUTE",
                    Title = "Baisse de revenus",
                    Description = $"Revenus en baisse de {Math.Abs(RevenueChange):F1}% ce mois",
                    AlertColor = "#F8D7DA"
                });
            }

            // Alertes pour factures impayées (données réelles)
            if (summary.OutstandingInvoices > 0)
            {
                Alerts.Add(new AlertModel
                {
                    Icon = "💰",
                    Priority = "MOYENNE",
                    Title = "Factures impayées",
                    Description = $"{summary.OutstandingInvoices:C} en factures impayées",
                    AlertColor = "#F8D7DA"
                });
            }

            // Alertes pour nouveaux clients
            if (NewCustomersThisMonth > 0)
            {
                Alerts.Add(new AlertModel
                {
                    Icon = "👥",
                    Priority = "INFO",
                    Title = "Nouveaux clients",
                    Description = $"{NewCustomersThisMonth} nouveaux clients ce mois",
                    AlertColor = "#D4EDDA"
                });
            }

            // Si aucune alerte, ajouter un message positif
            if (!Alerts.Any())
            {
                Alerts.Add(new AlertModel
                {
                    Icon = "✅",
                    Priority = "INFO",
                    Title = "Tout va bien",
                    Description = "Aucune alerte active - Système opérationnel",
                    AlertColor = "#D4EDDA"
                });
            }
        }
        catch (Exception ex)
        {
            ServiceLogger.LogError("FinancialDashboardViewModel", "LoadRealAlerts", 
                "Erreur lors du chargement des alertes", ex);
            LoadFallbackAlerts();
        }
    }

    /// <summary>
    /// Obtient le titre d'une alerte de stock selon son type
    /// </summary>
    private string GetStockAlertTitle(StockAlertType alertType)
    {
        return alertType switch
        {
            StockAlertType.OutOfStock => "Stock épuisé",
            StockAlertType.ReorderRequired => "Réapprovisionnement requis",
            StockAlertType.LowStock => "Stock faible",
            _ => "Alerte de stock"
        };
    }

    /// <summary>
    /// Charge des alertes de secours en cas d'erreur
    /// </summary>
    private void LoadFallbackAlerts()
    {
        Alerts.Add(new AlertModel
        {
            Icon = "⚠️",
            Priority = "ERREUR",
            Title = "Erreur de chargement",
            Description = "Impossible de charger les alertes en temps réel",
            AlertColor = "#F8D7DA"
        });
    }

    /// <summary>
    /// Charge des données de secours en cas d'erreur
    /// </summary>
    private void LoadFallbackData()
    {
        // Données minimales en cas d'erreur
        TotalRevenue = 0;
        NetProfit = 0;
        StockValue = 0;
        ActiveCustomers = 0;
        
        LoadFallbackAlerts();
    }



    #endregion

    #region INotifyPropertyChanged

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    #endregion
}

#region Modèles de données

/// <summary>
/// Modèle pour les top clients
/// </summary>
public class TopCustomerModel
{
    public string Rank { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public decimal TotalPurchases { get; set; }
}

/// <summary>
/// Modèle pour les alertes
/// </summary>
public class AlertModel
{
    public string Icon { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AlertColor { get; set; } = "#F8F9FA";
}

#endregion