# Document de Conception - Système de Gestion Intégré

## Vue d'ensemble

Le système de gestion intégré est une application WPF .NET 9 qui implémente trois modules principaux interconnectés : gestion des produits et stocks, finances et facturation, et gestion de la relation client (CRM). L'architecture suit le pattern MVVM avec une couche de services pour la logique métier et une couche de modèles pour les données.

## Architecture

### Architecture Générale

```mermaid
graph TB
    UI[Interface Utilisateur WPF]
    VM[ViewModels]
    S[Services Layer]
    M[Models Layer]
    V[Validation Layer]
    
    UI --> VM
    VM --> S
    S --> M
    S --> V
    
    subgraph "Modules"
        INV[Module Inventaire]
        FIN[Module Finance]
        CRM[Module CRM]
    end
    
    S --> INV
    S --> FIN
    S --> CRM
```

### Pattern MVVM

L'application utilise le pattern Model-View-ViewModel (MVVM) pour séparer la logique de présentation de la logique métier :

- **Models** : Entités de données avec INotifyPropertyChanged
- **Views** : Interfaces utilisateur XAML
- **ViewModels** : Logique de présentation et binding
- **Services** : Logique métier et règles de validation

## Composants et Interfaces

### Module Gestion des Produits et Stocks

#### Modèles de Données

**Product (existant - à étendre)**
```csharp
public class Product : INotifyPropertyChanged
{
    // Propriétés existantes
    public string SKU { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public int Quantity { get; set; }
    public int Threshold { get; set; }
    public decimal SalePrice { get; set; }
    public decimal CostPrice { get; set; }
    public ProductStatus Status { get; set; }
    
    // Nouvelles propriétés requises
    public int ReservedQuantity { get; set; }
    public int MinimumStock { get; set; }
    public string SupplierId { get; set; }
    public DateTime LastUpdated { get; set; }
    
    // Propriétés calculées
    public decimal GrossMarginPercent { get; }
    public int AvailableStock { get; }
    public bool NeedsReorder { get; }
}
```

**StockMovement (existant - à valider)**
```csharp
public class StockMovement
{
    public string MovementId { get; set; }
    public string ProductSKU { get; set; }
    public MovementType Type { get; set; } // IN/OUT
    public int Quantity { get; set; }
    public DateTime Date { get; set; }
    public string Reason { get; set; }
    public string EmployeeId { get; set; }
    public string ReferenceDocument { get; set; }
}
```

**Category (nouveau)**
```csharp
public class Category
{
    public string CategoryId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
}
```

**Supplier (nouveau)**
```csharp
public class Supplier
{
    public string SupplierId { get; set; }
    public string Name { get; set; }
    public string ContactEmail { get; set; }
    public string ContactPhone { get; set; }
    public string Address { get; set; }
    public bool IsActive { get; set; }
}
```

#### Services

**IProductService (à étendre)**
```csharp
public interface IProductService
{
    Task<bool> ValidateUniqueSkuAsync(string sku, string? excludeProductId = null);
    Task<bool> ValidatePricingRulesAsync(decimal salePrice, decimal costPrice);
    Task<Product> CreateProductAsync(Product product);
    Task<Product> UpdateProductAsync(Product product);
    Task<bool> CanDeleteProductAsync(string sku);
    Task<decimal> CalculateGrossMarginAsync(decimal salePrice, decimal costPrice);
    Task<decimal> CalculateTotalStockValueAsync();
    Task<List<Product>> GetLowStockProductsAsync();
    Task ProcessStockMovementAsync(StockMovement movement);
}
```

**IStockAlertService (nouveau)**
```csharp
public interface IStockAlertService
{
    Task<List<StockAlert>> GetActiveAlertsAsync();
    Task CreateReorderAlertAsync(string productSku);
    Task ResolveAlertAsync(string alertId);
}
```

### Module Finances et Facturation

#### Modèles de Données

**Invoice (existant - à étendre)**
```csharp
public class Invoice : INotifyPropertyChanged
{
    // Propriétés existantes
    public string InvoiceNumber { get; set; }
    public DateTime InvoiceDate { get; set; }
    public string CustomerName { get; set; }
    public Sale? Sale { get; set; }
    public string Status { get; set; }
    
    // Nouvelles propriétés requises
    public decimal Subtotal { get; set; }
    public decimal TPS { get; set; }
    public decimal TVQ { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal AmountDue { get; }
    public bool IsFullyPaid { get; }
    public List<InvoiceLineItem> LineItems { get; set; }
}
```

**InvoiceLineItem (nouveau)**
```csharp
public class InvoiceLineItem
{
    public string ProductSKU { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; }
}
```

**TaxConfiguration (nouveau)**
```csharp
public class TaxConfiguration
{
    public string TaxId { get; set; }
    public string Name { get; set; }
    public decimal Rate { get; set; }
    public bool IsActive { get; set; }
    public DateTime EffectiveDate { get; set; }
}
```

**Payment (existant - à valider)**
```csharp
public class Payment
{
    public string PaymentId { get; set; }
    public string InvoiceNumber { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentMethod { get; set; }
    public string Reference { get; set; }
}
```

#### Services

**IInvoiceService (à étendre)**
```csharp
public interface IInvoiceService
{
    Task<string> GenerateInvoiceNumberAsync();
    Task<Invoice> CreateInvoiceFromSaleAsync(Sale sale);
    Task<bool> ValidateStockAvailabilityAsync(Sale sale);
    Task<decimal> CalculateTaxesAsync(decimal subtotal);
    Task<Invoice> UpdateInvoiceStatusAsync(string invoiceNumber, string status);
    Task<bool> CanDeleteInvoiceAsync(string invoiceNumber);
}
```

**IFinancialCalculationService (nouveau)**
```csharp
public interface IFinancialCalculationService
{
    decimal CalculateTPS(decimal subtotal);
    decimal CalculateTVQ(decimal subtotal);
    decimal CalculateGrossProfit(decimal totalSales, decimal costOfGoodsSold);
    decimal CalculateNetProfit(decimal grossProfit, decimal salaries, decimal operatingExpenses);
    Task<FinancialReport> GenerateMonthlyReportAsync(int year, int month);
}
```

### Module Gestion de la Relation Client (CRM)

#### Modèles de Données

**Customer (existant - à étendre)**
```csharp
public class Customer : INotifyPropertyChanged
{
    // Propriétés existantes
    public string CustomerId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    
    // Nouvelles propriétés requises
    public CustomerType Type { get; set; } // Particulier/Entreprise
    public CustomerStatus Status { get; set; } // Actif/Inactif/Prospect/Fidèle
    public DateTime LastActivityDate { get; set; }
    public decimal TotalSalesAmount { get; set; }
    public int TotalOrderCount { get; set; }
    public decimal AverageOrderValue { get; }
    public decimal CustomerScore { get; }
}
```

**CustomerInteraction (existant - à valider)**
```csharp
public class CustomerInteraction
{
    public string InteractionId { get; set; }
    public string CustomerId { get; set; }
    public DateTime Date { get; set; }
    public string EmployeeId { get; set; }
    public string Type { get; set; }
    public string Notes { get; set; }
    public int? Rating { get; set; }
    public bool IsSystemGenerated { get; set; }
}
```

**MarketingCampaign (existant - à valider)**
```csharp
public class MarketingCampaign
{
    public string CampaignId { get; set; }
    public string Name { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; }
    public decimal ResponseRate { get; set; }
    public bool IsArchived { get; set; }
}
```

#### Services

**ICustomerService (à étendre)**
```csharp
public interface ICustomerService
{
    Task<bool> ValidateUniqueEmailAsync(string email, string? excludeCustomerId = null);
    Task<Customer> CreateCustomerAsync(Customer customer);
    Task<Customer> UpdateCustomerStatusAsync(string customerId, CustomerStatus newStatus);
    Task<bool> CanDeleteCustomerAsync(string customerId);
    Task<bool> CanCreateOrderAsync(string customerId);
    Task ProcessFirstOrderAsync(string customerId);
    Task CheckLoyaltyStatusAsync(string customerId);
    Task CheckInactivityStatusAsync();
    Task<CustomerMetrics> CalculateMetricsAsync();
}
```

**ICustomerAnalyticsService (nouveau)**
```csharp
public interface ICustomerAnalyticsService
{
    Task<decimal> CalculateRetentionRateAsync();
    Task<decimal> CalculateConversionRateAsync();
    Task<decimal> CalculateAverageBasketAsync();
    Task<decimal> CalculateCustomerLifetimeValueAsync(string customerId);
    Task<decimal> CalculateCustomerScoreAsync(string customerId);
}
```

## Modèles de Données

### Énumérations

```csharp
public enum CustomerStatus
{
    Prospect,
    Actif,
    Fidèle,
    Inactif
}

public enum CustomerType
{
    Particulier,
    Entreprise
}

public enum ProductStatus
{
    Actif,
    Inactif,
    Discontinué
}

public enum MovementType
{
    IN,
    OUT,
    Adjustment
}
```

### Relations entre Entités

```mermaid
erDiagram
    Customer ||--o{ Sale : "passe"
    Customer ||--o{ CustomerInteraction : "a"
    Sale ||--|| Invoice : "génère"
    Sale ||--o{ SaleLineItem : "contient"
    Product ||--o{ SaleLineItem : "vendu dans"
    Product ||--o{ StockMovement : "affecte"
    Product }o--|| Category : "appartient à"
    Product }o--|| Supplier : "fourni par"
    Invoice ||--o{ Payment : "reçoit"
```

## Gestion des Erreurs

### Stratégie de Gestion d'Erreurs

1. **Validation des Données**
   - Validation côté client avec IDataErrorInfo
   - Validation côté service avec exceptions typées
   - Messages d'erreur localisés

2. **Exceptions Métier**
   ```csharp
   public class BusinessRuleException : Exception
   public class ValidationException : Exception
   public class DataConsistencyException : Exception
   ```

3. **Logging**
   - Utilisation de ILogger pour tracer les opérations
   - Niveaux : Information, Warning, Error, Critical
   - Stockage des logs pour audit

### Règles de Validation Transversales

**ValidationService**
```csharp
public class ValidationService
{
    public ValidationResult ValidateProduct(Product product);
    public ValidationResult ValidateCustomer(Customer customer);
    public ValidationResult ValidateInvoice(Invoice invoice);
    public ValidationResult ValidateSale(Sale sale);
}
```

## Stratégie de Test

### Tests Unitaires

1. **Tests de Modèles**
   - Validation des propriétés calculées
   - Tests des règles métier intégrées

2. **Tests de Services**
   - Tests des règles de validation
   - Tests des calculs financiers
   - Tests d'intégration entre modules

3. **Tests de ViewModels**
   - Tests des commandes
   - Tests du binding de données

### Tests d'Intégration

1. **Tests Inter-modules**
   - Vente → Mise à jour stock
   - Vente → Création facture
   - Paiement → Mise à jour statut

2. **Tests de Cohérence des Données**
   - Vérification des contraintes référentielles
   - Tests des transactions

### Framework de Test

```csharp
[TestClass]
public class ProductServiceTests
{
    [TestMethod]
    public async Task CreateProduct_WithValidData_ShouldSucceed()
    
    [TestMethod]
    public async Task CreateProduct_WithDuplicateSKU_ShouldThrowException()
    
    [TestMethod]
    public async Task UpdateStock_WhenSaleProcessed_ShouldDecrease()
}
```

## Intégration Inter-modules

### Service d'Orchestration

**IBusinessOrchestrationService**
```csharp
public interface IBusinessOrchestrationService
{
    Task ProcessSaleAsync(Sale sale);
    Task ProcessPurchaseOrderAsync(PurchaseOrder order);
    Task ProcessPaymentAsync(Payment payment);
    Task UpdateCustomerStatusAsync(string customerId);
}
```

### Événements Système

```csharp
public class SystemEvents
{
    public event EventHandler<SaleProcessedEventArgs> SaleProcessed;
    public event EventHandler<StockUpdatedEventArgs> StockUpdated;
    public event EventHandler<CustomerStatusChangedEventArgs> CustomerStatusChanged;
    public event EventHandler<LowStockAlertEventArgs> LowStockAlert;
}
```

## Sécurité et Autorisations

### Modèle d'Autorisation

```csharp
public enum Permission
{
    ViewProducts,
    ManageProducts,
    ViewFinances,
    ManageFinances,
    ViewCustomers,
    ManageCustomers,
    ViewReports,
    ManageUsers
}

public class User
{
    public string UserId { get; set; }
    public string Username { get; set; }
    public List<Permission> Permissions { get; set; }
    public bool IsActive { get; set; }
}
```

### Service d'Autorisation

```csharp
public interface IAuthorizationService
{
    bool HasPermission(string userId, Permission permission);
    Task<bool> CanAccessModuleAsync(string userId, string moduleName);
    Task<List<Permission>> GetUserPermissionsAsync(string userId);
}
```

## Performance et Optimisation

### Stratégies d'Optimisation

1. **Chargement Paresseux**
   - Chargement des données à la demande
   - Pagination pour les grandes listes

2. **Cache**
   - Cache en mémoire pour les données fréquemment utilisées
   - Invalidation du cache lors des mises à jour

3. **Traitement Asynchrone**
   - Opérations longues en arrière-plan
   - Interface utilisateur réactive

### Métriques de Performance

```csharp
public interface IPerformanceMonitoringService
{
    Task LogOperationTimeAsync(string operation, TimeSpan duration);
    Task<PerformanceReport> GetPerformanceReportAsync();
    Task OptimizeDataAccessAsync();
}
```