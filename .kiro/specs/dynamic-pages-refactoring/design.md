# Design Document

## Overview

Cette conception vise à transformer l'application Nordik Adventure PGI d'une architecture avec des données hardcodées vers une architecture entièrement basée sur des services. L'objectif est de créer une couche de services complète qui gère toutes les opérations de données, permettant aux pages d'être dynamiques et réactives aux changements de données.

## Architecture

### Architecture Actuelle
- Services partiels : `ProductService` et `CustomerService` avec données hardcodées
- Pages avec données de test hardcodées dans le code-behind
- Aucune persistance des données entre les sessions
- Logique métier mélangée avec la logique de présentation

### Architecture Cible
- Couche de services complète pour toutes les entités métier
- Pages entièrement dynamiques utilisant les services
- Séparation claire entre logique métier et présentation
- Gestion centralisée des données avec cohérence garantie
- Pattern Repository pour l'accès aux données

## Components and Interfaces

### Services à Créer/Étendre

#### 1. SaleService
```csharp
public static class SaleService
{
    - GetAllSales() : List<Sale>
    - GetSaleById(string saleId) : Sale?
    - CreateSale(Sale sale) : void
    - UpdateSale(Sale sale) : void
    - DeleteSale(string saleId) : void
    - GetSalesByCustomer(string customerName) : List<Sale>
    - GetSalesByDateRange(DateTime start, DateTime end) : List<Sale>
}
```

#### 2. InvoiceService
```csharp
public static class InvoiceService
{
    - GetAllInvoices() : List<Invoice>
    - GetInvoiceByNumber(string invoiceNumber) : Invoice?
    - CreateInvoice(Invoice invoice) : void
    - UpdateInvoice(Invoice invoice) : void
    - DeleteInvoice(string invoiceNumber) : void
    - GetInvoicesByCustomer(string customerName) : List<Invoice>
    - GetOverdueInvoices() : List<Invoice>
    - CreateInvoiceFromSale(Sale sale) : Invoice
}
```

#### 3. PaymentService
```csharp
public static class PaymentService
{
    - GetAllPayments() : List<Payment>
    - GetPaymentById(string paymentId) : Payment?
    - RecordPayment(Payment payment) : void
    - UpdatePayment(Payment payment) : void
    - GetPaymentsByInvoice(string invoiceNumber) : List<Payment>
    - GetPaymentsByCustomer(string customerName) : List<Payment>
    - GetPaymentsByDateRange(DateTime start, DateTime end) : List<Payment>
}
```

#### 4. InteractionService
```csharp
public static class InteractionService
{
    - GetAllInteractions() : List<CustomerInteraction>
    - GetInteractionById(string interactionId) : CustomerInteraction?
    - CreateInteraction(CustomerInteraction interaction) : void
    - UpdateInteraction(CustomerInteraction interaction) : void
    - DeleteInteraction(string interactionId) : void
    - GetInteractionsByCustomer(string customerId) : List<CustomerInteraction>
    - GetInteractionsByType(string type) : List<CustomerInteraction>
}
```

#### 5. UserService
```csharp
public static class UserService
{
    - GetAllUsers() : List<User>
    - GetUserById(string userId) : User?
    - GetUserByUsername(string username) : User?
    - CreateUser(User user) : void
    - UpdateUser(User user) : void
    - DeleteUser(string userId) : void
    - AuthenticateUser(string username, string password) : User?
    - UpdateLastLogin(string userId) : void
}
```

#### 6. AccountingService
```csharp
public static class AccountingService
{
    - GetAllEntries() : List<AccountingEntry>
    - GetEntryById(string entryId) : AccountingEntry?
    - CreateEntry(AccountingEntry entry) : void
    - UpdateEntry(AccountingEntry entry) : void
    - DeleteEntry(string entryId) : void
    - GetEntriesByType(string type) : List<AccountingEntry>
    - GetEntriesByDateRange(DateTime start, DateTime end) : List<AccountingEntry>
    - CalculateBalance() : decimal
    - CreateEntryFromSale(Sale sale) : AccountingEntry
    - CreateEntryFromPayment(Payment payment) : AccountingEntry
}
```

#### 7. MarketingCampaignService
```csharp
public static class MarketingCampaignService
{
    - GetAllCampaigns() : List<MarketingCampaign>
    - GetCampaignById(string campaignId) : MarketingCampaign?
    - CreateCampaign(MarketingCampaign campaign) : void
    - UpdateCampaign(MarketingCampaign campaign) : void
    - DeleteCampaign(string campaignId) : void
    - GetActiveCampaigns() : List<MarketingCampaign>
    - GetCampaignsByStatus(string status) : List<MarketingCampaign>
}
```

#### 8. FinancialReportService
```csharp
public static class FinancialReportService
{
    - GetDashboardSummary() : DashboardSummary
    - GetSalesReport(DateTime start, DateTime end) : SalesReport
    - GetPaymentReport(DateTime start, DateTime end) : PaymentReport
    - GetProfitLossReport(DateTime start, DateTime end) : ProfitLossReport
    - GetCustomerAnalytics() : CustomerAnalytics
    - GetProductPerformance() : ProductPerformance
}
```

### Services Existants à Étendre

#### ProductService (Existant)
- Ajouter méthodes pour mise à jour des stocks après ventes
- Ajouter méthodes de recherche et filtrage avancées
- Ajouter gestion des mouvements de stock

#### CustomerService (Existant)
- Ajouter méthodes de mise à jour des statistiques client
- Ajouter méthodes de recherche avancée
- Intégrer avec les services de ventes et paiements

## Data Models

### Nouveaux Modèles Nécessaires

#### MarketingCampaign
```csharp
public class MarketingCampaign
{
    public string CampaignId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Budget { get; set; }
    public string Status { get; set; } // Planifiée, Active, Terminée, Annulée
    public string Type { get; set; } // Email, Réseaux sociaux, Publicité, Événement
    public List<string> TargetCustomers { get; set; }
    public string CreatedBy { get; set; }
}
```

#### DashboardSummary
```csharp
public class DashboardSummary
{
    public decimal TotalSales { get; set; }
    public decimal TotalPayments { get; set; }
    public decimal OutstandingInvoices { get; set; }
    public int TotalCustomers { get; set; }
    public int ActiveProducts { get; set; }
    public int LowStockProducts { get; set; }
    public List<Sale> RecentSales { get; set; }
    public List<Payment> RecentPayments { get; set; }
}
```

### Modèles Existants
- Tous les modèles existants sont bien conçus avec INotifyPropertyChanged
- Aucune modification structurelle nécessaire
- Les modèles supportent déjà le binding bidirectionnel

## Error Handling

### Stratégie de Gestion d'Erreurs

#### 1. Validation des Données
- Validation au niveau des services avant persistance
- Messages d'erreur localisés en français
- Validation des contraintes métier (ex: stock suffisant pour vente)

#### 2. Gestion des Exceptions
```csharp
public class ServiceException : Exception
{
    public string ErrorCode { get; }
    public ServiceException(string errorCode, string message) : base(message)
    {
        ErrorCode = errorCode;
    }
}
```

#### 3. Codes d'Erreur Standardisés
- `VALIDATION_ERROR`: Erreur de validation des données
- `NOT_FOUND`: Entité non trouvée
- `DUPLICATE_KEY`: Tentative de création d'un doublon
- `INSUFFICIENT_STOCK`: Stock insuffisant pour la vente
- `BUSINESS_RULE_VIOLATION`: Violation d'une règle métier

#### 4. Logging
- Utilisation de `System.Diagnostics.Debug` pour le logging
- Logs des opérations critiques (créations, modifications, suppressions)
- Logs des erreurs avec contexte complet

## Testing Strategy

### 1. Tests Unitaires des Services
- Test de chaque méthode CRUD
- Test des règles métier
- Test de la gestion d'erreurs
- Utilisation de données de test cohérentes

### 2. Tests d'Intégration
- Test de l'interaction entre services
- Test de la cohérence des données
- Test des workflows complets (vente → facture → paiement)

### 3. Tests de l'Interface Utilisateur
- Test du binding des données
- Test de la réactivité de l'interface
- Test des opérations CRUD depuis l'interface

### 4. Données de Test
- Jeu de données cohérent pour tous les services
- Données réalistes reflétant les cas d'usage
- Possibilité de réinitialiser les données de test

## Implementation Approach

### Phase 1: Services Fondamentaux
1. Créer les services manquants avec données de test
2. Étendre les services existants
3. Implémenter la gestion d'erreurs

### Phase 2: Refactorisation des Pages
1. Refactoriser les pages une par une
2. Remplacer les données hardcodées par des appels de service
3. Implémenter le binding bidirectionnel

### Phase 3: Intégration et Cohérence
1. Assurer la cohérence entre les services
2. Implémenter les workflows inter-services
3. Optimiser les performances

### Phase 4: Tests et Validation
1. Tests complets de tous les services
2. Tests d'intégration des workflows
3. Validation de l'expérience utilisateur

## Performance Considerations

### 1. Gestion Mémoire
- Utilisation de listes statiques pour la simulation de persistance
- Éviter les fuites mémoire avec proper disposal des événements
- Optimisation des requêtes de recherche

### 2. Réactivité Interface
- Utilisation d'ObservableCollection pour les listes dynamiques
- Binding efficace avec INotifyPropertyChanged
- Éviter les opérations lourdes sur le thread UI

### 3. Cohérence des Données
- Mise à jour immédiate de toutes les vues concernées
- Synchronisation des données entre services liés
- Validation de l'intégrité référentielle