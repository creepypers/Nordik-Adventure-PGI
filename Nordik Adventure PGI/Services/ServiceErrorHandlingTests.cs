using System;
using System.Diagnostics;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Tests pour vérifier la gestion d'erreurs des services
    /// </summary>
    public static class ServiceErrorHandlingTests
    {
        /// <summary>
        /// Exécute tous les tests de gestion d'erreurs
        /// </summary>
        public static void RunAllTests()
        {
            Debug.WriteLine("=== DÉBUT DES TESTS DE GESTION D'ERREURS ===");
            
            TestSaleServiceErrorHandling();
            TestInvoiceServiceErrorHandling();
            TestPaymentServiceErrorHandling();
            TestValidationHelperErrorHandling();
            
            Debug.WriteLine("=== FIN DES TESTS DE GESTION D'ERREURS ===");
        }

        /// <summary>
        /// Tests de gestion d'erreurs pour SaleService
        /// </summary>
        private static void TestSaleServiceErrorHandling()
        {
            Debug.WriteLine("\n--- Tests SaleService ---");

            // Test 1: Création d'une vente avec données null
            try
            {
                SaleService.CreateSale(null);
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour vente null");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour vente null - {ex.ErrorCode}: {ex.Message}");
            }

            // Test 2: Recherche d'une vente avec ID null
            try
            {
                SaleService.GetSaleById(null);
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour ID null");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour ID null - {ex.ErrorCode}: {ex.Message}");
            }

            // Test 3: Suppression d'une vente inexistante
            try
            {
                SaleService.DeleteSale("VENTE-INEXISTANTE");
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour vente inexistante");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour vente inexistante - {ex.ErrorCode}: {ex.Message}");
            }

            // Test 4: Plage de dates invalide
            try
            {
                SaleService.GetSalesByDateRange(DateTime.Now, DateTime.Now.AddDays(-1));
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour plage de dates invalide");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour plage de dates invalide - {ex.ErrorCode}: {ex.Message}");
            }
        }

        /// <summary>
        /// Tests de gestion d'erreurs pour InvoiceService
        /// </summary>
        private static void TestInvoiceServiceErrorHandling()
        {
            Debug.WriteLine("\n--- Tests InvoiceService ---");

            // Test 1: Création d'une facture avec données null
            try
            {
                InvoiceService.CreateInvoice(null);
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour facture null");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour facture null - {ex.ErrorCode}: {ex.Message}");
            }

            // Test 2: Recherche d'une facture avec numéro null
            try
            {
                InvoiceService.GetInvoiceByNumber(null);
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour numéro null");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour numéro null - {ex.ErrorCode}: {ex.Message}");
            }

            // Test 3: Suppression d'une facture inexistante
            try
            {
                InvoiceService.DeleteInvoice("FACTURE-INEXISTANTE");
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour facture inexistante");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour facture inexistante - {ex.ErrorCode}: {ex.Message}");
            }
        }

        /// <summary>
        /// Tests de gestion d'erreurs pour PaymentService
        /// </summary>
        private static void TestPaymentServiceErrorHandling()
        {
            Debug.WriteLine("\n--- Tests PaymentService ---");

            // Test 1: Enregistrement d'un paiement avec données null
            try
            {
                PaymentService.RecordPayment(null);
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour paiement null");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour paiement null - {ex.ErrorCode}: {ex.Message}");
            }

            // Test 2: Recherche d'un paiement avec ID null
            try
            {
                PaymentService.GetPaymentById(null);
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour ID null");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour ID null - {ex.ErrorCode}: {ex.Message}");
            }

            // Test 3: Paiement avec montant négatif
            try
            {
                var invalidPayment = new Payment
                {
                    CustomerName = "Test Client",
                    Amount = -100m,
                    PaymentMethod = "Carte de crédit",
                    Status = "Reçu",
                    PaymentDate = DateTime.Now
                };
                PaymentService.RecordPayment(invalidPayment);
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour montant négatif");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour montant négatif - {ex.ErrorCode}: {ex.Message}");
            }
        }

        /// <summary>
        /// Tests de gestion d'erreurs pour ValidationHelper
        /// </summary>
        private static void TestValidationHelperErrorHandling()
        {
            Debug.WriteLine("\n--- Tests ValidationHelper ---");

            // Test 1: Validation d'un objet null
            try
            {
                ValidationHelper.ValidateNotNull(null, "testObject");
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour objet null");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour objet null - {ex.ErrorCode}: {ex.Message}");
            }

            // Test 2: Validation d'une chaîne vide
            try
            {
                ValidationHelper.ValidateNotNullOrEmpty("", "testString");
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour chaîne vide");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour chaîne vide - {ex.ErrorCode}: {ex.Message}");
            }

            // Test 3: Validation d'un montant négatif
            try
            {
                ValidationHelper.ValidatePositiveAmount(-50m, "testAmount");
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour montant négatif");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour montant négatif - {ex.ErrorCode}: {ex.Message}");
            }

            // Test 4: Validation d'un email invalide
            try
            {
                ValidationHelper.ValidateEmail("email-invalide", "testEmail");
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour email invalide");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour email invalide - {ex.ErrorCode}: {ex.Message}");
            }

            // Test 5: Validation d'une plage de dates invalide
            try
            {
                ValidationHelper.ValidateDateRange(DateTime.Now, DateTime.Now.AddDays(-1), "testDateRange");
                Debug.WriteLine("ÉCHEC: Devrait lever une exception pour plage de dates invalide");
            }
            catch (ServiceException ex)
            {
                Debug.WriteLine($"SUCCÈS: Exception capturée pour plage de dates invalide - {ex.ErrorCode}: {ex.Message}");
            }
        }
    }
}