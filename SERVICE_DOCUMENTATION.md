# Documentation des Services - Nordik Adventure PGI

## Vue d'ensemble

Cette documentation décrit tous les services implémentés dans l'application Nordik Adventure PGI. Tous les services utilisent des données en mémoire pour la simulation et sont entièrement fonctionnels pour les opérations CRUD.

## Services Principaux

### 1. SaleService

**Responsabilité**: Gestion des ventes et commandes clients

**Méthodes principales**:
- `GetAllSales()` - Récupère toutes les ventes
- `GetSaleById(string saleId)` - Récupère une vente par ID
- `CreateSale(Sale sale)` - Crée une nouvelle vente
- `UpdateSale(Sale sale)` - Met à jour une vente existante
- `DeleteSale(string saleId)` - Supprime une vente
- `GetSalesByCustomer(string customerName)` - Ventes par client
- `GetSalesByDateRange(DateTime start, DateTime end)` - Ventes par période

**Intégrations**:
- Met à jour automatiquement les stocks via ProductService
- Met à jour les statistiques client via CustomerService
- Crée des écritures comptables via AccountingService

### 2. InvoiceService

**Responsabilité**: Gestion des factures

**Méthodes principales**:
- `GetAllInvoices()` - Récupère toutes les factures
- `GetInvoiceByNumber(string invoiceNumber)` - Récupère une facture par numéro
- `CreateInvoice(Invoice invoice)` - Crée une nouvelle facture
- `UpdateInvoice(Invoice invoice)` - Met à jour une facture
- `DeleteInvoice(string invoiceNumber)` - Supprime une facture
- `GetInvoicesByCustomer(string customerName)` - Factures par client
- `GetOverdueInvoices()` - Factures en retard
- `CreateInvoiceFromSale(Sale sale)` - Crée une facture depuis une vente

**Fonctionnalités**:
- Génération automatique de numéros de facture
- Calcul automatique des dates d'échéance
- Gestion des statuts (Non payée, Payée, En retard)

### 3. PaymentService

**Responsabilité**: Gestion des paiements

**Méthodes principales**:
- `GetAllPayments()` - Récupère tous les paiements
- `GetPaymentById(string paymentId)` - Récupère un paiement par ID
- `RecordPayment(Payment payment)` - Enregistre un nouveau paiement
- `UpdatePayment(Payment payment)` - Met à jour un paiement
- `GetPaymentsByInvoice(string invoiceNumber)` - Paiements par facture
- `GetPaymentsByCustomer(string customerName)` - Paiements par client
- `GetTotalPaymentsForInvoice(string invoiceNumber)` - Total payé pour une facture
- `GetRecentPayments(int days)` - Paiements récents

**Intégrations**:
- Met à jour automatiquement le statut des factures
- Crée des écritures comptables pour chaque paiement

### 4. CustomerService (Étendu)

**Responsabilité**: Gestion des clients et leurs statistiques

**Méthodes principales**:
- `GetAllCustomers()` - Récupère tous les clients
- `GetCustomerById(string customerId)` - Client par ID
- `GetCustomerByName(string name)` - Client par nom
- `CreateCustomer(Customer customer)` - Crée un nouveau client
- `UpdateCustomer(Customer customer)` - Met à jour un client
- `DeleteCustomer(string customerId)` - Supprime un client
- `GetCustomerHistory(string customerName)` - Historique complet du client
- `UpdateCustomerStatistics(string customerName)` - Met à jour les statistiques

**Nouvelles fonctionnalités**:
- Calcul automatique des statistiques (total achats, dernière commande, etc.)
- Historique complet des interactions et transactions

### 5. ProductService (Étendu)

**Responsabilité**: Gestion des produits et stocks

**Méthodes existantes étendues**:
- `UpdateStock(string sku, int quantity)` - Met à jour le stock
- `GetLowStockProducts()` - Produits en rupture de stock
- `GetProductsBySKU(List<string> skus)` - Produits par liste de SKU
- `SearchProducts(string searchTerm)` - Recherche de produits
- `GetProductsByCategory(string category)` - Produits par catégorie

**Nouvelles fonctionnalités**:
- Gestion automatique des mouvements de stock lors des ventes
- Alertes de stock faible
- Calcul de la valeur totale du stock

### 6. InteractionService

**Responsabilité**: Gestion des interactions client (CRM)

**Méthodes principales**:
- `GetAllInteractions()` - Récupère toutes les interactions
- `GetInteractionById(string interactionId)` - Interaction par ID
- `CreateInteraction(CustomerInteraction interaction)` - Crée une interaction
- `UpdateInteraction(CustomerInteraction interaction)` - Met à jour une interaction
- `DeleteInteraction(string interactionId)` - Supprime une interaction
- `GetInteractionsByCustomer(string customerId)` - Interactions par client
- `GetInteractionsByType(string type)` - Interactions par type

**Types d'interactions supportés**:
- Appel téléphonique
- Courriel
- Rencontre
- Support technique

### 7. UserService

**Responsabilité**: Gestion des utilisateurs et authentification

**Méthodes principales**:
- `GetAllUsers()` - Récupère tous les utilisateurs
- `GetUserById(string userId)` - Utilisateur par ID
- `GetUserByUsername(string username)` - Utilisateur par nom d'utilisateur
- `CreateUser(User user)` - Crée un nouvel utilisateur
- `UpdateUser(User user)` - Met à jour un utilisateur
- `DeleteUser(string userId)` - Supprime un utilisateur
- `AuthenticateUser(string username, string password)` - Authentification
- `UpdateLastLogin(string userId)` - Met à jour la dernière connexion

**Fonctionnalités de sécurité**:
- Hashage des mots de passe avec BCrypt
- Gestion des rôles (Administrateur, Utilisateur, Invité)
- Suivi des connexions

### 8. AccountingService

**Responsabilité**: Comptabilité et écritures comptables

**Méthodes principales**:
- `GetAllEntries()` - Récupère toutes les écritures
- `GetEntryById(string entryId)` - Écriture par ID
- `CreateEntry(AccountingEntry entry)` - Crée une écriture
- `UpdateEntry(AccountingEntry entry)` - Met à jour une écriture
- `DeleteEntry(string entryId)` - Supprime une écriture
- `GetEntriesByType(string type)` - Écritures par type
- `GetEntriesByDateRange(DateTime start, DateTime end)` - Écritures par période
- `CalculateBalance()` - Calcule la balance comptable
- `CreateEntryFromSale(Sale sale)` - Crée une écriture depuis une vente
- `CreateEntryFromPayment(Payment payment)` - Crée une écriture depuis un paiement

**Types d'écritures**:
- Vente
- Paiement
- Achat
- Salaire
- Autre

### 9. MarketingCampaignService

**Responsabilité**: Gestion des campagnes marketing

**Méthodes principales**:
- `GetAllCampaigns()` - Récupère toutes les campagnes
- `GetCampaignById(string campaignId)` - Campagne par ID
- `CreateCampaign(MarketingCampaign campaign)` - Crée une campagne
- `UpdateCampaign(MarketingCampaign campaign)` - Met à jour une campagne
- `DeleteCampaign(string campaignId)` - Supprime une campagne
- `GetActiveCampaigns()` - Campagnes actives
- `GetCampaignsByStatus(string status)` - Campagnes par statut
- `GetCampaignsByType(string type)` - Campagnes par type

**Types de campagnes**:
- Email
- Réseaux sociaux
- Publicité
- Événement

**Statuts de campagnes**:
- Planifiée
- Active
- Terminée
- Annulée

### 10. FinancialReportService

**Responsabilité**: Génération de rapports financiers et analyses

**Méthodes principales**:
- `GetDashboardSummary()` - Résumé du tableau de bord
- `GetSalesReport(DateTime start, DateTime end)` - Rapport de ventes
- `GetPaymentReport(DateTime start, DateTime end)` - Rapport de paiements
- `GetProfitLossReport(DateTime start, DateTime end)` - Rapport profit/perte
- `GetCustomerAnalytics()` - Analyses client
- `GetProductPerformance()` - Performance des produits

**Métriques calculées**:
- Chiffre d'affaires total
- Paiements reçus
- Factures impayées
- Analyses de performance
- Tendances de vente

## Services de Support

### ValidationHelper

**Responsabilité**: Validation des données et règles métier

**Méthodes**:
- `ValidateSale(Sale sale)` - Valide une vente
- `ValidateCustomer(Customer customer)` - Valide un client
- `ValidateProduct(Product product)` - Valide un produit
- `ValidatePayment(Payment payment)` - Valide un paiement

### DataConsistencyService

**Responsabilité**: Maintien de la cohérence des données entre services

**Fonctionnalités**:
- Synchronisation automatique des données
- Vérification de l'intégrité référentielle
- Mise à jour en cascade des données liées

### PerformanceOptimizationService

**Responsabilité**: Optimisation des performances de l'interface

**Fonctionnalités**:
- Cache en mémoire pour les données fréquemment utilisées
- Collections optimisées avec ObservableCollection
- Recherche avec debouncing
- Exécution sur le thread UI

## Gestion d'Erreurs

Tous les services implémentent une gestion d'erreurs robuste avec :

### ServiceException

Classe d'exception personnalisée avec codes d'erreur :
- `VALIDATION_ERROR` - Erreur de validation
- `NOT_FOUND` - Entité non trouvée
- `DUPLICATE_KEY` - Tentative de création d'un doublon
- `INSUFFICIENT_STOCK` - Stock insuffisant
- `BUSINESS_RULE_VIOLATION` - Violation d'une règle métier

### Logging

Utilisation de `System.Diagnostics.Debug` pour :
- Opérations CRUD importantes
- Erreurs avec contexte complet
- Métriques de performance

## Intégration des Services

### Flux de Données Typique

1. **Création d'une vente** :
   - SaleService crée la vente
   - ProductService met à jour les stocks
   - CustomerService met à jour les statistiques
   - AccountingService crée l'écriture comptable

2. **Enregistrement d'un paiement** :
   - PaymentService enregistre le paiement
   - InvoiceService met à jour le statut de la facture
   - AccountingService crée l'écriture de paiement

3. **Création d'une facture** :
   - InvoiceService crée la facture depuis une vente
   - Génération automatique du numéro
   - Calcul de la date d'échéance

## Données de Test

Tous les services sont pré-remplis avec des données de test réalistes :
- 50+ clients avec historique complet
- 100+ produits dans diverses catégories
- 200+ ventes avec articles détaillés
- Factures et paiements correspondants
- Interactions client variées
- Campagnes marketing actives
- Utilisateurs avec différents rôles

## Performance et Optimisation

### Cache en Mémoire
- Données fréquemment utilisées mises en cache
- Invalidation automatique lors des modifications
- Amélioration significative des temps de réponse

### Collections Optimisées
- Utilisation d'ObservableCollection pour la réactivité
- Mise à jour efficace des interfaces utilisateur
- Gestion optimisée des événements PropertyChanged

### Recherche et Filtrage
- Recherche avec debouncing pour éviter les requêtes excessives
- Filtrage optimisé avec LINQ
- Pagination pour les grandes listes

## Sécurité

### Authentification
- Hashage sécurisé des mots de passe avec BCrypt
- Gestion des sessions utilisateur
- Contrôle d'accès basé sur les rôles

### Validation des Données
- Validation côté service pour toutes les opérations
- Prévention des injections et attaques
- Vérification de l'intégrité des données

## Tests et Qualité

### Tests Unitaires
- Tests complets pour tous les services
- Couverture des cas normaux et d'erreur
- Tests d'intégration entre services

### Validation Continue
- Vérification automatique de la cohérence des données
- Monitoring des performances
- Alertes en cas d'anomalie

## Conclusion

L'architecture de services de Nordik Adventure PGI offre :
- **Séparation claire des responsabilités**
- **Réutilisabilité et maintenabilité**
- **Performance optimisée**
- **Gestion d'erreurs robuste**
- **Intégration transparente entre modules**
- **Évolutivité pour de nouvelles fonctionnalités**

Tous les services sont entièrement fonctionnels et prêts pour la production, avec des données de test complètes permettant une démonstration immédiate de toutes les fonctionnalités.