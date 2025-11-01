using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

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
        LoadSampleData();
    }

    #endregion

    #region Méthodes publiques

    /// <summary>
    /// Actualise toutes les données du dashboard
    /// </summary>
    public void RefreshAllData()
    {
        LoadFinancialData();
        LoadStockData();
        LoadCrmData();
        LoadTopCustomers();
        LoadAlerts();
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
    /// Charge des données d'exemple pour la démonstration
    /// </summary>
    private void LoadSampleData()
    {
        // Données financières d'exemple
        TotalRevenue = 125000m;
        NetProfit = 32000m;
        CurrentMonthRevenue = 15000m;
        MonthlyExpenses = 8500m;
        GrossMargin = 0.35m;
        GrowthRate = 12.5;
        RevenueChange = 8.3;

        // Données de stock d'exemple
        StockValue = 45000m;
        TotalProducts = 156;
        LowStockItems = 12;
        StockTurnover = 4.2;
        TopSellingProducts = 25;
        AverageProductValue = 288.46m;
        StockChange = -2.1;

        // Données CRM d'exemple
        ActiveCustomers = 89;
        NewCustomersThisMonth = 7;
        ReturningCustomers = 34;
        VipCustomers = 15;
        AverageOrderValue = 425.50m;
        MonthlyInteractions = 142;
        CustomersChange = 3;
        MonthlyOrders = 67;
        OrdersChange = 12;

        // Données pour les pages financières
        PendingOrdersCount = 8;
        ConfirmedOrdersCount = 23;
        TotalOrdersAmount = 45600m;
        PaidInvoicesCount = 34;
        UnpaidInvoicesCount = 7;
        TotalInvoicesAmount = 67800m;
        ReceivedPaymentsCount = 28;
        PendingPaymentsCount = 5;
        TotalPaymentsAmount = 52300m;

        LoadSampleTopCustomers();
        LoadSampleAlerts();
    }

    /// <summary>
    /// Charge les données financières depuis la base de données
    /// </summary>
    private void LoadFinancialData()
    {
        // Ici on implémenterait la logique pour charger les vraies données
        // depuis la base de données ou les services
    }

    /// <summary>
    /// Charge les données de stock depuis la base de données
    /// </summary>
    private void LoadStockData()
    {
        // Ici on implémenterait la logique pour charger les données de stock
    }

    /// <summary>
    /// Charge les données CRM depuis la base de données
    /// </summary>
    private void LoadCrmData()
    {
        // Ici on implémenterait la logique pour charger les données CRM
    }

    /// <summary>
    /// Charge la liste des top clients
    /// </summary>
    private void LoadTopCustomers()
    {
        // Ici on implémenterait la logique pour charger les vrais top clients
    }

    /// <summary>
    /// Charge les alertes et notifications
    /// </summary>
    private void LoadAlerts()
    {
        // Ici on implémenterait la logique pour charger les vraies alertes
    }

    /// <summary>
    /// Charge des exemples de top clients
    /// </summary>
    private void LoadSampleTopCustomers()
    {
        TopCustomers.Clear();
        TopCustomers.Add(new TopCustomerModel 
        { 
            Rank = "1", 
            Name = "Jean Tremblay", 
            Company = "Aventures Boréales Inc.", 
            TotalPurchases = 15420m 
        });
        TopCustomers.Add(new TopCustomerModel 
        { 
            Rank = "2", 
            Name = "Marie Dubois", 
            Company = "Expéditions Nordiques", 
            TotalPurchases = 12850m 
        });
        TopCustomers.Add(new TopCustomerModel 
        { 
            Rank = "3", 
            Name = "Pierre Lavoie", 
            Company = "Équipements Plein Air", 
            TotalPurchases = 9750m 
        });
        TopCustomers.Add(new TopCustomerModel 
        { 
            Rank = "4", 
            Name = "Sophie Martin", 
            Company = "Randonnée Québec", 
            TotalPurchases = 8200m 
        });
        TopCustomers.Add(new TopCustomerModel 
        { 
            Rank = "5", 
            Name = "Luc Bergeron", 
            Company = "Sports d'Hiver", 
            TotalPurchases = 7650m 
        });
    }

    /// <summary>
    /// Charge des exemples d'alertes
    /// </summary>
    private void LoadSampleAlerts()
    {
        Alerts.Clear();
        Alerts.Add(new AlertModel
        {
            Icon = "⚠️",
            Priority = "HAUTE",
            Title = "Stock faible",
            Description = "12 produits ont un stock inférieur au seuil minimum",
            AlertColor = "#FFF3CD" // Jaune clair
        });
        Alerts.Add(new AlertModel
        {
            Icon = "📈",
            Priority = "INFO",
            Title = "Croissance positive",
            Description = "Revenus en hausse de 8.3% ce mois",
            AlertColor = "#D1ECF1" // Bleu clair
        });
        Alerts.Add(new AlertModel
        {
            Icon = "💰",
            Priority = "MOYENNE",
            Title = "Factures en attente",
            Description = "3 factures clients en retard de paiement",
            AlertColor = "#F8D7DA" // Rouge clair
        });
        Alerts.Add(new AlertModel
        {
            Icon = "👥",
            Title = "Nouveaux clients",
            Description = "7 nouveaux clients ce mois",
            AlertColor = "#D4EDDA" // Vert clair
        });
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