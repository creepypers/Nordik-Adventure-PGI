# Système d'Authentification - Nordik Adventures PGI

## Vue d'ensemble

Le système d'authentification de Nordik Adventures PGI permet de gérer les utilisateurs, leurs rôles et leurs permissions d'accès aux différents modules de l'application.

## Fonctionnalités

### 1. Page de Connexion (LoginWindow)

**Design:**
- Interface moderne en 2 panneaux
- Panneau gauche: Branding avec logo et description
- Panneau droit: Formulaire de connexion
- Fenêtre sans bordure avec coins arrondis
- Ombre portée élégante

**Fonctionnalités:**
- ✅ Connexion avec nom d'utilisateur et mot de passe
- ✅ Option "Se souvenir de moi"
- ✅ Lien "Mot de passe oublié"
- ✅ Lien vers la page d'inscription
- ✅ Validation des champs
- ✅ Bouton de fermeture

**Utilisation:**
1. Entrez votre nom d'utilisateur
2. Entrez votre mot de passe
3. Cliquez sur "Se connecter"

**Pour la démo:** N'importe quel login/mot de passe fonctionne

---

### 2. Page d'Inscription (RegisterWindow)

**Design:**
- Interface similaire à la page de connexion
- Panneau gauche: Avantages du système
- Panneau droit: Formulaire d'inscription complet
- ScrollViewer pour les formulaires longs

**Champs du formulaire:**
- **Informations personnelles:**
  - Prénom *
  - Nom *
  - Nom d'utilisateur *
  - Email *
  - Téléphone

- **Informations professionnelles:**
  - Rôle * (Administrateur, Gestionnaire, Employé)
  - Département (Ventes, Stocks, Finance, CRM, Administration)

- **Sécurité:**
  - Mot de passe *
  - Confirmation du mot de passe *
  - Acceptation des conditions d'utilisation *

**Validation:**
- ✅ Tous les champs obligatoires doivent être remplis
- ✅ Les mots de passe doivent correspondre
- ✅ Les conditions doivent être acceptées

---

### 3. Gestion des Utilisateurs (UsersManagementPage)

**Interface avec 3 onglets:**

#### 📋 Onglet 1: Liste des Utilisateurs

**Statistiques (4 BlobCards):**
- 👥 Total Utilisateurs
- ✅ Utilisateurs Actifs
- 🔒 Administrateurs
- 📅 Nouveaux (30 derniers jours)

**Fonctionnalités:**
- ✅ Liste complète des utilisateurs
- ✅ Recherche par nom, email, rôle
- ✅ Bouton "Nouvel utilisateur"
- ✅ Actions: Modifier, Supprimer
- ✅ Affichage du statut (Actif/Inactif)

**Colonnes du tableau:**
- ID
- Nom d'utilisateur
- Nom complet
- Email
- Rôle
- Département
- Statut
- Actions

#### 🔐 Onglet 2: Rôles et Permissions

**3 rôles prédéfinis:**

1. **🔒 Administrateur** (Accès complet)
   - ✅ Gestion des stocks
   - ✅ Gestion financière
   - ✅ Gestion CRM
   - ✅ Gestion utilisateurs
   - ✅ Paramètres système

2. **👔 Gestionnaire** (Accès étendu)
   - ✅ Gestion des stocks
   - ✅ Gestion financière
   - ✅ Gestion CRM
   - ❌ Gestion utilisateurs
   - ❌ Paramètres système

3. **👤 Employé** (Accès limité)
   - ✅ Gestion des stocks
   - ❌ Gestion financière
   - ✅ Gestion CRM
   - ❌ Gestion utilisateurs
   - ❌ Paramètres système

#### 📊 Onglet 3: Activité

**Journal d'activité:**
- Date/Heure de l'action
- Utilisateur
- Action effectuée
- Module concerné
- Détails de l'action

---

### 4. Fenêtre d'Ajout d'Interaction (Améliorée)

**Design professionnel:**
- Fond dégradé
- Carte blanche avec ombre
- Icônes pour chaque champ
- Layout amélioré

**Champs:**
- 📅 Date et heure *
- 🏷️ Type d'interaction * (avec icônes)
  - 📞 Appel
  - 📧 Courriel
  - 🤝 Rencontre
  - 💰 Vente
  - 💳 Paiement
  - 📋 Suivi
  - 📝 Autre
- 📌 Sujet *
- 📄 Description * (zone de texte multiligne)
- 📎 Document associé (optionnel)
- 👤 Créé par

**Améliorations:**
- Fenêtre agrandie (700x650px)
- Meilleurs espacements
- Styles Nordik appliqués
- Note "* Champs obligatoires"
- Bouton "💾 Enregistrer" avec icône

---

## Modèle de Données

### User (Models/User.cs)

```csharp
public class User
{
    public string UserId { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string FullName { get; } // Calculé
    public string Role { get; set; }
    public string Department { get; set; }
    public string Phone { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? LastLoginDate { get; set; }
}
```

---

## Configuration

### Page de démarrage

Le fichier `App.xaml` est configuré pour ouvrir la page de connexion au démarrage:

```xml
StartupUri="Views/LoginWindow.xaml"
```

### Données de démonstration

3 utilisateurs de test sont créés dans `UsersManagementPage`:

1. **Jean Tremblay** (Administrateur)
   - Username: admin
   - Email: jean.tremblay@nordik.com
   - Département: Administration

2. **Sophie Gagnon** (Gestionnaire)
   - Username: sgagnon
   - Email: sophie.gagnon@nordik.com
   - Département: Ventes

3. **Marc Leblanc** (Employé)
   - Username: mleblanc
   - Email: marc.leblanc@nordik.com
   - Département: Stocks

---

## Flux d'utilisation

### Première utilisation

1. **Démarrage de l'application**
   - La page de connexion s'affiche automatiquement

2. **Inscription d'un nouvel utilisateur**
   - Cliquer sur "S'inscrire"
   - Remplir le formulaire
   - Accepter les conditions
   - Créer le compte

3. **Connexion**
   - Entrer les identifiants
   - Se connecter
   - Accéder au menu principal

### Gestion des utilisateurs (Administrateur)

1. **Accéder à la gestion**
   - Menu principal → Paramètres → Utilisateurs
   - Ou via un module dédié

2. **Ajouter un utilisateur**
   - Cliquer sur "➕ Nouvel utilisateur"
   - Remplir le formulaire
   - Assigner un rôle et département

3. **Modifier un utilisateur**
   - Cliquer sur ✏️ dans la liste
   - Modifier les informations
   - Enregistrer

4. **Désactiver un utilisateur**
   - Cliquer sur 🗑️
   - Confirmer la suppression

---

## Sécurité

### Bonnes pratiques implémentées

- ✅ Validation des champs obligatoires
- ✅ Confirmation du mot de passe
- ✅ Acceptation des conditions d'utilisation
- ✅ Gestion des rôles et permissions
- ✅ Journal d'activité

### À implémenter en production

- [ ] Hachage sécurisé des mots de passe (bcrypt, Argon2)
- [ ] Authentification à deux facteurs (2FA)
- [ ] Politique de mot de passe fort
- [ ] Expiration de session
- [ ] Limitation des tentatives de connexion
- [ ] Récupération de mot de passe par email
- [ ] Audit trail complet
- [ ] Chiffrement des données sensibles

---

## Style visuel

Toutes les pages d'authentification utilisent le thème Nordik Adventures:

- **Couleurs:** Palette terre (beige, brun, accent corail)
- **Typographie:** Nordik Font Family
- **Composants:** BlobCards, boutons stylisés, ombres portées
- **Layout:** Moderne, aéré, professionnel
- **Responsive:** Adapté aux différentes tailles d'écran

---

## Intégration avec les modules

Le système d'authentification s'intègre avec:

- **Module Stocks** - Permissions de lecture/écriture
- **Module Finance** - Accès restreint aux gestionnaires
- **Module CRM** - Traçabilité des interactions
- **Tous les modules** - Journal d'activité centralisé

---

## Support

Pour toute question concernant le système d'authentification, consultez la documentation technique ou contactez l'équipe de développement.

---

© 2025 Nordik Adventures PGI - Système d'Authentification v1.0
