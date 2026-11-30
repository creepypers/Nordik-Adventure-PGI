# Nordik Adventure PGI

**Nordik Adventure PGI** (Progiciel de Gestion Intégré) est une solution de gestion complète pour un commerce d'équipement de plein air. Elle combine :

- une **application de bureau WPF** destinée au personnel (stocks, finances, CRM, administration) ;
- une **boutique en ligne ASP.NET Core MVC** destinée aux clients (catalogue, panier, commande) ;
- une **bibliothèque partagée** (modèles + accès aux données via Entity Framework Core) qui permet aux deux applications de travailler sur **la même base SQL Server**.

Une commande passée sur le site web décrémente donc directement le stock et apparaît dans les ventes du client de bureau.

---

## Table des matières

- [Fonctionnalités](#fonctionnalités)
- [Technologies](#technologies)
- [Architecture du projet](#architecture-du-projet)
- [Prérequis](#prérequis)
- [Installation et lancement](#installation-et-lancement)
- [Comptes et accès](#comptes-et-accès)
- [Base de données](#base-de-données)
- [Données de démonstration](#données-de-démonstration)
- [Auteur](#auteur)

---

## Fonctionnalités

### Application de bureau (WPF)

Connexion sécurisée par rôle, puis accès à plusieurs modules depuis le menu principal :

| Module | Contenu |
| --- | --- |
| **Gestion des stocks** | Produits, catégories, fournisseurs, entrepôts, mouvements de stock, bons de commande (achats), réapprovisionnement, graphiques de tendance et alertes de stock |
| **Gestion financière** | Vue d'ensemble financière, ventes, factures, paiements, dépenses, écritures comptables, rapports financiers (dont profits et pertes), configuration des taxes (TPS / TVQ) |
| **CRM** | Clients, historique d'interactions, campagnes marketing (création, suivi, résultats, clôture), rapports de ventes par client, alertes de notation client |
| **Administration** | Gestion des utilisateurs et des rôles (visible uniquement pour les administrateurs) |

L'accès au module financier est restreint aux administrateurs, aux gestionnaires et au département Finance.

### Boutique en ligne (ASP.NET Core MVC)

- Catalogue de produits avec pages de détail et images
- Inscription et connexion des clients (mots de passe hachés avec **BCrypt**, authentification par cookie)
- Panier d'achat persistant, avec migration du panier invité vers le compte à la connexion
- Tunnel de commande avec vérification du stock en temps réel, mise à jour automatique des quantités et page de confirmation
- Paiement **simulé** (projet académique)

---

## Technologies

| Couche | Technologie |
| --- | --- |
| Langage / plateforme | C# 12, **.NET 9** |
| Client de bureau | WPF (XAML, MVVM léger avec `ViewModelBase` / `RelayCommand`, contrôles personnalisés, convertisseurs, thème dédié) |
| Site web | ASP.NET Core MVC, Razor, Bootstrap, jQuery Validation |
| Accès aux données | Entity Framework Core 9 (SQL Server) |
| Base de données | SQL Server LocalDB |
| Sécurité (web) | BCrypt.Net-Next, authentification par cookie, sessions |

---

## Architecture du projet

```
Nordik-Adventure-PGI/
├── Nordik Adventure PGI.sln
├── Nordik_adventure_BD.sql            # Script SQL de création du schéma
│
├── Nordik Adventure PGI/              #  Application de bureau WPF
│   ├── Views/                         #   Fenêtres, dialogues d'ajout/édition
│   │   └── Pages/                     #   Pages métier (produits, ventes, factures, CRM…)
│   ├── ViewModels/                    #   Logique de présentation (MVVM)
│   ├── Services/                      #   Services métier (ventes, stocks, comptabilité, taxes…)
│   ├── Controls/                      #   Contrôles réutilisables (graphiques, panneaux, cartes)
│   ├── Converters/                    #   Convertisseurs de binding XAML
│   └── Resources/                     #   Thème visuel (NordikAdventuresTheme.xaml)
│
├── NordikAdventure.Shared/            #  Bibliothèque partagée
│   ├── Models/                        #   Entités (Product, Sale, Customer, Invoice…)
│   ├── Data/                          #   NordikContext (DbContext) et DbInitializer (données initiales)
│   └── Migrations/                    #   Migrations Entity Framework Core
│
└── NordikAdventure.Web/               #  Boutique en ligne ASP.NET Core MVC
    ├── Controllers/                   #   Account, Cart, Home, Order, Products
    ├── Services/                      #   ShoppingCartService
    ├── ViewModels/                    #   Login, Register, CartItem
    ├── Views/                         #   Vues Razor
    └── wwwroot/                       #   CSS, JS, images des produits
```

Les deux applications référencent `NordikAdventure.Shared`, ce qui garantit un modèle de données unique.

---

## Prérequis

- **Windows 10 ou 11** (l'application WPF est exclusive à Windows)
- **[.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)**
- **SQL Server LocalDB** (installé avec Visual Studio, ou via SQL Server Express)
- *Recommandé :* **Visual Studio 2022 (17.12 ou plus récent)** avec les charges de travail « Développement .NET Desktop » et « ASP.NET et développement web »

---

## Installation et lancement

### 1. Cloner le dépôt

```bash
git clone https://github.com/creepypers/Nordik-Adventure-PGI.git
cd Nordik-Adventure-PGI
```

### 2. Lancer avec Visual Studio

1. Ouvrir `Nordik Adventure PGI.sln`.
2. Clic droit sur la solution → **Propriétés** → **Projets de démarrage multiples**, puis mettre **Nordik Adventure PGI** et **NordikAdventure.Web** sur *Démarrer* (ou lancer chaque projet séparément).
3. Appuyer sur **F5**.

### 3. Ou lancer en ligne de commande

```bash
# Application de bureau
dotnet run --project "Nordik Adventure PGI"

# Boutique en ligne
dotnet run --project NordikAdventure.Web --launch-profile https
```

La boutique est alors accessible sur :

- https://localhost:7088
- http://localhost:5219

> Au premier démarrage, la base de données est **créée et alimentée automatiquement** : aucune configuration manuelle n'est nécessaire.

---

## Comptes et accès

| Application | Accès |
| --- | --- |
| **Application de bureau** | Un compte administrateur est créé automatiquement au premier lancement : utilisateur `admin` / mot de passe `admin` |
| **Boutique en ligne** | Les clients créent leur propre compte depuis la page **Inscription** |

> Le compte `admin` / `admin` est destiné **uniquement au développement et à la démonstration**. Changez ce mot de passe depuis le module *Gestion des utilisateurs* avant tout usage réel.

---

## Base de données

Par défaut, les deux applications se connectent à une base **SQL Server LocalDB** nommée `NordikAdventureDb` :

```
Server=(localdb)\mssqllocaldb;Database=NordikAdventureDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

La chaîne de connexion est définie dans `NordikAdventure.Shared/Data/NordikContext.cs`. Pour utiliser un autre serveur SQL Server, modifiez-la à cet endroit.

Le script `Nordik_adventure_BD.sql` à la racine permet de recréer le schéma manuellement si vous préférez ne pas passer par la création automatique.

Principales entités : produits, catégories, fournisseurs, entrepôts, mouvements de stock, bons de commande, clients, interactions, campagnes marketing, ventes et lignes de vente, factures, paiements, dépenses, écritures comptables, configuration des taxes, utilisateurs, paniers.

---

## Données de démonstration

Au premier lancement, la base est initialisée avec un catalogue prêt à l'emploi :

- **5 catégories** : Tentes & abris, Sacs & portage, Vêtements techniques, Accessoires & cuisine, Électronique & navigation
- **30 produits** avec SKU, coûts, prix, stocks minimum et de sécurité, délais de livraison et images
- **7 fournisseurs**
- **19 emplacements d'entrepôt** répartis en zones A à E

Les calculs de vente intègrent les taxes québécoises : **TPS 5 %** et **TVQ 9,975 %**.

---

## Auteur

Projet réalisé par [**creepypers**](https://github.com/creepypers).
