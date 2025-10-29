# Architecture des Modules - Nordik Adventures PGI

## 🏗️ Structure Modulaire

Le système PGI Nordik Adventures est organisé en **modules indépendants** pour une meilleure maintenabilité et évolutivité.

## 📦 Modules Disponibles

### 1. Module Gestion des Stocks 📦
**Fenêtre principale** : `StockDashboardView.xaml`
**Navigation** : `SideNavigationPanel.xaml`

#### Fonctionnalités
- 📊 Tableau de bord des stocks
- 📦 Gestion des produits
- 🏢 Gestion des fournisseurs
- 📋 Mouvements de stock
- 🔄 Réapprovisionnement
- 📈 Rapports et statistiques

#### Pages
- `ProductsPage.xaml` - Catalogue de produits
- `SuppliersPage.xaml` - Fournisseurs
- `MovementsPage.xaml` - Historique des mouvements
- `RestockingPage.xaml` - Réapprovisionnement
- `ReportsPage.xaml` - Rapports

#### Modèles
- `Product.cs` - Produits
- `StockMovement.cs` - Mouvements
- `CategoryStock.cs` - Stocks par catégorie
- `DashboardSummary.cs` - Résumé

### 2. Module Gestion Financière 💰
**Fenêtre principale** : `FinancialDashboardView.xaml`
**Navigation** : `FinancialNavigationPanel.xaml`

#### Fonctionnalités
- 💰 Gestion des ventes
- 📄 Facturation avec TPS/TVQ
- 💳 Paiements et encaissements
- 🛒 Achats fournisseurs (à venir)
- 📚 Journal comptable (à venir)
- 📈 Rapports financiers

#### Pages
- `SalesPage.xaml` - Ventes et commandes
- `InvoicesPage.xaml` - Factures
- `PaymentsPage.xaml` - Paiements
- `PurchasesPage.xaml` - Achats (à venir)
- `AccountingPage.xaml` - Comptabilité (à venir)

#### Modèles
- `Sale.cs` - Ventes
- `SaleItem.cs` - Articles vendus
- `Invoice.cs` - Factures
- `Payment.cs` - Paiements

## 🚀 Lancement de l'Application

### Option 1 : Fenêtre de Sélection
**Fichier** : `ModuleSelectionWindow.xaml`

Au démarrage, l'utilisateur choisit le module :
- 📦 Gestion des Stocks
- 💰 Gestion Financière

### Option 2 : Lancement Direct
Modifier `App.xaml` pour lancer directement un module :

```xml
<!-- Pour le module Stocks -->
<Application.StartupUri>Views/StockDashboardView.xaml</Application.StartupUri>

<!-- Pour le module Financier -->
<Application.StartupUri>Views/FinancialDashboardView.xaml</Application.StartupUri>

<!-- Pour la sélection -->
<Application.StartupUri>Views/ModuleSelectionWindow.xaml</Application.StartupUri>
```

## 🔗 Intégration entre Modules

### Données Partagées
Les modules peuvent partager des données via :
- Base de données commune (à implémenter)
- Services partagés
- Événements inter-modules

### Exemple d'Intégration
```csharp
// Lors d'une vente, diminuer le stock
public void ProcessSale(Sale sale)
{
    foreach (var item in sale.Items)
    {
        // Appel au module Stock
        StockService.DecreaseQuantity(item.ProductSku, item.Quantity);
    }
}
```

## 📁 Structure des Dossiers

```
Nordik Adventure PGI/
├── Models/
│   ├── Stock/
│   │   ├── Product.cs
│   │   ├── StockMovement.cs
│   │   └── CategoryStock.cs
│   └── Financial/
│       ├── Sale.cs
│       ├── Invoice.cs
│       └── Payment.cs
├── ViewModels/
│   ├── StockDashboardViewModel.cs
│   └── FinancialDashboardViewModel.cs
├── Views/
│   ├── StockDashboardView.xaml
│   ├── FinancialDashboardView.xaml
│   ├── ModuleSelectionWindow.xaml
│   └── Pages/
│       ├── Stock/
│       │   ├── ProductsPage.xaml
│       │   ├── SuppliersPage.xaml
│       │   └── ...
│       └── Financial/
│           ├── SalesPage.xaml
│           ├── InvoicesPage.xaml
│           └── ...
└── Controls/
    ├── SideNavigationPanel.xaml (Stocks)
    └── FinancialNavigationPanel.xaml (Financier)
```

## 🎨 Thème Commun

Les deux modules partagent :
- `NordikAdventuresTheme.xaml` - Palette de couleurs
- `BlobCard.xaml` - Cartes de statistiques
- `HeaderSection.xaml` - En-tête
- `FooterSection.xaml` - Pied de page

## 🔮 Modules Futurs

### 3. Module RH (à venir)
- Gestion des employés
- Horaires et présences
- Paie

### 4. Module CRM (à venir)
- Gestion des clients
- Historique des interactions
- Marketing

### 5. Module Rapports (à venir)
- Rapports consolidés
- Tableaux de bord exécutifs
- Export et impression

## 📝 Bonnes Pratiques

1. **Séparation des responsabilités**
   - Chaque module gère ses propres données
   - Communication via interfaces définies

2. **Réutilisation du code**
   - Composants UI partagés dans `/Controls`
   - Thème commun
   - Utilitaires partagés

3. **Navigation indépendante**
   - Chaque module a son propre panneau de navigation
   - Menus contextuels adaptés

4. **Tests unitaires**
   - Tester chaque module indépendamment
   - Tests d'intégration pour les interactions

## 🚧 Migration et Évolution

Pour ajouter un nouveau module :
1. Créer le dossier `Views/Pages/[NomModule]`
2. Créer les modèles dans `Models/[NomModule]`
3. Créer le ViewModel `[NomModule]DashboardViewModel.cs`
4. Créer le panneau de navigation `[NomModule]NavigationPanel.xaml`
5. Créer la vue principale `[NomModule]DashboardView.xaml`
6. Ajouter l'option dans `ModuleSelectionWindow.xaml`

## 📊 Avantages de l'Architecture Modulaire

✅ **Maintenabilité** : Code organisé et facile à maintenir
✅ **Évolutivité** : Ajout de modules sans impacter les existants
✅ **Performance** : Chargement uniquement du module nécessaire
✅ **Collaboration** : Équipes peuvent travailler sur différents modules
✅ **Tests** : Tests isolés par module
✅ **Déploiement** : Possibilité de déployer des modules séparément

## 🔐 Sécurité et Permissions

À implémenter :
- Authentification utilisateur
- Permissions par module
- Audit des actions
- Logs d'activité

---

**Version** : 1.0
**Date** : Janvier 2025
**Auteur** : Nordik Adventures Development Team
