using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour gérer les utilisateurs
    /// </summary>
    public static class UserService
    {
        private static List<User> _users = new();

        static UserService()
        {
            LoadSampleUsers();
        }

        /// <summary>
        /// Obtient tous les utilisateurs
        /// </summary>
        public static List<User> GetAllUsers()
        {
            try
            {
                ServiceLogger.LogInfo("UserService", "GetAllUsers", $"Récupération de {_users.Count} utilisateurs");
                return _users.ToList();
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("UserService", "GetAllUsers", "Erreur lors de la récupération des utilisateurs", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la récupération des utilisateurs", ex);
            }
        }

        /// <summary>
        /// Trouve un utilisateur par son ID
        /// </summary>
        public static User? GetUserById(string userId)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(userId, nameof(userId));

                var user = _users.FirstOrDefault(u => u.UserId.Equals(userId, StringComparison.OrdinalIgnoreCase));
                if (user == null)
                {
                    ServiceLogger.LogWarning("UserService", "GetUserById", $"Utilisateur non trouvé: {userId}");
                }
                else
                {
                    ServiceLogger.LogInfo("UserService", "GetUserById", $"Utilisateur trouvé: {userId}");
                }

                return user;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("UserService", "GetUserById", $"Erreur lors de la recherche de l'utilisateur {userId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la recherche de l'utilisateur {userId}", ex);
            }
        }

        /// <summary>
        /// Trouve un utilisateur par son nom d'utilisateur
        /// </summary>
        public static User? GetUserByUsername(string username)
        {
            try
            {
                ValidationHelper.ValidateNotNullOrWhiteSpace(username, nameof(username));

                var user = _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
                if (user == null)
                {
                    ServiceLogger.LogWarning("UserService", "GetUserByUsername", $"Utilisateur non trouvé avec le nom: {username}");
                }
                else
                {
                    ServiceLogger.LogInfo("UserService", "GetUserByUsername", $"Utilisateur trouvé: {username}");
                }

                return user;
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("UserService", "GetUserByUsername", $"Erreur lors de la recherche de l'utilisateur {username}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    $"Erreur lors de la recherche de l'utilisateur {username}", ex);
            }
        }

        /// <summary>
        /// Crée un nouveau utilisateur
        /// </summary>
        public static void CreateUser(User user)
        {
            try
            {
                ValidationHelper.ValidateNotNull(user, nameof(user));
                ValidateUserData(user);

                // Vérifier que le nom d'utilisateur n'existe pas déjà
                if (_users.Any(u => u.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.DUPLICATE_KEY, 
                        $"Un utilisateur avec le nom '{user.Username}' existe déjà.");
                }

                // Générer un ID automatique si nécessaire
                if (string.IsNullOrEmpty(user.UserId))
                {
                    user.UserId = GenerateNextUserId();
                }

                // Hasher le mot de passe
                user.PasswordHash = HashPassword(user.PasswordHash);
                user.CreatedDate = DateTime.Now;
                user.LastLoginDate = null;

                _users.Add(user);
                
                ServiceLogger.LogCritical("UserService", "CreateUser", 
                    $"Utilisateur créé: {user.Username} ({user.Role})");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("UserService", "CreateUser", "Erreur lors de la création de l'utilisateur", ex);
                throw new ServiceException(ServiceException.ErrorCodes.DATA_INTEGRITY_ERROR, 
                    "Erreur lors de la création de l'utilisateur", ex);
            }
        }

        /// <summary>
        /// Met à jour un utilisateur existant
        /// </summary>
        public static void UpdateUser(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var existingUser = GetUserById(user.UserId);
            if (existingUser == null)
                throw new InvalidOperationException($"Aucun utilisateur trouvé avec l'ID '{user.UserId}'.");

            // Vérifier si le nom d'utilisateur est déjà utilisé par un autre utilisateur
            var userWithSameUsername = _users.FirstOrDefault(u => 
                u.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase) && 
                !u.UserId.Equals(user.UserId, StringComparison.OrdinalIgnoreCase));
            
            if (userWithSameUsername != null)
                throw new InvalidOperationException($"Le nom d'utilisateur '{user.Username}' est déjà utilisé par un autre utilisateur.");

            // Mettre à jour les propriétés
            existingUser.Username = user.Username;
            existingUser.Email = user.Email;
            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Role = user.Role;
            existingUser.Department = user.Department;
            existingUser.Phone = user.Phone;
            existingUser.IsActive = user.IsActive;
            
            // Ne pas écraser le mot de passe si il n'est pas fourni
            if (!string.IsNullOrEmpty(user.PasswordHash))
            {
                existingUser.PasswordHash = user.PasswordHash;
            }
        }

        /// <summary>
        /// Supprime un utilisateur
        /// </summary>
        public static void DeleteUser(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentException("L'ID utilisateur ne peut pas être vide.", nameof(userId));

            var user = GetUserById(userId);
            if (user == null)
                throw new InvalidOperationException($"Aucun utilisateur trouvé avec l'ID '{userId}'.");

            _users.Remove(user);
        }

        /// <summary>
        /// Authentifie un utilisateur avec nom d'utilisateur et mot de passe
        /// </summary>
        public static User? AuthenticateUser(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return null;

            var user = GetUserByUsername(username);
            if (user == null || !user.IsActive)
                return null;

            // Vérifier le mot de passe
            var hashedPassword = HashPassword(password);
            if (user.PasswordHash.Equals(hashedPassword, StringComparison.Ordinal))
            {
                UpdateLastLogin(user.UserId);
                return user;
            }

            return null;
        }

        /// <summary>
        /// Met à jour la date de dernière connexion d'un utilisateur
        /// </summary>
        public static void UpdateLastLogin(string userId)
        {
            var user = GetUserById(userId);
            if (user != null)
            {
                user.LastLoginDate = DateTime.Now;
            }
        }

        /// <summary>
        /// Hache un mot de passe en utilisant SHA256
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Le mot de passe ne peut pas être vide.", nameof(password));

            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        /// <summary>
        /// Valide les données d'un utilisateur avec gestion d'erreurs améliorée
        /// </summary>
        private static void ValidateUserData(User user)
        {
            try
            {
                // Validation du nom d'utilisateur
                ValidationHelper.ValidateNotNullOrWhiteSpace(user.Username, nameof(user.Username));

                // Validation de l'email
                ValidationHelper.ValidateNotNullOrWhiteSpace(user.Email, nameof(user.Email));
                ValidationHelper.ValidateEmail(user.Email, nameof(user.Email));

                // Validation du prénom et nom
                ValidationHelper.ValidateNotNullOrWhiteSpace(user.FirstName, nameof(user.FirstName));
                ValidationHelper.ValidateNotNullOrWhiteSpace(user.LastName, nameof(user.LastName));

                // Validation du rôle
                ValidationHelper.ValidateNotNullOrWhiteSpace(user.Role, nameof(user.Role));
                var validRoles = new[] { "Administrateur", "Gestionnaire", "Employé", "Comptable", "Marketing" };
                if (!validRoles.Contains(user.Role))
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                        $"Le rôle '{user.Role}' n'est pas valide. Rôles valides: {string.Join(", ", validRoles)}");
                }

                // Validation du département
                ValidationHelper.ValidateNotNullOrWhiteSpace(user.Department, nameof(user.Department));

                // Validation du téléphone si fourni
                if (!string.IsNullOrEmpty(user.Phone))
                {
                    ValidationHelper.ValidatePhoneNumber(user.Phone, nameof(user.Phone));
                }

                // Validation du mot de passe
                ValidationHelper.ValidateNotNullOrWhiteSpace(user.PasswordHash, "Mot de passe");
                if (user.PasswordHash.Length < 6)
                {
                    throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                        "Le mot de passe doit contenir au moins 6 caractères.");
                }

                ServiceLogger.LogInfo("UserService", "ValidateUserData", 
                    $"Validation réussie pour l'utilisateur {user.Username} - Rôle: {user.Role}");
            }
            catch (ServiceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("UserService", "ValidateUserData", "Erreur lors de la validation de l'utilisateur", ex);
                throw new ServiceException(ServiceException.ErrorCodes.VALIDATION_ERROR, 
                    "Erreur lors de la validation des données de l'utilisateur", ex);
            }
        }

        /// <summary>
        /// Génère un ID utilisateur unique
        /// </summary>
        private static string GenerateNextUserId()
        {
            int nextId = 1;
            if (_users.Any())
            {
                var maxId = _users
                    .Where(u => u.UserId.StartsWith("USER-"))
                    .Select(u => u.UserId.Substring(5))
                    .Where(id => int.TryParse(id, out _))
                    .Select(int.Parse)
                    .DefaultIfEmpty(0)
                    .Max();
                nextId = maxId + 1;
            }
            return $"USER-{nextId:D3}";
        }

        /// <summary>
        /// Charge des utilisateurs d'exemple avec différents rôles
        /// </summary>
        private static void LoadSampleUsers()
        {
            _users = new List<User>
            {
                new User
                {
                    UserId = "USER-001",
                    Username = "admin",
                    Email = "admin@nordikadventure.ca",
                    PasswordHash = HashPassword("admin123"),
                    FirstName = "Administrateur",
                    LastName = "Système",
                    Role = "Administrateur",
                    Department = "IT",
                    Phone = "(418) 555-0001",
                    IsActive = true,
                    CreatedDate = DateTime.Now.AddMonths(-6),
                    LastLoginDate = DateTime.Now.AddDays(-1)
                },
                new User
                {
                    UserId = "USER-002",
                    Username = "manager",
                    Email = "manager@nordikadventure.ca",
                    PasswordHash = HashPassword("manager123"),
                    FirstName = "Marie",
                    LastName = "Gestion",
                    Role = "Gestionnaire",
                    Department = "Ventes",
                    Phone = "(418) 555-0002",
                    IsActive = true,
                    CreatedDate = DateTime.Now.AddMonths(-4),
                    LastLoginDate = DateTime.Now.AddHours(-3)
                },
                new User
                {
                    UserId = "USER-003",
                    Username = "vendeur1",
                    Email = "jean.vendeur@nordikadventure.ca",
                    PasswordHash = HashPassword("vendeur123"),
                    FirstName = "Jean",
                    LastName = "Vendeur",
                    Role = "Employé",
                    Department = "Ventes",
                    Phone = "(418) 555-0003",
                    IsActive = true,
                    CreatedDate = DateTime.Now.AddMonths(-3),
                    LastLoginDate = DateTime.Now.AddDays(-2)
                },
                new User
                {
                    UserId = "USER-004",
                    Username = "comptable",
                    Email = "sophie.comptable@nordikadventure.ca",
                    PasswordHash = HashPassword("comptable123"),
                    FirstName = "Sophie",
                    LastName = "Comptable",
                    Role = "Comptable",
                    Department = "Finance",
                    Phone = "(418) 555-0004",
                    IsActive = true,
                    CreatedDate = DateTime.Now.AddMonths(-2),
                    LastLoginDate = DateTime.Now.AddHours(-5)
                },
                new User
                {
                    UserId = "USER-005",
                    Username = "marketing",
                    Email = "pierre.marketing@nordikadventure.ca",
                    PasswordHash = HashPassword("marketing123"),
                    FirstName = "Pierre",
                    LastName = "Marketing",
                    Role = "Marketing",
                    Department = "Marketing",
                    Phone = "(418) 555-0005",
                    IsActive = true,
                    CreatedDate = DateTime.Now.AddMonths(-1),
                    LastLoginDate = DateTime.Now.AddDays(-1)
                },
                new User
                {
                    UserId = "USER-006",
                    Username = "employe.inactif",
                    Email = "ancien@nordikadventure.ca",
                    PasswordHash = HashPassword("ancien123"),
                    FirstName = "Ancien",
                    LastName = "Employé",
                    Role = "Employé",
                    Department = "Ventes",
                    Phone = "(418) 555-0006",
                    IsActive = false,
                    CreatedDate = DateTime.Now.AddMonths(-8),
                    LastLoginDate = DateTime.Now.AddMonths(-2)
                }
            };
        }
    }
}