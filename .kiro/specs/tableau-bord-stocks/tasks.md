# Plan d'implémentation - Tableau de bord Gestion des stocks et produits

- [x] 1. Configuration de base et ressources

  - Créer le ResourceDictionary avec la palette de couleurs Nordik Adventures (#FAF7F3, #F0E4D3, #DCC5B2, #D9A299)
  - Définir les styles de base pour la typographie sans-serif moderne (Nunito/Inter/Poppins)
  - Configurer les brushes et gradients pour les éléments blob
  - _Exigences : 1.1, 1.2, 1.3_

- [x] 2. Modèles de données et ViewModels

  - [x] 2.1 Créer les classes de modèles de données

    - Implémenter la classe Product avec propriétés SKU, Name, Category, Quantity, Threshold, Supplier, SalePrice, CostPrice, Status
    - Créer la classe StockMovement pour l'historique des mouvements
    - Développer la classe DashboardSummary pour les indicateurs de synthèse
    - Ajouter INotifyPropertyChanged aux modèles nécessaires
    - _Exigences : 5.1, 8.3, 4.3_

  - [x] 2.2 Implémenter le ViewModel principal

    - Créer StockDashboardViewModel avec ObservableCollection pour les produits
    - Ajouter les propriétés pour les cartes de synthèse (TotalStockValue, ProductsToRestock, ActiveSuppliers)
    - Implémenter les commandes pour les boutons d'action (Add, Edit, Delete, CreateSupplierOrder)
    - Créer les propriétés pour l'historique des mouvements et les données de graphique
    - _Exigences : 4.1, 4.3, 6.4, 7.3, 8.1, 9.2_

- [x] 3. Contrôles personnalisés blob

  - [x] 3.1 Développer le contrôle BlobCard

    - Créer le UserControl BlobCard avec DependencyProperties (Title, Value, Icon, GradientStart, GradientEnd)
    - Implémenter le template XAML avec forme organique utilisant Path geometry
    - Ajouter DropShadowEffect pour l'ombre douce et animations au survol
    - Appliquer les dégradés du clair (#FAF7F3) vers le soutenu (#DCC5B2)
    - _Exigences : 4.1, 4.2, 4.4_

  - [x] 3.2 Créer le contrôle BlobButton

    - Développer la classe BlobButton héritant de Button avec DependencyProperty pour BlobShape et Icon
    - Implémenter le ControlTemplate avec forme organique et couleur d'accent #D9A299
    - Créer les VisualStates (Normal, MouseOver, Pressed, Disabled) avec transitions fluides
    - Ajouter les effets visuels de survol et de clic
    - _Exigences : 6.1, 6.2, 6.3_

- [x] 4. Structure de navigation

  - [x] 4.1 Implémenter la barre supérieure (HeaderSection)

    - Créer le UserControl HeaderSection avec logo Nordik Adventures, champ de recherche et icône utilisateur
    - Styliser le champ de recherche avec les couleurs d'accent (#D9A299)
    - Implémenter la fonctionnalité de recherche de produits avec binding vers le ViewModel
    - Afficher l'indication "Admin" pour l'utilisateur connecté
    - _Exigences : 2.1, 2.2, 2.3, 2.4_

  - [x] 4.2 Développer le menu latéral (SideNavigationPanel)

    - Créer le UserControl avec ListBox pour les sections (Tableau de bord, Produits, Fournisseurs, Réapprovisionnement, Mouvements, Rapports)
    - Appliquer le style blob cohérent avec l'identité visuelle
    - Implémenter la sélection et mise en évidence visuelle de la section active
    - Ajouter les effets de survol pour les éléments du menu
    - _Exigences : 3.1, 3.2, 3.3, 3.4_

- [x] 5. Zone de contenu principal

  - [x] 5.1 Créer la section des cartes de synthèse

    - Implémenter SummaryCardsSection avec UniformGrid pour disposer les trois BlobCards
    - Configurer les cartes "Valeur totale du stock", "Produits à réapprovisionner", "Fournisseurs actifs"
    - Établir le binding vers les propriétés du ViewModel pour les valeurs dynamiques
    - Appliquer la cohérence du style blob organique
    - _Exigences : 4.1, 4.2, 4.3, 4.4_

  - [x] 5.2 Développer le tableau des produits

    - Créer ProductTableSection avec DataGrid stylisé selon l'identité visuelle
    - Configurer les colonnes : SKU, Nom du produit, Catégorie, Quantité, Seuil, Fournisseur, Prix de vente, Coût d'achat, Statut
    - Appliquer la couleur d'accent #D9A299 aux en-têtes de colonnes
    - Implémenter le tri et la recherche dans le tableau avec binding vers ObservableCollection
    - _Exigences : 5.1, 5.2, 5.3, 5.4_

  - [x] 5.3 Ajouter les boutons d'action au tableau

    - Créer le panel de boutons avec BlobButtons "Ajouter produit", "Modifier", "Supprimer"
    - Appliquer le style blob accentué avec couleur #D9A299
    - Implémenter les commandes dans le ViewModel pour chaque action
    - Ajouter la gestion des états (enabled/disabled) selon la sélection
    - _Exigences : 6.1, 6.2, 6.3, 6.4_

- [x] 6. Section d'alerte et historique

  - [x] 6.1 Implémenter la section d'alerte de réapprovisionnement

    - Créer AlertSection avec Border utilisant couleur #D9A299 translucide
    - Développer la logique pour détecter les produits sous le seuil de stock
    - Afficher la liste des produits à commander avec ItemsControl
    - Ajouter le BlobButton "Créer commande fournisseur" avec commande associée
    - _Exigences : 7.1, 7.2, 7.3, 7.4_

  - [x] 6.2 Créer l'historique des mouvements

    - Implémenter MovementHistorySection avec timeline fluide dans conteneur blob
    - Créer le DataTemplate pour chaque mouvement avec pictogrammes IN/OUT
    - Configurer l'affichage des données (date, produit, quantité, type de mouvement)
    - Appliquer le style blob cohérent avec ScrollViewer personnalisé
    - _Exigences : 8.1, 8.2, 8.3, 8.4_

- [x] 7. Graphique et visualisation

  - [x] 7.1 Intégrer le graphique de répartition du stock

    - Ajouter la dépendance LiveCharts.Wpf ou OxyPlot au projet
    - Créer StockChartSection avec diagramme circulaire ou en barres organiques
    - Implémenter le binding vers les données de répartition par catégorie
    - Intégrer le graphique dans un cadre blob cohérent avec la palette de couleurs
    - _Exigences : 9.1, 9.2, 9.3, 9.4_

- [x] 8. Finalisation et intégration

  - [x] 8.1 Créer le contrôle principal StockDashboardView

    - Assembler tous les UserControls dans la structure principale
    - Configurer le DataContext avec StockDashboardViewModel
    - Implémenter la mise en page responsive avec Grid layouts
    - Tester l'intégration de tous les composants
    - _Exigences : 1.4, 10.3_

  - [x] 8.2 Ajouter le pied de page et finaliser l'interface

    - Créer FooterSection avec texte discret centré et couleur de rappel #F0E4D3
    - Vérifier la cohérence globale de l'ambiance chaleureuse et naturelle
    - Valider l'espacement généreux et la lisibilité maximale
    - Effectuer les ajustements finaux de l'identité visuelle
    - _Exigences : 10.1, 10.2, 10.3, 10.4_

- [x] 9. Tests et validation

  - [x] 9.1 Créer les tests unitaires pour les ViewModels

    - Tester les propriétés observables et les commandes du StockDashboardViewModel
    - Valider la logique de calcul des indicateurs de synthèse
    - Tester les filtres et la recherche dans la collection de produits
    - Vérifier la gestion des états d'erreur et de chargement
    - _Exigences : Toutes les exigences fonctionnelles_

  - [x] 9.2 Tester les contrôles personnalisés

    - Valider le comportement des BlobCard avec différentes données
    - Tester les animations et effets visuels des BlobButtons
    - Vérifier la cohérence des styles et de la palette de couleurs
    - Tester la responsivité sur différentes tailles d'écran
    - _Exigences : 1.1, 1.2, 1.3, 1.4_

- [x] 10. Intégration dans l'application principale

  - Modifier MainWindow.xaml pour intégrer le nouveau StockDashboardView
  - Configurer la navigation vers le tableau de bord depuis l'application principale
  - Tester l'intégration complète dans le contexte du PGI Nordik Adventures
  - Valider le respect de toutes les exigences d'interface utilisateur
  - _Exigences : Toutes les exigences_
