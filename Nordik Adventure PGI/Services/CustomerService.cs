using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour gérer les clients
    /// </summary>
    public static class CustomerService
    {
        private static List<Customer> _customers = new();

        static CustomerService()
        {
            LoadSampleCustomers();
        }

        /// <summary>
        /// Obtient tous les clients
        /// </summary>
        public static List<Customer> GetAllCustomers()
        {
            return _customers.ToList();
        }

        /// <summary>
        /// Trouve un client par son ID
        /// </summary>
        public static Customer? GetCustomerById(string customerId)
        {
            return _customers.FirstOrDefault(c => c.CustomerId.Equals(customerId, System.StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Trouve un client par son nom
        /// </summary>
        public static Customer? GetCustomerByName(string name)
        {
            return _customers.FirstOrDefault(c => c.Name.Equals(name, System.StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Ajoute un nouveau client
        /// </summary>
        public static void AddCustomer(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (string.IsNullOrEmpty(customer.CustomerId))
                throw new ArgumentException("L'ID du client est requis.");

            if (_customers.Any(c => c.CustomerId.Equals(customer.CustomerId, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Un client avec l'ID {customer.CustomerId} existe déjà.");

            // Valider les données du client (incluant type et email unique)
            ValidateCustomer(customer);

            _customers.Add(customer);
        }

        /// <summary>
        /// Met à jour un client existant
        /// </summary>
        public static void UpdateCustomer(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            var existingCustomer = GetCustomerById(customer.CustomerId);
            if (existingCustomer == null)
                throw new InvalidOperationException($"Aucun client trouvé avec l'ID {customer.CustomerId}.");

            // Valider les données du client (incluant type et email unique)
            ValidateCustomer(customer);

            var index = _customers.IndexOf(existingCustomer);
            _customers[index] = customer;
        }

        /// <summary>
        /// Supprime un client après vérification des contraintes métier
        /// Exigence 9.6: Protection contre suppression de clients avec ventes
        /// </summary>
        public static async Task<bool> DeleteCustomerAsync(string customerId)
        {
            try
            {
                // Utiliser le nouveau service de contraintes de suppression
                var validationResult = await DeletionConstraintsService.ValidateCustomerDeletionAsync(customerId);
                if (!validationResult.IsValid)
                {
                    var customer = GetCustomerById(customerId);
                    ServiceLogger.LogWarning("CustomerService", "DeleteCustomer", 
                        $"Tentative de suppression refusée pour le client {customer?.Name} - contraintes métier non respectées: {string.Join(", ", validationResult.Errors)}");
                    return false;
                }

                var customerToDelete = GetCustomerById(customerId);
                if (customerToDelete != null)
                {
                    var result = _customers.Remove(customerToDelete);
                    if (result)
                    {
                        ServiceLogger.LogInfo("CustomerService", "DeleteCustomer", 
                            $"Client {customerToDelete.Name} supprimé avec succès");
                    }
                    return result;
                }
                return false;
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("CustomerService", "DeleteCustomer", 
                    $"Erreur lors de la suppression du client {customerId}", ex);
                throw new ServiceException(ServiceException.ErrorCodes.BUSINESS_RULE_VIOLATION, 
                    "Erreur lors de la suppression du client", ex);
            }
        }

        /// <summary>
        /// Supprime un client (version synchrone pour compatibilité)
        /// </summary>
        [Obsolete("Utiliser DeleteCustomerAsync pour une validation complète des contraintes métier")]
        public static void DeleteCustomer(string customerId)
        {
            var customer = GetCustomerById(customerId);
            if (customer == null)
                throw new InvalidOperationException($"Aucun client trouvé avec l'ID {customerId}.");

            _customers.Remove(customer);
        }

        /// <summary>
        /// Met à jour les statistiques d'achat d'un client
        /// </summary>
        public static void UpdateCustomerPurchases(string customerName, decimal amount)
        {
            var customer = GetCustomerByName(customerName);
            if (customer != null)
            {
                customer.TotalPurchases += amount;
                customer.TotalOrders++;
            }
        }

        /// <summary>
        /// Met à jour les statistiques d'un client en recalculant depuis les ventes
        /// </summary>
        public static void RecalculateCustomerStatistics(string customerName)
        {
            var customer = GetCustomerByName(customerName);
            if (customer == null)
                return;

            // Obtenir toutes les ventes du client
            var customerSales = SaleService.GetSalesByCustomer(customerName);
            
            // Recalculer les totaux
            customer.TotalOrders = customerSales.Count;
            customer.TotalPurchases = customerSales.Sum(s => s.Total);
        }

        /// <summary>
        /// Met à jour les statistiques de tous les clients
        /// </summary>
        public static void RecalculateAllCustomerStatistics()
        {
            foreach (var customer in _customers)
            {
                RecalculateCustomerStatistics(customer.Name);
            }
        }

        /// <summary>
        /// Obtient les statistiques détaillées d'un client
        /// </summary>
        public static CustomerStatistics GetCustomerStatistics(string customerName)
        {
            var customer = GetCustomerByName(customerName);
            if (customer == null)
                return new CustomerStatistics();

            var sales = SaleService.GetSalesByCustomer(customerName);
            var payments = PaymentService.GetPaymentsByCustomer(customerName);

            return new CustomerStatistics
            {
                CustomerName = customerName,
                TotalOrders = sales.Count,
                TotalPurchases = sales.Sum(s => s.Total),
                TotalPayments = payments.Where(p => p.Status == "Reçu").Sum(p => p.Amount),
                OutstandingBalance = sales.Sum(s => s.Total) - payments.Where(p => p.Status == "Reçu").Sum(p => p.Amount),
                LastOrderDate = sales.Any() ? sales.Max(s => s.Date) : (DateTime?)null,
                LastPaymentDate = payments.Any() ? payments.Max(p => p.PaymentDate) : (DateTime?)null,
                AverageOrderValue = sales.Any() ? sales.Average(s => s.Total) : 0,
                PaidOrders = sales.Count(s => s.PaymentStatus == "Payé"),
                PendingOrders = sales.Count(s => s.PaymentStatus == "En attente" || s.PaymentStatus == "Partiellement payé")
            };
        }

        /// <summary>
        /// Recherche avancée de clients
        /// </summary>
        public static List<Customer> SearchCustomers(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return GetAllCustomers();

            var term = searchTerm.ToLower();
            return _customers.Where(c => 
                c.Name.ToLower().Contains(term) ||
                c.Company.ToLower().Contains(term) ||
                c.Email.ToLower().Contains(term) ||
                c.Phone.Contains(term) ||
                c.City.ToLower().Contains(term) ||
                c.CustomerId.ToLower().Contains(term))
                .OrderBy(c => c.Name)
                .ToList();
        }

        /// <summary>
        /// Filtre les clients par ville
        /// </summary>
        public static List<Customer> GetCustomersByCity(string city)
        {
            if (string.IsNullOrEmpty(city))
                return new List<Customer>();

            return _customers.Where(c => c.City.Equals(city, StringComparison.OrdinalIgnoreCase))
                            .OrderBy(c => c.Name)
                            .ToList();
        }

        /// <summary>
        /// Filtre les clients par province
        /// </summary>
        public static List<Customer> GetCustomersByProvince(string province)
        {
            if (string.IsNullOrEmpty(province))
                return new List<Customer>();

            return _customers.Where(c => c.Province.Equals(province, StringComparison.OrdinalIgnoreCase))
                            .OrderBy(c => c.Name)
                            .ToList();
        }

        /// <summary>
        /// Obtient les clients avec des commandes en attente
        /// </summary>
        public static List<Customer> GetCustomersWithPendingOrders()
        {
            var customersWithPendingOrders = new List<Customer>();
            
            foreach (var customer in _customers)
            {
                var sales = SaleService.GetSalesByCustomer(customer.Name);
                if (sales.Any(s => s.PaymentStatus == "En attente" || s.PaymentStatus == "Partiellement payé"))
                {
                    customersWithPendingOrders.Add(customer);
                }
            }

            return customersWithPendingOrders.OrderBy(c => c.Name).ToList();
        }

        /// <summary>
        /// Obtient les meilleurs clients par montant d'achat
        /// </summary>
        public static List<Customer> GetTopCustomersByPurchases(int count = 10)
        {
            return _customers.OrderByDescending(c => c.TotalPurchases)
                            .Take(count)
                            .ToList();
        }

        /// <summary>
        /// Obtient les clients par plage de montant d'achat
        /// </summary>
        public static List<Customer> GetCustomersByPurchaseRange(decimal minAmount, decimal maxAmount)
        {
            return _customers.Where(c => c.TotalPurchases >= minAmount && c.TotalPurchases <= maxAmount)
                            .OrderByDescending(c => c.TotalPurchases)
                            .ToList();
        }

        /// <summary>
        /// Obtient les clients créés dans une plage de dates
        /// </summary>
        public static List<Customer> GetCustomersByDateRange(DateTime startDate, DateTime endDate)
        {
            return _customers.Where(c => c.CreatedDate.Date >= startDate.Date && c.CreatedDate.Date <= endDate.Date)
                            .OrderByDescending(c => c.CreatedDate)
                            .ToList();
        }

        /// <summary>
        /// Obtient les clients actifs (avec au moins une commande dans les X jours)
        /// </summary>
        public static List<Customer> GetActiveCustomers(int days = 90)
        {
            var cutoffDate = DateTime.Now.AddDays(-days);
            var activeCustomers = new List<Customer>();

            foreach (var customer in _customers)
            {
                var recentSales = SaleService.GetSalesByCustomer(customer.Name)
                                           .Where(s => s.Date >= cutoffDate);
                if (recentSales.Any())
                {
                    activeCustomers.Add(customer);
                }
            }

            return activeCustomers.OrderBy(c => c.Name).ToList();
        }

        /// <summary>
        /// Obtient les clients inactifs (sans commande dans les X jours)
        /// </summary>
        public static List<Customer> GetInactiveCustomers(int days = 90)
        {
            var cutoffDate = DateTime.Now.AddDays(-days);
            var inactiveCustomers = new List<Customer>();

            foreach (var customer in _customers)
            {
                var recentSales = SaleService.GetSalesByCustomer(customer.Name)
                                           .Where(s => s.Date >= cutoffDate);
                if (!recentSales.Any())
                {
                    inactiveCustomers.Add(customer);
                }
            }

            return inactiveCustomers.OrderBy(c => c.Name).ToList();
        }

        /// <summary>
        /// Obtient l'historique complet d'un client (ventes, factures, paiements)
        /// </summary>
        public static CustomerHistory GetCustomerHistory(string customerName)
        {
            var customer = GetCustomerByName(customerName);
            if (customer == null)
                return new CustomerHistory();

            var sales = SaleService.GetSalesByCustomer(customerName);
            var payments = PaymentService.GetPaymentsByCustomer(customerName);
            
            // Obtenir les interactions par ID client
            var interactions = new List<CustomerInteraction>();
            if (!string.IsNullOrEmpty(customer.CustomerId))
            {
                interactions = InteractionService.GetInteractionsByCustomer(customer.CustomerId);
            }

            return new CustomerHistory
            {
                Customer = customer,
                Sales = sales,
                Payments = payments,
                Interactions = interactions,
                Statistics = GetCustomerStatistics(customerName)
            };
        }

        /// <summary>
        /// Valide les données d'un client
        /// </summary>
        public static void ValidateCustomer(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (string.IsNullOrEmpty(customer.Name))
                throw new ArgumentException("Le nom du client est requis.");

            if (string.IsNullOrEmpty(customer.Email))
                throw new ArgumentException("L'email du client est requis.");

            if (!IsValidEmail(customer.Email))
                throw new ArgumentException("L'email du client n'est pas valide.");

            if (string.IsNullOrEmpty(customer.Phone))
                throw new ArgumentException("Le téléphone du client est requis.");

            // Validation du type de client (Exigence 5.2)
            ValidateCustomerType(customer.Type);

            // Validation de l'unicité de l'email (Exigence 5.1)
            ValidateUniqueEmail(customer.Email, customer.CustomerId);
        }

        /// <summary>
        /// Valide le type de client (Particulier/Entreprise)
        /// Exigence 5.2: Le système DOIT exiger : nom, courriel, téléphone, type de client
        /// </summary>
        public static void ValidateCustomerType(CustomerType customerType)
        {
            if (!Enum.IsDefined(typeof(CustomerType), customerType))
            {
                throw new ArgumentException($"Type de client invalide: {customerType}. Les types valides sont: {string.Join(", ", Enum.GetNames(typeof(CustomerType)))}");
            }
        }

        /// <summary>
        /// Valide l'unicité de l'email client
        /// Exigence 5.1: Le système DOIT s'assurer qu'il a un identifiant unique et une adresse courriel valide
        /// </summary>
        public static void ValidateUniqueEmail(string email, string? excludeCustomerId = null)
        {
            if (string.IsNullOrEmpty(email))
                return;

            var existingCustomer = _customers.FirstOrDefault(c => 
                c.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && 
                (excludeCustomerId == null || !c.CustomerId.Equals(excludeCustomerId, StringComparison.OrdinalIgnoreCase)));

            if (existingCustomer != null)
            {
                throw new InvalidOperationException($"Un client avec l'email {email} existe déjà (ID: {existingCustomer.CustomerId}).");
            }
        }

        /// <summary>
        /// Vérifie si un client peut passer une commande selon son statut
        /// Exigence 5.4: QUAND un client inactif tente de passer commande ALORS le système DOIT refuser la commande
        /// Exigence 5.5: QUAND un prospect tente de passer commande ALORS le système DOIT refuser tant qu'il n'est pas converti en client actif
        /// </summary>
        public static bool CanCreateOrder(string customerId)
        {
            var customer = GetCustomerById(customerId);
            if (customer == null)
                return false;

            // Les clients inactifs et prospects ne peuvent pas passer de commandes
            return customer.Status != CustomerStatus.Inactif && customer.Status != CustomerStatus.Prospect;
        }

        /// <summary>
        /// Traite la première commande d'un prospect et le convertit en client actif
        /// Exigence 6.1: QUAND un prospect passe sa première commande ALORS le système DOIT automatiquement changer son statut de Prospect à Actif
        /// </summary>
        public static void ProcessFirstOrder(string customerId)
        {
            var customer = GetCustomerById(customerId);
            if (customer == null)
                throw new InvalidOperationException($"Client non trouvé avec l'ID {customerId}.");

            if (customer.Status == CustomerStatus.Prospect)
            {
                UpdateCustomerStatus(customerId, CustomerStatus.Actif);
                
                // Enregistrer une interaction système pour tracer le changement
                var interaction = new CustomerInteraction
                {
                    InteractionId = Guid.NewGuid().ToString(),
                    CustomerId = customerId,
                    Date = DateTime.Now,
                    Type = "Système",
                    Subject = "Conversion automatique Prospect → Actif",
                    Description = "Statut automatiquement changé suite à la première commande",
                    CreatedBy = "Système",
                    IsSystemGenerated = true
                };
                
                InteractionService.CreateInteraction(interaction);
                customer.Interactions.Add(interaction);
            }
        }

        /// <summary>
        /// Met à jour le statut d'un client
        /// </summary>
        public static void UpdateCustomerStatus(string customerId, CustomerStatus newStatus)
        {
            var customer = GetCustomerById(customerId);
            if (customer == null)
                throw new InvalidOperationException($"Client non trouvé avec l'ID {customerId}.");

            var oldStatus = customer.Status;
            customer.Status = newStatus;
            customer.LastActivityDate = DateTime.Now;

            // Log du changement de statut
            Console.WriteLine($"Statut du client {customer.Name} changé de {oldStatus} à {newStatus}");
        }

        /// <summary>
        /// Vérifie et met à jour automatiquement le statut de fidélité d'un client
        /// Exigence 6.2: QUAND un client atteint plus de 5 commandes OU 3000$ de ventes cumulées ALORS le système DOIT automatiquement changer son statut à Fidèle
        /// </summary>
        public static void CheckLoyaltyStatus(string customerId)
        {
            var customer = GetCustomerById(customerId);
            if (customer == null)
                return;

            // Recalculer les statistiques du client
            RecalculateCustomerStatistics(customer.Name);

            // Vérifier les critères de fidélité
            if (customer.Status != CustomerStatus.Fidèle && 
                (customer.TotalOrders > 5 || customer.TotalPurchases >= 3000m))
            {
                UpdateCustomerStatus(customerId, CustomerStatus.Fidèle);
                
                // Enregistrer une interaction système pour tracer le changement
                var interaction = new CustomerInteraction
                {
                    InteractionId = Guid.NewGuid().ToString(),
                    CustomerId = customerId,
                    Date = DateTime.Now,
                    Type = "Système",
                    Subject = "Promotion automatique vers statut Fidèle",
                    Description = $"Statut automatiquement changé - {customer.TotalOrders} commandes, {customer.TotalPurchases:C} de ventes cumulées",
                    CreatedBy = "Système",
                    IsSystemGenerated = true
                };
                
                InteractionService.CreateInteraction(interaction);
                customer.Interactions.Add(interaction);
            }
        }

        /// <summary>
        /// Vérifie et met à jour automatiquement le statut d'inactivité des clients
        /// Exigence 6.3: QUAND un client n'a aucune activité pendant 12 mois ALORS le système DOIT automatiquement changer son statut à Inactif
        /// </summary>
        public static void CheckInactivityStatus()
        {
            var cutoffDate = DateTime.Now.AddMonths(-12);
            
            foreach (var customer in _customers.Where(c => c.Status == CustomerStatus.Actif || c.Status == CustomerStatus.Fidèle))
            {
                // Vérifier la dernière activité (vente)
                var recentSales = SaleService.GetSalesByCustomer(customer.Name)
                                           .Where(s => s.Date >= cutoffDate);
                
                if (!recentSales.Any())
                {
                    UpdateCustomerStatus(customer.CustomerId, CustomerStatus.Inactif);
                    
                    // Enregistrer une interaction système pour tracer le changement
                    var interaction = new CustomerInteraction
                    {
                        InteractionId = Guid.NewGuid().ToString(),
                        CustomerId = customer.CustomerId,
                        Date = DateTime.Now,
                        Type = "Système",
                        Subject = "Changement automatique vers statut Inactif",
                        Description = "Statut automatiquement changé - aucune activité depuis 12 mois",
                        CreatedBy = "Système",
                        IsSystemGenerated = true
                    };
                    
                    InteractionService.CreateInteraction(interaction);
                    customer.Interactions.Add(interaction);
                }
            }
        }

        /// <summary>
        /// Met à jour les statistiques d'un client après une vente et vérifie les changements de statut automatiques
        /// </summary>
        public static void UpdateCustomerAfterSale(string customerName, decimal saleAmount)
        {
            var customer = GetCustomerByName(customerName);
            if (customer == null)
                return;

            // Traiter la première commande si c'est un prospect
            if (customer.Status == CustomerStatus.Prospect)
            {
                ProcessFirstOrder(customer.CustomerId);
            }

            // Mettre à jour les statistiques
            UpdateCustomerPurchases(customerName, saleAmount);
            
            // Vérifier le statut de fidélité
            CheckLoyaltyStatus(customer.CustomerId);
            
            // Mettre à jour la date de dernière activité
            customer.LastActivityDate = DateTime.Now;
        }

        /// <summary>
        /// Obtient les clients par statut
        /// </summary>
        public static List<Customer> GetCustomersByStatus(CustomerStatus status)
        {
            return _customers.Where(c => c.Status == status)
                            .OrderBy(c => c.Name)
                            .ToList();
        }

        /// <summary>
        /// Obtient les clients par type
        /// </summary>
        public static List<Customer> GetCustomersByType(CustomerType type)
        {
            return _customers.Where(c => c.Type == type)
                            .OrderBy(c => c.Name)
                            .ToList();
        }

        /// <summary>
        /// Obtient les statistiques de répartition des clients par statut
        /// </summary>
        public static Dictionary<CustomerStatus, int> GetCustomerStatusDistribution()
        {
            return _customers.GroupBy(c => c.Status)
                            .ToDictionary(g => g.Key, g => g.Count());
        }

        /// <summary>
        /// Obtient les statistiques de répartition des clients par type
        /// </summary>
        public static Dictionary<CustomerType, int> GetCustomerTypeDistribution()
        {
            return _customers.GroupBy(c => c.Type)
                            .ToDictionary(g => g.Key, g => g.Count());
        }

        /// <summary>
        /// Méthode pour forcer la recalculation des statistiques d'un client spécifique
        /// </summary>
        public static void ForceRecalculateCustomerStatistics(string customerName)
        {
            RecalculateCustomerStatistics(customerName);
        }

        /// <summary>
        /// Synchronise les statistiques d'un client avec les données réelles
        /// </summary>
        public static void SynchronizeCustomerData(string customerName)
        {
            RecalculateCustomerStatistics(customerName);
        }

        /// <summary>
        /// Valide un format d'email
        /// </summary>
        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Charge des clients d'exemple
        /// </summary>
        private static void LoadSampleCustomers()
        {
            _customers = new List<Customer>
            {
                new Customer
                {
                    CustomerId = "CUST-001",
                    Name = "Jean Tremblay",
                    Company = "Aventures Nordiques Inc.",
                    Email = "jean.tremblay@aventuresnordiques.ca",
                    Phone = "(418) 555-0123",
                    Address = "123 Rue des Érables",
                    City = "Québec",
                    Province = "QC",
                    PostalCode = "G1R 2S3",
                    TotalPurchases = 1140.00m,
                    TotalOrders = 2,
                    Type = CustomerType.Entreprise, // A une compagnie
                    Status = CustomerStatus.Actif, // A des commandes
                    LastActivityDate = DateTime.Now.AddDays(-5)
                },
                new Customer
                {
                    CustomerId = "CUST-002",
                    Name = "Marie Dubois",
                    Company = "Expéditions Boréales",
                    Email = "marie.dubois@expeditionsboréales.com",
                    Phone = "(514) 555-0456",
                    Address = "456 Avenue du Mont-Royal",
                    City = "Montréal",
                    Province = "QC",
                    PostalCode = "H2T 1N6",
                    TotalPurchases = 207.00m,
                    TotalOrders = 1,
                    Type = CustomerType.Entreprise, // A une compagnie
                    Status = CustomerStatus.Actif, // A des commandes
                    LastActivityDate = DateTime.Now.AddDays(-3)
                },
                new Customer
                {
                    CustomerId = "CUST-003",
                    Name = "Pierre Gagnon",
                    Company = "",
                    Email = "pierre.gagnon@email.com",
                    Phone = "(819) 555-0789",
                    Address = "789 Chemin du Lac",
                    City = "Gatineau",
                    Province = "QC",
                    PostalCode = "J8T 3K9",
                    TotalPurchases = 0.00m,
                    TotalOrders = 0,
                    Type = CustomerType.Particulier, // Pas de compagnie
                    Status = CustomerStatus.Prospect, // Pas encore de commandes
                    LastActivityDate = DateTime.Now.AddDays(-30)
                },
                new Customer
                {
                    CustomerId = "CUST-004",
                    Name = "Sophie Lavoie",
                    Company = "Club de Plein Air Saguenay",
                    Email = "sophie.lavoie@cpasaguenay.org",
                    Phone = "(418) 555-0321",
                    Address = "321 Boulevard du Royaume",
                    City = "Saguenay",
                    Province = "QC",
                    PostalCode = "G7H 5A1",
                    TotalPurchases = 0.00m,
                    TotalOrders = 0,
                    Type = CustomerType.Entreprise, // A une compagnie
                    Status = CustomerStatus.Prospect, // Pas encore de commandes
                    LastActivityDate = DateTime.Now.AddDays(-15)
                },
                new Customer
                {
                    CustomerId = "CUST-005",
                    Name = "Marc Bouchard",
                    Company = "Équipements de Montagne Charlevoix",
                    Email = "marc.bouchard@emcharlevoix.ca",
                    Phone = "(418) 555-0654",
                    Address = "654 Rue Principale",
                    City = "Baie-Saint-Paul",
                    Province = "QC",
                    PostalCode = "G3Z 1G5",
                    TotalPurchases = 0.00m,
                    TotalOrders = 0,
                    Type = CustomerType.Entreprise, // A une compagnie
                    Status = CustomerStatus.Prospect, // Pas encore de commandes
                    LastActivityDate = DateTime.Now.AddDays(-7)
                },
                new Customer
                {
                    CustomerId = "CUST-006",
                    Name = "Isabelle Roy",
                    Company = "",
                    Email = "isabelle.roy@gmail.com",
                    Phone = "(450) 555-0987",
                    Address = "987 Rue des Pins",
                    City = "Sherbrooke",
                    Province = "QC",
                    PostalCode = "J1H 2R4",
                    TotalPurchases = 0.00m,
                    TotalOrders = 0,
                    Type = CustomerType.Particulier, // Pas de compagnie
                    Status = CustomerStatus.Inactif, // Client inactif pour tester
                    LastActivityDate = DateTime.Now.AddMonths(-15) // Plus de 12 mois d'inactivité
                }
            };

            // Charger les interactions existantes depuis l'InteractionService
            LoadInteractionsFromService();
            
            // Ajouter des interactions avec des avis pour tester les alertes
            AddSampleInteractionsWithRatings();

            // Recalculer les statistiques de tous les clients après le chargement
            RecalculateAllCustomerStatistics();
        }

        /// <summary>
        /// Ajoute des interactions d'exemple avec des avis clients
        /// </summary>
        private static void AddSampleInteractionsWithRatings()
        {
            // Jean Tremblay - Avis très faible (1.5/5)
            var customer1 = GetCustomerById("CUST-001");
            if (customer1 != null)
            {
                var interaction1 = new CustomerInteraction
                {
                    InteractionId = "INT-RATING-001",
                    CustomerId = "CUST-001",
                    Date = DateTime.Now.AddDays(-10),
                    Type = "Vente",
                    Subject = "Achat équipement camping",
                    Description = "Client mécontent de la qualité du produit reçu",
                    Rating = 1.5m,
                    CreatedBy = "Marie Dubois"
                };
                
                // Ajouter à l'InteractionService
                InteractionService.CreateInteraction(interaction1);
                
                // Ajouter à la collection du client
                customer1.Interactions.Add(interaction1);
                customer1.UpdateRatingProperties();
            }

            // Marie Dubois - Bon avis (4.2/5)
            var customer2 = GetCustomerById("CUST-002");
            if (customer2 != null)
            {
                var interaction2 = new CustomerInteraction
                {
                    InteractionId = "INT-RATING-002",
                    CustomerId = "CUST-002",
                    Date = DateTime.Now.AddDays(-5),
                    Type = "Vente",
                    Subject = "Achat matériel randonnée",
                    Description = "Cliente très satisfaite du service et des produits",
                    Rating = 4.2m,
                    CreatedBy = "Pierre Martin"
                };
                
                // Ajouter à l'InteractionService
                InteractionService.CreateInteraction(interaction2);
                
                // Ajouter à la collection du client
                customer2.Interactions.Add(interaction2);
                customer2.UpdateRatingProperties();
            }

            // Pierre Gagnon - Avis faible (1.8/5)
            var customer3 = GetCustomerById("CUST-003");
            if (customer3 != null)
            {
                var interaction3 = new CustomerInteraction
                {
                    InteractionId = "INT-RATING-003",
                    CustomerId = "CUST-003",
                    Date = DateTime.Now.AddDays(-3),
                    Type = "Appel",
                    Subject = "Plainte service client",
                    Description = "Client insatisfait du délai de livraison et de la communication",
                    Rating = 1.8m,
                    CreatedBy = "Sophie Lavoie"
                };
                
                // Ajouter à l'InteractionService
                InteractionService.CreateInteraction(interaction3);
                
                // Ajouter à la collection du client
                customer3.Interactions.Add(interaction3);
                customer3.UpdateRatingProperties();
            }

            // Sophie Lavoie - Avis moyen (3.7/5)
            var customer4 = GetCustomerById("CUST-004");
            if (customer4 != null)
            {
                var interaction4 = new CustomerInteraction
                {
                    InteractionId = "INT-RATING-004",
                    CustomerId = "CUST-004",
                    Date = DateTime.Now.AddDays(-7),
                    Type = "Rencontre",
                    Subject = "Consultation équipement groupe",
                    Description = "Rencontre satisfaisante, quelques améliorations possibles",
                    Rating = 3.7m,
                    CreatedBy = "Marc Bouchard"
                };
                
                // Ajouter à l'InteractionService
                InteractionService.CreateInteraction(interaction4);
                
                // Ajouter à la collection du client
                customer4.Interactions.Add(interaction4);
                customer4.UpdateRatingProperties();
            }

            // Marc Bouchard - Excellent avis (4.8/5)
            var customer5 = GetCustomerById("CUST-005");
            if (customer5 != null)
            {
                var interaction5 = new CustomerInteraction
                {
                    InteractionId = "INT-RATING-005",
                    CustomerId = "CUST-005",
                    Date = DateTime.Now.AddDays(-2),
                    Type = "Vente",
                    Subject = "Commande matériel professionnel",
                    Description = "Service exceptionnel, produits de qualité, livraison rapide",
                    Rating = 4.8m,
                    CreatedBy = "Jean Tremblay"
                };
                
                // Ajouter à l'InteractionService
                InteractionService.CreateInteraction(interaction5);
                
                // Ajouter à la collection du client
                customer5.Interactions.Add(interaction5);
                customer5.UpdateRatingProperties();
            }

            // Isabelle Roy - Très mauvais avis (0.5/5)
            var customer6 = GetCustomerById("CUST-006");
            if (customer6 != null)
            {
                var interaction6 = new CustomerInteraction
                {
                    InteractionId = "INT-RATING-006",
                    CustomerId = "CUST-006",
                    Date = DateTime.Now.AddDays(-1),
                    Type = "Courriel",
                    Subject = "Réclamation produit défectueux",
                    Description = "Produit défectueux, service client non réactif, très déçue",
                    Rating = 0.5m,
                    CreatedBy = "Marie Dubois"
                };
                
                // Ajouter à l'InteractionService
                InteractionService.CreateInteraction(interaction6);
                
                // Ajouter à la collection du client
                customer6.Interactions.Add(interaction6);
                customer6.UpdateRatingProperties();
            }
        }

        /// <summary>
        /// Charge les interactions existantes depuis l'InteractionService
        /// </summary>
        private static void LoadInteractionsFromService()
        {
            var allInteractions = InteractionService.GetAllInteractions();
            
            foreach (var interaction in allInteractions)
            {
                var customer = GetCustomerById(interaction.CustomerId);
                if (customer != null)
                {
                    // Ajouter l'interaction si elle n'existe pas déjà
                    if (!customer.Interactions.Any(i => i.InteractionId == interaction.InteractionId))
                    {
                        customer.Interactions.Add(interaction);
                    }
                }
            }
            
            // Mettre à jour les propriétés de rating pour tous les clients
            foreach (var customer in _customers)
            {
                customer.UpdateRatingProperties();
            }
        }

        /// <summary>
        /// Remet à zéro les données de test (pour les tests unitaires)
        /// </summary>
        public static void ResetData()
        {
            _customers.Clear();
            LoadSampleCustomers();
        }
    }
}