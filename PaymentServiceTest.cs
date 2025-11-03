using System;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace PaymentServiceTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Test du PaymentService ===");
            
            try
            {
                // Test 1: Validation du montant de paiement
                Console.WriteLine("\n1. Test de validation du montant de paiement:");
                var validAmount = PaymentService.ValidatePaymentAmount("F-2025-0001", 500.00m);
                Console.WriteLine($"   Montant valide (500$): {validAmount}");
                
                var invalidAmount = PaymentService.ValidatePaymentAmount("F-2025-0001", 50000.00m);
                Console.WriteLine($"   Montant invalide (50000$): {invalidAmount}");
                
                // Test 2: Solde restant pour une facture
                Console.WriteLine("\n2. Test du solde restant:");
                var remainingBalance = PaymentService.GetRemainingBalanceForInvoice("F-2025-0001");
                Console.WriteLine($"   Solde restant pour F-2025-0001: {remainingBalance:C}");
                
                // Test 3: Contraintes de suppression
                Console.WriteLine("\n3. Test des contraintes de suppression:");
                var canDelete = PaymentService.CanDeleteInvoice("F-2025-0001");
                Console.WriteLine($"   Peut supprimer F-2025-0001: {canDelete}");
                
                // Test 4: Enregistrement d'un paiement avec mise à jour de statut
                Console.WriteLine("\n4. Test d'enregistrement de paiement:");
                var invoice = InvoiceService.GetInvoiceByNumber("F-2025-0002");
                if (invoice != null)
                {
                    Console.WriteLine($"   Statut initial de F-2025-0002: {invoice.Status}");
                    Console.WriteLine($"   Montant payé initial: {invoice.AmountPaid:C}");
                    
                    var payment = new Payment
                    {
                        PaymentId = "TEST-PAY-001",
                        InvoiceNumber = "F-2025-0002",
                        CustomerName = invoice.CustomerName,
                        Amount = 500.00m,
                        PaymentDate = DateTime.Now,
                        PaymentMethod = "Carte de crédit",
                        Status = "Reçu",
                        Reference = "TEST-REF-001"
                    };
                    
                    PaymentService.RecordPayment(payment);
                    
                    var updatedInvoice = InvoiceService.GetInvoiceByNumber("F-2025-0002");
                    Console.WriteLine($"   Nouveau statut: {updatedInvoice.Status}");
                    Console.WriteLine($"   Nouveau montant payé: {updatedInvoice.AmountPaid:C}");
                }
                
                // Test 5: Test de validation avec montant excessif
                Console.WriteLine("\n5. Test de validation avec montant excessif:");
                try
                {
                    var excessivePayment = new Payment
                    {
                        PaymentId = "EXCESSIVE-001",
                        InvoiceNumber = "F-2025-0001",
                        CustomerName = "Jean Tremblay",
                        Amount = 50000.00m,
                        PaymentDate = DateTime.Now,
                        PaymentMethod = "Carte de crédit",
                        Status = "Reçu",
                        Reference = "EXCESSIVE-REF"
                    };
                    
                    PaymentService.RecordPayment(excessivePayment);
                    Console.WriteLine("   ERREUR: Le paiement excessif a été accepté!");
                }
                catch (ServiceException ex)
                {
                    Console.WriteLine($"   Validation réussie: {ex.Message}");
                }
                
                Console.WriteLine("\n=== Tous les tests sont terminés ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors des tests: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
    }
}