# Module CRM - Gestion de la Relation Client

## Vue d'ensemble

Le module CRM (Customer Relationship Management) de Nordik Adventures PGI permet de gérer efficacement les relations avec vos clients, de suivre leurs interactions et d'analyser leurs achats.

## Fonctionnalités principales

### 1. Gestion des Clients (Fiche Client Complète)

#### Création et modification des clients
- **Informations de base**
  - ID Client (généré automatiquement)
  - Nom complet
  - Entreprise (optionnel)

- **Coordonnées**
  - Email
  - Téléphone
  - Adresse complète (rue, ville, province, code postal, pays)

- **Notes**
  - Champ libre pour ajouter des informations supplémentaires

#### Fonctionnalités
- ✅ Création de nouveaux clients
- ✅ Modification des informations existantes
- ✅ Suppression de clients (avec confirmation)
- ✅ Recherche et filtrage des clients
- ✅ Vue détaillée de chaque client

### 2. Suivi des Interactions

#### Types d'interactions supportés
- 📞 Appel téléphonique
- 📧 Courriel
- 🤝 Rencontre
- 💰 Vente
- 💳 Paiement
- 📋 Suivi
- 📝 Autre

#### Informations enregistrées
- Date et heure de l'interaction
- Type d'interaction
- Sujet
- Description détaillée
- Document associé (optionnel)
- Créé par (nom de l'employé)

#### Fonctionnalités
- ✅ Ajout d'interactions depuis la fiche client
- ✅ Historique complet des interactions par client
- ✅ Vue globale de toutes les interactions
- ✅ Filtrage par type et par client
- ✅ Attachement de documents (factures, courriels, etc.)

### 3. Rapports de Ventes

#### Statistiques par client
- Total des ventes
- Nombre de commandes
- Valeur moyenne des commandes
- Historique des achats

#### Suivi des paiements
- Montants payés
- Montants en attente
- Montants en retard

#### Fonctionnalités
- ✅ Génération de rapports par client
- ✅ Filtrage par période (30 jours, 90 jours, année, etc.)
- ✅ Export en PDF (à implémenter)
- ✅ Visualisation de l'historique complet des achats

### 4. Tableau de bord CRM

#### Indicateurs clés
- 👥 Total des clients
- ✅ Clients actifs (avec commandes)
- 💰 Revenu total généré
- 📞 Nombre d'interactions

#### Fonctionnalités
- ✅ Vue d'ensemble des statistiques
- ✅ Liste des clients récents
- ✅ Accès rapide aux fonctionnalités principales

## Navigation

Le module CRM dispose d'un menu de navigation latéral avec 4 sections principales:

1. **📊 Tableau de bord** - Vue d'ensemble et statistiques
2. **👤 Clients** - Gestion de la liste des clients
3. **📝 Interactions** - Historique de toutes les interactions
4. **📈 Rapports de ventes** - Analyse des ventes par client

## Intégration avec les autres modules

### Module Financier
- Les ventes créées dans le module Financier sont liées aux clients du CRM
- Les factures et paiements sont automatiquement associés aux clients
- Les statistiques de ventes sont synchronisées

### Base de données
- Toutes les informations clients servent de base à la facturation
- Les coordonnées sont utilisées pour générer les factures
- L'historique des achats est accessible depuis le CRM

## Utilisation

### Créer un nouveau client
1. Cliquer sur "👤 Clients" dans le menu
2. Cliquer sur "+ Nouveau Client"
3. Remplir les informations obligatoires (nom, email, téléphone)
4. Ajouter les informations optionnelles (entreprise, adresse, notes)
5. Cliquer sur "Enregistrer"

### Ajouter une interaction
1. Ouvrir la fiche d'un client (double-clic sur la liste)
2. Cliquer sur "+ Nouvelle interaction"
3. Sélectionner le type d'interaction
4. Remplir le sujet et la description
5. Attacher un document si nécessaire
6. Cliquer sur "Enregistrer"

### Générer un rapport de ventes
1. Cliquer sur "📈 Rapports de ventes" dans le menu
2. Sélectionner un client dans la liste déroulante
3. Choisir la période souhaitée
4. Cliquer sur "📊 Générer le rapport"
5. Consulter les statistiques et l'historique
6. Exporter en PDF si nécessaire

## Données de démonstration

Le module inclut 3 clients de démonstration:
- **Jean Tremblay** - Aventures Nordiques Inc. (Montréal)
- **Sophie Gagnon** - Plein Air Québec (Québec)
- **Marc Leblanc** - Client individuel (Laval)

## Améliorations futures

- [ ] Export des rapports en PDF
- [ ] Import/Export de clients en CSV
- [ ] Envoi d'emails directement depuis le CRM
- [ ] Rappels automatiques pour le suivi client
- [ ] Segmentation des clients (VIP, régulier, nouveau)
- [ ] Graphiques et visualisations avancées
- [ ] Intégration avec un système de messagerie
- [ ] Historique des modifications
- [ ] Permissions et rôles utilisateurs

## Support

Pour toute question ou suggestion concernant le module CRM, contactez l'équipe de développement.

---

© 2024 Nordik Adventures PGI - Module CRM v1.0
