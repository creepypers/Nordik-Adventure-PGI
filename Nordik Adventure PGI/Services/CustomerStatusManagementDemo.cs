using System;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Démonstration des fonctionnalités de gestion des statuts clients
    /// </summary>
    public static class CustomerStatusManagementDemo
    {
        /// <summary>
        /// Exécute une démonstration complète de la gestion des statuts clients
        /// </summary>
        public static void RunDemo()
        {
            Console.WriteLine("=== DÉMONSTRATION - GESTION DES STATUTS CLIENTS ===\n");

            // 1. Afficher l'état initial des clients
            DisplayCustomerStatusDistribution();

            // 2. Tester la validation des types de clients
            TestCustomerTypeValidation();

            // 3. Tester la validation d'email unique
            TestUniqueEmailValidation();

            // 4. Tester les permissions de commande selon le statut
            TestOrderPermissions();

            // 5. Tester la conversion automatique Prospect → Actif
            TestProspectToActiveConversion();

            // 6. Tester la promotion automatique vers Fidèle
            TestLoyaltyPromotion();

            // 7. Tester la détection d'inactivité
            TestInactivityDetection();

            // 8. Afficher l'état final
            DisplayFinalStatus();

            Console.WriteLine("\n=== FIN DE LA DÉMONSTRATION ===");
        }

        private static void DisplayCustomerStatusDistribution()
        {
            Console.WriteLine("1. RÉPARTITION INITIALE DES CLIENTS PAR STATUT:");
            var statusDistribution = CustomerService.GetCustomerStatusDistribution();
            foreach (var kvp in statusDistribution)
            {
                Console.WriteLine($"   - {kvp.Key}: {kvp.Value} clients");
            }

            Console.WriteLine("\nRÉPARTITION PAR TYPE:");
            var typeDistribution = CustomerService.GetCustomerTypeDistribution();
            foreach (var kvp in typeDistribution)
            {
                Console.WriteLine($"   - {kvp.Key}: {kvp.Value} clients");
            }
            Console.WriteLine();
        }

        private static void TestCustomerTypeValidation()
        {
            Console.WriteLine("2. TEST DE VALIDATION DES TYPES DE CLIENTS:");
            
            try
            {
                CustomerService.ValidateCustomerType(CustomerType.Particulier);
                Console.WriteLine("   ✓ Validation type Particulier: RÉUSSIE");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ Validation type Particulier: ÉCHEC - {ex.Message}");
            }

            try
            {
                CustomerService.ValidateCustomerType(CustomerType.Entreprise);
                Console.WriteLine("   ✓ Validation type Entreprise: RÉUSSIE");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ Validation type Entreprise: ÉCHEC - {ex.Message}");
            }
            Console.WriteLine();
        }

        private static void TestUniqueEmailValidation()
        {
            Console.WriteLine("3. TEST DE VALIDATION D'EMAIL UNIQUE:");
            
            try
            {
                CustomerService.ValidateUniqueEmail("nouveau@test.com");
                Console.WriteLine("   ✓ Email unique: RÉUSSIE");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ Email unique: ÉCHEC - {ex.Message}");
            }

            try
            {
                var existingCustomer = CustomerService.GetAllCustomers().FirstOrDefault();
                if (existingCustomer != null)
                {
                    CustomerService.ValidateUniqueEmail(existingCustomer.Email);
                    Console.WriteLine("   ✗ Email dupliqué: DEVRAIT ÉCHOUER");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✓ Email dupliqué détecté: {ex.Message}");
            }
            Console.WriteLine();
        }

        private static void TestOrderPermissions()
        {
            Console.WriteLine("4. TEST DES PERMISSIONS DE COMMANDE:");
            
            var activeCustomers = CustomerService.GetCustomersByStatus(CustomerStatus.Actif);
            if (activeCustomers.Any())
            {
                var activeCustomer = activeCustomers.First();
                bool canOrder = CustomerService.CanCreateOrder(activeCustomer.CustomerId);
                Console.WriteLine($"   Client Actif ({activeCustomer.Name}): Peut commander = {canOrder}");
            }

            var prospectCustomers = CustomerService.GetCustomersByStatus(CustomerStatus.Prospect);
            if (prospectCustomers.Any())
            {
                var prospectCustomer = prospectCustomers.First();
                bool canOrder = CustomerService.CanCreateOrder(prospectCustomer.CustomerId);
                Console.WriteLine($"   Client Prospect ({prospectCustomer.Name}): Peut commander = {canOrder}");
            }

            var inactiveCustomers = CustomerService.GetCustomersByStatus(CustomerStatus.Inactif);
            if (inactiveCustomers.Any())
            {
                var inactiveCustomer = inactiveCustomers.First();
                bool canOrder = CustomerService.CanCreateOrder(inactiveCustomer.CustomerId);
                Console.WriteLine($"   Client Inactif ({inactiveCustomer.Name}): Peut commander = {canOrder}");
            }
            Console.WriteLine();
        }

        private static void TestProspectToActiveConversion()
        {
            Console.WriteLine("5. TEST CONVERSION PROSPECT → ACTIF:");
            
            var prospectCustomers = CustomerService.GetCustomersByStatus(CustomerStatus.Prospect);
            if (prospectCustomers.Any())
            {
                var prospect = prospectCustomers.First();
                Console.WriteLine($"   Avant: {prospect.Name} - Statut: {prospect.Status}");
                
                CustomerService.ProcessFirstOrder(prospect.CustomerId);
                
                var updatedCustomer = CustomerService.GetCustomerById(prospect.CustomerId);
                Console.WriteLine($"   Après: {updatedCustomer?.Name} - Statut: {updatedCustomer?.Status}");
                
                // Vérifier qu'une interaction système a été créée
                var systemInteractions = updatedCustomer?.Interactions.Where(i => i.IsSystemGenerated).ToList();
                Console.WriteLine($"   Interactions système créées: {systemInteractions?.Count ?? 0}");
            }
            else
            {
                Console.WriteLine("   Aucun client prospect disponible pour le test");
            }
            Console.WriteLine();
        }

        private static void TestLoyaltyPromotion()
        {
            Console.WriteLine("6. TEST PROMOTION VERS STATUT FIDÈLE:");
            
            // Simuler un client avec beaucoup de commandes
            var activeCustomers = CustomerService.GetCustomersByStatus(CustomerStatus.Actif);
            if (activeCustomers.Any())
            {
                var customer = activeCustomers.First();
                Console.WriteLine($"   Avant: {customer.Name} - Statut: {customer.Status}, Commandes: {customer.TotalOrders}, Achats: {customer.TotalPurchases:C}");
                
                // Simuler plusieurs achats pour atteindre le seuil de fidélité
                for (int i = 0; i < 6; i++)
                {
                    CustomerService.UpdateCustomerPurchases(customer.Name, 600m);
                }
                
                CustomerService.CheckLoyaltyStatus(customer.CustomerId);
                
                var updatedCustomer = CustomerService.GetCustomerById(customer.CustomerId);
                Console.WriteLine($"   Après: {updatedCustomer?.Name} - Statut: {updatedCustomer?.Status}, Commandes: {updatedCustomer?.TotalOrders}, Achats: {updatedCustomer?.TotalPurchases:C}");
            }
            Console.WriteLine();
        }

        private static void TestInactivityDetection()
        {
            Console.WriteLine("7. TEST DÉTECTION D'INACTIVITÉ:");
            
            var beforeInactive = CustomerService.GetCustomersByStatus(CustomerStatus.Inactif).Count;
            Console.WriteLine($"   Clients inactifs avant: {beforeInactive}");
            
            CustomerService.CheckInactivityStatus();
            
            var afterInactive = CustomerService.GetCustomersByStatus(CustomerStatus.Inactif).Count;
            Console.WriteLine($"   Clients inactifs après: {afterInactive}");
            Console.WriteLine();
        }

        private static void DisplayFinalStatus()
        {
            Console.WriteLine("8. RÉPARTITION FINALE DES CLIENTS PAR STATUT:");
            var statusDistribution = CustomerService.GetCustomerStatusDistribution();
            foreach (var kvp in statusDistribution)
            {
                Console.WriteLine($"   - {kvp.Key}: {kvp.Value} clients");
            }

            Console.WriteLine("\nDÉTAIL DES CLIENTS:");
            var allCustomers = CustomerService.GetAllCustomers();
            foreach (var customer in allCustomers.OrderBy(c => c.Name))
            {
                Console.WriteLine($"   - {customer.Name} ({customer.Type}): {customer.Status} - {customer.TotalOrders} commandes, {customer.TotalPurchases:C}");
            }
        }

        /// <summary>
        /// Test spécifique pour la gestion des statuts lors d'une vente
        /// </summary>
        public static void TestSaleStatusIntegration()
        {
            Console.WriteLine("\n=== TEST INTÉGRATION VENTE-STATUT ===");
            
            // Créer un client prospect pour le test
            var testCustomer = new Customer
            {
                CustomerId = "TEST-PROSPECT-001",
                Name = "Client Test Prospect",
                Email = "test.prospect@demo.com",
                Phone = "555-0123",
                Address = "123 Test Street",
                City = "Test City",
                Province = "QC",
                PostalCode = "H1H 1H1",
                Type = CustomerType.Particulier,
                Status = CustomerStatus.Prospect
            };

            try
            {
                CustomerService.AddCustomer(testCustomer);
                Console.WriteLine($"Client créé: {testCustomer.Name} - Statut: {testCustomer.Status}");

                // Simuler une vente via UpdateCustomerAfterSale
                CustomerService.UpdateCustomerAfterSale(testCustomer.Name, 500m);

                var updatedCustomer = CustomerService.GetCustomerById(testCustomer.CustomerId);
                Console.WriteLine($"Après vente: {updatedCustomer?.Name} - Statut: {updatedCustomer?.Status}");

                // Nettoyer
                CustomerService.DeleteCustomer(testCustomer.CustomerId);
                Console.WriteLine("Client de test supprimé");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du test: {ex.Message}");
            }

            Console.WriteLine("=== FIN TEST INTÉGRATION ===\n");
        }
    }
}