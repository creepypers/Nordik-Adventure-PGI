# Document de conception - Tableau de bord Gestion des stocks et produits

## Vue d'ensemble

Cette conception détaille l'implémentation d'un tableau de bord moderne pour le module "Gestion des stocks et produits" du PGI Nordik Adventures. L'interface sera développée en WPF (.NET 9) avec un design organique utilisant des formes "blob" et une palette de couleurs naturelle reflétant l'identité de l'entreprise de plein air.

L'approche privilégie une architecture MVVM pour séparer la logique métier de l'interface utilisateur, avec des contrôles personnalisés pour les éléments blob et une gestion centralisée des styles et ressources.

## Architecture

### Structure générale
```
StockDashboardView (UserControl principal)
├── HeaderSection (Barre supérieure)
├── SideNavigationPanel (Menu latéral)
├── MainContentArea (Zone principale)
│   ├── SummaryCardsSection (Cartes de synthèse)
│   ├── ProductTableSection (Tableau des produits)
│   ├── AlertSection (Alertes de réapprovisionnement)
│   ├── MovementHistorySection (Historique des mouvements)
│   └── StockChartSection (Graphique de répartition)
└── FooterSection (Pied de page)
```

### Architecture MVVM
- **Model** : Classes de données (Product, Supplier, StockMovement, etc.)
- **ViewModel** : StockDashboardViewModel avec propriétés observables et commandes
- **View** : Contrôles XAML avec binding vers le ViewModel

### Gestion des ressources
- **ResourceDictionary** centralisé pour les couleurs, styles et templates
- **Converters** personnalisés pour la logique d'affichage
- **Custom Controls** pour les éléments blob réutilisables

## Composants et interfaces

### 1. Système de couleurs et styles

#### Palette de couleurs (ResourceDictionary)
```xml
<Color x:Key="PrimaryBackground">#FAF7F3</Color>
<Color x:Key="SecondaryBackground">#F0E4D3</Color>
<Color x:Key="InterfaceElements">#DCC5B2</Color>
<Color x:Key="AccentColor">#D9A299</Color>
<Color x:Key="TextPrimary">#4A4A4A</Color>
<Color x:Key="TextSecondary">#6B6B6B</Color>
```

#### Styles de base
- **BlobCardStyle** : Template pour les cartes avec formes organiques
- **BlobButtonStyle** : Boutons avec apparence organique et effets hover
- **NaturalTextStyle** : Typographie cohérente (Nunito/Inter/Poppins)
- **DataGridNaturalStyle** : Style personnalisé pour le tableau de données

### 2. Contrôles personnalisés

#### BlobCard (UserControl)
```csharp
public partial class BlobCard : UserControl
{
    public static readonly DependencyProperty TitleProperty;
    public static readonly DependencyProperty ValueProperty;
    public static readonly DependencyProperty IconProperty;
    public static readonly DependencyProperty GradientStartProperty;
    public static readonly DependencyProperty GradientEndProperty;
}
```

**Fonctionnalités :**
- Forme organique avec Path geometry personnalisée
- Dégradé configurable
- Ombre portée douce (DropShadowEffect)
- Animation au survol

#### BlobButton (Button personnalisé)
```csharp
public class BlobButton : Button
{
    public static readonly DependencyProperty BlobShapeProperty;
    public static readonly DependencyProperty IconProperty;
}
```

**Fonctionnalités :**
- Template avec forme organique
- États visuels (Normal, MouseOver, Pressed, Disabled)
- Transitions fluides

#### OrganicProgressBar (ProgressBar personnalisé)
Pour les indicateurs de stock avec apparence naturelle.

### 3. Structure de navigation

#### HeaderSection
- **Logo** : Image avec binding vers ressource
- **SearchBox** : TextBox avec style personnalisé et icône de recherche
- **UserProfile** : StackPanel avec icône et texte "Admin"

#### SideNavigationPanel
- **NavigationMenu** : ListBox avec ItemTemplate personnalisé
- **MenuItems** : Collection observable dans le ViewModel
- **Selection** : Gestion de l'élément sélectionné avec highlighting

### 4. Zone de contenu principal

#### SummaryCardsSection
```xml
<UniformGrid Rows="1" Columns="3">
    <local:BlobCard Title="Valeur totale du stock" 
                    Value="{Binding TotalStockValue}" 
                    Icon="💰"/>
    <local:BlobCard Title="Produits à réapprovisionner" 
                    Value="{Binding ProductsToRestock}" 
                    Icon="⚠️"/>
    <local:BlobCard Title="Fournisseurs actifs" 
                    Value="{Binding ActiveSuppliers}" 
                    Icon="🏢"/>
</UniformGrid>
```

#### ProductTableSection
- **DataGrid** avec style personnalisé
- **Colonnes** : SKU, Nom, Catégorie, Quantité, Seuil, Fournisseur, Prix vente, Coût achat, Statut
- **Tri et filtrage** intégrés
- **Boutons d'action** : Panel avec BlobButtons

#### AlertSection
- **Border** avec fond translucide (#D9A299 avec opacité)
- **ItemsControl** pour la liste des produits en alerte
- **BlobButton** "Créer commande fournisseur"

#### MovementHistorySection
- **Timeline** personnalisée avec ItemsControl
- **DataTemplate** pour chaque mouvement avec icônes IN/OUT
- **ScrollViewer** avec style personnalisé

#### StockChartSection
- **Chart control** (utilisation de LiveCharts.Wpf ou OxyPlot)
- **Container blob** avec Border et forme personnalisée
- **Légende** intégrée avec style cohérent

## Modèles de données

### Product
```csharp
public class Product : INotifyPropertyChanged
{
    public string SKU { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public int Quantity { get; set; }
    public int Threshold { get; set; }
    public string Supplier { get; set; }
    public decimal SalePrice { get; set; }
    public decimal CostPrice { get; set; }
    public ProductStatus Status { get; set; }
    public bool IsLowStock => Quantity <= Threshold;
}
```

### StockMovement
```csharp
public class StockMovement
{
    public DateTime Date { get; set; }
    public string ProductSKU { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public MovementType Type { get; set; } // IN, OUT
    public string Reference { get; set; }
}
```

### DashboardSummary
```csharp
public class DashboardSummary : INotifyPropertyChanged
{
    public decimal TotalStockValue { get; set; }
    public int ProductsToRestock { get; set; }
    public int ActiveSuppliers { get; set; }
    public ObservableCollection<CategoryStock> StockByCategory { get; set; }
}
```

## Gestion des erreurs

### Stratégie de gestion d'erreurs
1. **Validation des données** : Utilisation d'IDataErrorInfo sur les modèles
2. **Gestion des exceptions** : Try-catch avec logging dans le ViewModel
3. **Messages utilisateur** : Système de notifications avec BlobCard d'erreur
4. **États de chargement** : Indicateurs visuels pendant les opérations asynchrones

### Types d'erreurs gérées
- Erreurs de connexion aux données
- Validation des saisies utilisateur
- Erreurs de calcul des totaux
- Problèmes de performance sur gros volumes

## Stratégie de test

### Tests unitaires
- **ViewModels** : Test des propriétés, commandes et logique métier
- **Converters** : Validation des conversions de données
- **Models** : Test des propriétés calculées et validations

### Tests d'interface
- **Contrôles personnalisés** : Test des propriétés de dépendance
- **Styles et templates** : Validation visuelle automatisée
- **Navigation** : Test des transitions entre sections

### Tests d'intégration
- **Binding** : Vérification des liaisons ViewModel-View
- **Performance** : Test avec jeux de données volumineux
- **Responsive design** : Test sur différentes résolutions

### Outils de test
- **MSTest** ou **xUnit** pour les tests unitaires
- **Moq** pour les mocks de services
- **WPF Test Framework** pour les tests d'interface
- **Automated UI Testing** pour les scénarios complets

## Considérations techniques

### Performance
- **Virtualisation** : Utilisation de VirtualizingStackPanel pour les grandes listes
- **Binding optimisé** : OneWay binding quand possible
- **Lazy loading** : Chargement différé des données non critiques
- **Caching** : Mise en cache des calculs coûteux

### Accessibilité
- **AutomationProperties** : Noms et descriptions pour les lecteurs d'écran
- **Contraste** : Respect des ratios de contraste WCAG
- **Navigation clavier** : TabIndex et KeyboardNavigation appropriés
- **Tailles de police** : Support du scaling système

### Responsive design
- **Grid layouts** : Utilisation de Grid avec colonnes flexibles
- **MinWidth/MaxWidth** : Contraintes sur les éléments critiques
- **ViewBox** : Scaling automatique pour certains éléments
- **Breakpoints** : Adaptation selon la taille de fenêtre

### Internationalisation
- **Resources** : Utilisation de fichiers .resx pour les textes
- **CultureInfo** : Formatage des nombres et dates selon la locale
- **RTL Support** : Préparation pour les langues droite-à-gauche
- **Fonts** : Support des caractères spéciaux québécois

## Architecture des données

### Source de données
- **Interface IStockDataService** : Abstraction pour l'accès aux données
- **Mock implementation** : Pour les tests et le développement
- **Future database integration** : Préparation pour Entity Framework

### Gestion d'état
- **ObservableCollection** : Pour les listes réactives
- **INotifyPropertyChanged** : Pour les propriétés individuelles
- **Command pattern** : Pour les actions utilisateur
- **Event aggregation** : Pour la communication entre composants

Cette conception fournit une base solide pour implémenter un tableau de bord moderne et fonctionnel, respectant l'identité visuelle de Nordik Adventures tout en maintenant les standards de qualité d'un système ERP professionnel.