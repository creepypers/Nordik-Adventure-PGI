# Plan d'Implémentation - Système de Gestion Intégré

- [x] 1. Étendre les modèles de données existants

  - Ajouter les propriétés manquantes aux modèles Product, Customer et Invoice
  - Implémenter les propriétés calculées requises par les règles métier
  - Créer les énumérations pour les statuts et types
  - _Exigences : 1.1, 1.2, 1.5, 5.1, 5.3_

- [x] 2. Créer les nouveaux modèles de données

- [ ] 2. Créer les nouveaux modèles de données

  - Implémenter les modèles Category, Supplier, TaxConfiguration
  - Créer les modèles InvoiceLineItem, StockAlert, CustomerMetrics
  - Ajouter les modèles pour les événements système
  - _Exigences : 1.4, 3.1, 4.1, 9.2_

- [x] 3. Implémenter le service de validation transversale

  - Créer ValidationService avec toutes les règles de validation métier

  - Implémenter la validation des SKU uniques pour les produits
  - Ajouter la validation des prix de vente supérieurs aux coûts d'achat
  - Implémenter la validation des emails uniques pour les clients
  - _Exigences : 1.1, 1.2, 5.1, 9.1_

- [x] 4. Étendre ProductService avec les nouvelles règles métier

  - Implémenter la validation des seuils de stock positifs
  - Ajouter la vérification des contraintes avant suppression de produit

  - Implémenter le calcul de la marge brute selon la formule spécifiée
  - Créer la logique de calcul de la valeur totale du stock
  - _Exigences : 1.1, 1.2, 1.3, 1.4, 2.1, 2.2_

-

- [x] 5. Implémenter le service de gestion des mouvements de stock

  - Créer StockMovementService pour enregistrer tous les mouvements
  - Implémenter la mise à jour automatique du stock lors des achats (IN)
  - Ajouter la diminution automatique du stock lors des ventes (OUT)
  - Créer le système d'alertes de réapprovisionnement
  - _Exigences : 1.6, 1.7, 1.8, 8.2, 8.3_

- [x] 6. Étendre InvoiceService avec les calculs fiscaux

  - Implémenter le calcul automatique des taxes TPS (5%) et TVQ (9.975%)

  - Ajouter la génération de numéros de facture séquentiels et uniques
  - Créer la validation du stock suffisant avant validation de vente
  - Implémenter la génération automatique de facture lors d'une vente
  - _Exigences : 3.1, 3.2, 3.3, 3.6, 4.1, 4.2_

-

- [x] 7. Créer le service de gestion des paiements

  - Implémenter PaymentService avec validation des montants
  - Ajouter la mise à jour automatique du statut de facture lors des paiements

  - Créer la validation que les paiements n'excèdent pas le montant dû
  - Implémenter les contraintes de suppression pour factures non payées
  - _Exigences : 3.4, 3.7, 9.1_

- [x] 8. Implémenter le service de calculs financiers

  - Créer FinancialCalculationService pour tous les calculs métier
  - Implémenter le calcul du profit brut et net selon les formules
  - Ajouter la génération automatique des rapports mensuels
  - Créer les métriques de performance financière

  - _Exigences : 4.3, 4.4_

- [x] 9. Étendre CustomerService avec la gestion des statuts

  - Implémenter la validation des types de client (Particulier/Entreprise)

  - Ajouter la gestion automatique des changements de statut
  - Créer la conversion automatique Prospect → Actif lors de la première commande
  - Implémenter la promotion automatique vers statut Fidèle
  - _Exigences : 5.2, 5.3, 5.4, 5.5, 6.1, 6.2_

- [x] 10. Créer le service d'automatisation CRM

  - Implémenter la détection automatique d'inactivité (12 mois)

  - Ajouter la génération d'alertes pour évaluations négatives (≤2)
  - Créer l'enregistrement automatique des interactions lors des ventes
  - Implémenter l'envoi automatique d'emails de bienvenue
  - _Exigences : 6.3, 6.4, 6.7_

- [x] 11. Implémenter le service d'analytiques client

  - Créer CustomerAnalyticsService pour tous les calculs CRM

  - Implémenter le calcul du taux de fidélisation et de conversion
  - Ajouter le calcul du panier moyen et du chiffre d'affaires par client
  - Créer le calcul du score client selon la formule spécifiée
  - _Exigences : 7.1, 7.2, 7.3, 7.4, 7.5_

- [x] 12. Créer le service d'orchestration inter-modules

  - Implémenter BusinessOrchestrationService pour coordonner les modules
  - Ajouter la logique de traitement complet d'une vente (stock + facture + CRM)
  - Créer la gestion des achats fournisseurs avec mise à jour stock
  - Implémenter la synchronisation des données entre modules
  - _Exigences : 8.1, 8.2, 8.3, 8.4, 8.5, 8.6_

- [ ] 13. Implémenter le système d'événements

  - Créer SystemEvents pour la communication asynchrone entre modules
  - Ajouter les événements pour ventes, mouvements de stock, changements de statut
  - Implémenter les gestionnaires d'événements pour les mises à jour automatiques
  - Créer le système de notifications pour les alertes
  - _Exigences : 8.1, 8.4, 8.6_

- [ ] 14. Créer le service d'autorisation et sécurité

  - Implémenter AuthorizationService avec gestion des permissions
  - Ajouter la validation d'accès aux modules selon les autorisations
  - Créer les contraintes de modification (notes clients par auteur uniquement)
  - Implémenter la protection des données archivées
  - _Exigences : 9.3, 9.4, 9.5_

- [x] 15. Implémenter les contraintes de suppression

  - Ajouter la validation avant suppression de produits liés à des factures
  - Créer la protection contre suppression de clients avec ventes
  - Implémenter les contraintes de suppression pour factures non payées
  - Ajouter la validation des contraintes référentielles
  - _Exigences : 1.4, 9.1, 9.6_

-

- [x] 16. Créer les services de gestion des campagnes marketing



  - Étendre MarketingCampaignService avec validation des dates
  - Implémenter le calcul automatique du taux de réponse
  - Ajouter la protection contre modification des campagnes terminées
  - Créer le système d'archivage des campagnes
  - _Exigences : 5.6, 6.5, 9.4_

- [ ] 19. Étendre les ViewModels existants


  - Mettre à jour ProductViewModel avec les nouvelles propriétés et validations
  - Étendre CustomerViewModel avec la gestion des statuts et métriques
  - Ajouter les fonctionnalités manquantes dans InvoiceViewModel
  - Créer les ViewModels pour les nouveaux écrans (alertes, rapports)
  - _Exigences : Interface utilisateur pour toutes les fonctionnalités_

- [ ] 20. Implémenter le service de monitoring des performances

  - Créer PerformanceMonitoringService pour tracer les opérations
  - Ajouter le logging des temps d'exécution pour les opérations critiques
  - Implémenter les métriques de performance et les rapports
  - Créer les alertes de performance pour les opérations lentes
  - _Exigences : Performance et monitoring système_
-

- [x] 21. Créer les interfaces utilisateur pour les nouvelles fonctionnalités




  - Ajouter les écrans de gestion des catégories et fournisseurs
  - Créer l'interface pour les alertes de stock et les rapports
  - Implémenter les écrans de configuration des taxes
  - Ajouter les tableaux de bord avec métriques en temps réel
  - _Exigences : Interface utilisateur complète_
