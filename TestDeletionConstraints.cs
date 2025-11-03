using System;
using System.Threading.Tasks;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace TestDeletionConstraints
{
    /// <summary>
    /// Programme de test pour valider les contraintes de suppression
    /// Implémente les exigences 1.4, 9.1, 9.6
    /// </summary>
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Test des Contraintes de Suppression ===");
            Console.WriteLine();

            await TestProductDeletionConstraints();
            Console.WriteLine();
            
            await TestCustomerDeletionConstraints();
            Console.WriteLine();
            
            await TestInvoiceDeletionConstraints();
            Console.WriteLine();
            
            await TestReferentialIntegrity();
            Console.WriteLine();

            Console.WriteLine("=== Tests terminés ===");
            Console.ReadKey();
        }

        /// <summary>
        /// Test des contraintes de suppression de produits
        /// Exigence 1.4: Validation avant suppression de produits liés à des factures
        /// </summary>
        static async Task TestProductDeletionConstraints()
        {
            Console.WriteLine("1. Test des contraintes de suppression de produits");
            Console.WriteLine("   Exigence 1.4: Ajouter la validation avant suppression de produits liés à des factures");
            Console.WriteLine();

            // Test 1: Produit avec ventes (ne peut pas être supprimé)
            var productWithSales = "TENT-001";
            var result1 = await DeletionConstraintsService.ValidateProductDeletionAsync(productWithSales);
            
            Console.WriteLine($"   Test 1 - Produit avec ventes ({productWithSales}):");
            Console.WriteLine($"   Peut être supprimé: {result1.IsValid}");
            if (!result1.IsValid)
            {
                foreach (var error in result1.Errors)
                {
                    Console.WriteLine($"   - {error}");
                }
            }
            Console.WriteLine();

            // Test 2: Créer un nouveau produit sans liens
            var newProduct = new Product
            {
                SKU = "TEST-DELETE-001",
                Name = "Produit Test Suppression",
                Category = "Test",
                SalePrice = 100m,
                CostPrice = 50m,
                Quantity = 10,
                Threshold = 5,
                Status = ProductStatus.Actif
            };

            var createResult = await ProductService.CreateProductAsync(newProduct);
            Console.WriteLine($"   Test 2 - Création d'un nouveau produit: {createResult}");

            if (createResult)
            {
                var result2 = await DeletionConstraintsService.ValidateProductDeletionAsync("TEST-DELETE-001");
                Console.WriteLine($"   Nouveau produit peut être supprimé: {result2.IsValid}");

                if (result2.IsValid)
                {
                    var deleteResult = await DeletionConstraintsService.DeleteProductWithConstraintsAsync("TEST-DELETE-001");
                    Console.WriteLine($"   Suppression réussie: {deleteResult}");
                }
            }
        }

        /// <summary>
        /// Test des contraintes de suppression de clients
        /// Exigence 9.6: Protection contre suppression de clients avec ventes
        /// </summary>
        static async Task TestCustomerDeletionConstraints()
        {
            Console.WriteLine("2. Test des contraintes de suppression de clients");
            Console.WriteLine("   Exigence 9.6: Créer la protection contre suppression de clients avec ventes");
            Console.WriteLine();

            // Test 1: Client avec ventes (ne peut pas être supprimé)
            var customerWithSales = "CUST-001"; // Jean Tremblay
            var result1 = await DeletionConstraintsService.ValidateCustomerDeletionAsync(customerWithSales);
            
            Console.WriteLine($"   Test 1 - Client avec ventes ({customerWithSales}):");
            Console.WriteLine($"   Peut être supprimé: {result1.IsValid}");
            if (!result1.IsValid)
            {
                foreach (var error in result1.Errors)
                {
                    Console.WriteLine($"   - {error}");
                }
            }
            Console.WriteLine();

            // Test 2: Créer un nouveau client sans liens
            var newCustomer = new Customer
            {
                CustomerId = "TEST-DELETE-001",
                Name = "Client Test Suppression",
                Email = "test.delete@example.com",
                Phone = "(555) 123-4567",
                Type = CustomerType.Particulier,
                Status = CustomerStatus.Prospect
            };

            try
            {
                CustomerService.AddCustomer(newCustomer);
                Console.WriteLine("   Test 2 - Création d'un nouveau client: Réussie");

                var result2 = await DeletionConstraintsService.ValidateCustomerDeletionAsync("TEST-DELETE-001");
                Console.WriteLine($"   Nouveau client peut être supprimé: {result2.IsValid}");

                if (result2.IsValid)
                {
                    var deleteResult = await DeletionConstraintsService.DeleteCustomerWithConstraintsAsync("TEST-DELETE-001");
                    Console.WriteLine($"   Suppression réussie: {deleteResult}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   Erreur lors de la création du client: {ex.Message}");
            }
        }

        /// <summary>
        /// Test des contraintes de suppression de factures
        /// Exigence 9.1: Contraintes de suppression pour factures non payées
        /// </summary>
        static async Task TestInvoiceDeletionConstraints()
        {
            Console.WriteLine("3. Test des contraintes de suppression de factures");
            Console.WriteLine("   Exigence 9.1: Implémenter les contraintes de suppression pour factures non payées");
            Console.WriteLine();

            // Test 1: Facture non payée (ne peut pas être supprimée)
            var unpaidInvoice = "F-2025-0002"; // Facture de Marie Dubois
            var result1 = await DeletionConstraintsService.ValidateInvoiceDeletionAsync(unpaidInvoice);
            
            Console.WriteLine($"   Test 1 - Facture non payée ({unpaidInvoice}):");
            Console.WriteLine($"   Peut être supprimée: {result1.IsValid}");
            if (!result1.IsValid)
            {
                foreach (var error in result1.Errors)
                {
                    Console.WriteLine($"   - {error}");
                }
            }
            Console.WriteLine();

            // Test 2: Facture avec paiements reçus
            var paidInvoice = "F-2025-0001"; // Facture de Jean Tremblay
            var result2 = await DeletionConstraintsService.ValidateInvoiceDeletionAsync(paidInvoice);
            
            Console.WriteLine($"   Test 2 - Facture avec paiements ({paidInvoice}):");
            Console.WriteLine($"   Peut être supprimée: {result2.IsValid}");
            if (!result2.IsValid)
            {
                foreach (var error in result2.Errors)
                {
                    Console.WriteLine($"   - {error}");
                }
            }
        }

        /// <summary>
        /// Test de l'intégrité référentielle
        /// Exigence 9.6: Validation des contraintes référentielles
        /// </summary>
        static async Task TestReferentialIntegrity()
        {
            Console.WriteLine("4. Test de l'intégrité référentielle");
            Console.WriteLine("   Exigence 9.6: Ajouter la validation des contraintes référentielles");
            Console.WriteLine();

            var result = await DeletionConstraintsService.ValidateReferentialIntegrityAsync();
            
            Console.WriteLine($"   Nombre de problèmes détectés: {result.IssueCount}");
            Console.WriteLine($"   Système a des problèmes d'intégrité: {result.HasIssues}");
            
            if (result.HasIssues)
            {
                Console.WriteLine("   Problèmes détectés:");
                foreach (var issue in result.Issues)
                {
                    Console.WriteLine($"   - {issue.EntityType}: {issue.Description}");
                }
            }
            else
            {
                Console.WriteLine("   ✓ Aucun problème d'intégrité référentielle détecté");
            }
        }
    }
}