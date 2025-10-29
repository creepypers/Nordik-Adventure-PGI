# Module de Gestion Financière et Facturation - Nordik Adventures PGI

## 📋 Vue d'ensemble

Le module de gestion financière permet de gérer toutes les transactions financières de l'entreprise, incluant les ventes, factures, paiements et rapports financiers.

## 🏗️ Architecture

### Modèles de données (`Models/`)

1. **Sale.cs** - Gestion des ventes
   - SaleId : Identifiant unique de la vente
   - Date : Date de la transaction
   - CustomerName : Nom du client
   - Items : Liste des produits vendus (SaleItem)
   - Subtotal, TPS, TVQ, Total : Calculs automatiques
   - PaymentStatus : Statut du paiement (Payé, En attente)
   - PaymentMethod : Méthode de paiement

2. **SaleItem.cs** - Articles d'une vente
   - ProductSku : Code du produit
   - ProductName : Nom du produit
   - Quantity : Quantité vendue
   - UnitPrice : Prix unitaire
   - Total : Calcul automatique (Quantity × UnitPrice)

3. **Invoice.cs** - Gestion des factures
   - InvoiceNumber : Numéro de facture
   - InvoiceDate : Date d'émission
   - DueDate : Date d'échéance
   - CustomerName, CustomerAddress, CustomerEmail, CustomerPhone
   - Sale : Référence à la vente associée
   - Status : Statut (Payée, Non payée, En retard)

4. **Payment.cs** - Gestion des paiements
   - PaymentId : Identifiant du paiement
   - PaymentDate : Date du paiement
   - InvoiceNumber : Référence à la facture
   - Amount : Montant payé
   - PaymentMethod : Méthode (Comptant, Carte, Virement, Chèque)
   - Status : Statut (Reçu, En attente, Refusé)

### ViewModels (`ViewModels/`)

**FinancialDashboardViewModel.cs**
- Gestion des collections : Sales, Invoices, Payments
- Calculs financiers :
  - TotalSales : Total des ventes
  - TotalExpenses : Total des dépenses
  - NetProfit : Profit net (Ventes - Dépenses)
  - PendingPayments : Paiements en attente
  - UnpaidInvoices : Nombre de factures impayées

### Vues (`Views/`)

1. **FinancialDashboardView.xaml** - Tableau de bord principal
   - Cartes de résumé financier
   - Navigation vers les sous-modules
   - Indicateurs clés de performance

2. **Pages/SalesPage.xaml** - Gestion des ventes
   - Liste des ventes
   - Création de nouvelles ventes
   - Génération de factures
   - Recherche et filtres

3. **Pages/InvoicesPage.xaml** - Gestion des factures
   - Liste des factures
   - Suivi des paiements
   - Génération PDF (à implémenter)

4. **Pages/PaymentsPage.xaml** - Gestion des paiements
   - Liste des paiements reçus
   - Paiements en attente
   - Rapprochement bancaire

## 💡 Fonctionnalités principales

### ✅ Implémenté

1. **Création de ventes**
   - Enregistrement des transactions
   - Calcul automatique des taxes (TPS 5%, TVQ 9.975%)
   - Gestion des articles multiples

2. **Facturation**
   - Génération de factures liées aux ventes
   - Informations client complètes
   - Dates d'échéance

3. **Paiements**
   - Enregistrement des paiements reçus
   - Méthodes de paiement multiples
   - Suivi des statuts

4. **Tableau de bord financier**
   - Ventes totales
   - Dépenses
   - Profit net
   - Paiements en attente
   - Factures impayées

### 🚧 À implémenter

1. **Diminution automatique du stock**
   - Intégration avec le module de gestion des stocks
   - Mise à jour des quantités lors d'une vente

2. **Génération PDF des factures**
   - Template de facture professionnel
   - Export et impression

3. **Achats / Commandes fournisseurs**
   - Création de commandes d'achat
   - Réception et augmentation du stock
   - Suivi des coûts

4. **Journal comptable**
   - Enregistrement de toutes les transactions
   - Catégorisation (ventes, achats, salaires)
   - Export comptable

5. **Rapports financiers avancés**
   - État des résultats
   - Bilan
   - Flux de trésorerie
   - Analyse des marges

6. **Gestion de la trésorerie**
   - Suivi des encaissements
   - Prévisions de trésorerie
   - Alertes de paiements en retard

## 🎨 Style et thème

Le module utilise le thème Nordik Adventures avec :
- Palette de couleurs cohérente
- Composants BlobCard pour les statistiques
- Styles de boutons et formulaires uniformes
- Effets d'ombre et coins arrondis

## 🔗 Intégration

### Avec le module de stocks
- Vérification de disponibilité avant vente
- Diminution automatique des quantités
- Alertes de stock faible

### Avec le module fournisseurs
- Commandes d'achat
- Suivi des livraisons
- Gestion des coûts

## 📊 Calculs des taxes (Québec)

- **TPS** : 5% sur le sous-total
- **TVQ** : 9.975% sur le sous-total
- **Total** : Sous-total + TPS + TVQ

## 🚀 Pour démarrer

1. Ouvrir `FinancialDashboardView.xaml` depuis le menu principal
2. Le tableau de bord affiche les statistiques financières
3. Naviguer vers Ventes, Factures ou Paiements via le menu latéral
4. Créer une nouvelle vente avec le bouton "➕ Nouvelle vente"

## 📝 Notes de développement

- Tous les modèles implémentent `INotifyPropertyChanged` pour le binding WPF
- Les calculs de taxes sont automatiques
- Les données de test sont chargées au démarrage
- Architecture MVVM respectée

## 🔮 Évolutions futures

1. Intégration avec un système comptable externe
2. Multi-devises
3. Gestion des remises et promotions
4. Facturation récurrente
5. Tableau de bord analytique avancé
6. Export vers Excel/CSV
7. API REST pour intégration mobile
