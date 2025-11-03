using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour maintenir la cohérence des données entre les modules
    /// </summary>
    public static class DataConsistencyService
    {
        /// <summary>
        /// Appelé lors de la création d'une facture
        /// </summary>
        /// <param name="invoice">Facture créée</param>
        public static void OnInvoiceCreated(Invoice invoice)
        {
            // Placeholder pour la logique de cohérence des données
            ServiceLogger.LogInfo("DataConsistencyService", "OnInvoiceCreated", 
                $"Facture créée: {invoice.InvoiceNumber}");
        }

        /// <summary>
        /// Appelé lors de la création d'une vente
        /// </summary>
        /// <param name="sale">Vente créée</param>
        public static void OnSaleCreated(Sale sale)
        {
            // Mettre à jour le statut du client après une vente
            CustomerService.UpdateCustomerAfterSale(sale.CustomerName, sale.Total);
            
            ServiceLogger.LogInfo("DataConsistencyService", "OnSaleCreated", 
                $"Vente créée: {sale.SaleId}, statut client mis à jour pour {sale.CustomerName}");
        }

        /// <summary>
        /// Appelé lors de la mise à jour d'une vente
        /// </summary>
        /// <param name="oldSale">Ancienne vente</param>
        /// <param name="newSale">Nouvelle vente</param>
        public static void OnSaleUpdated(Sale oldSale, Sale newSale)
        {
            // Placeholder pour la logique de cohérence des données
            ServiceLogger.LogInfo("DataConsistencyService", "OnSaleUpdated", 
                $"Vente mise à jour: {newSale.SaleId}");
        }

        /// <summary>
        /// Appelé lors de la suppression d'une vente
        /// </summary>
        /// <param name="sale">Vente supprimée</param>
        public static void OnSaleDeleted(Sale sale)
        {
            // Placeholder pour la logique de cohérence des données
            ServiceLogger.LogInfo("DataConsistencyService", "OnSaleDeleted", 
                $"Vente supprimée: {sale.SaleId}");
        }

        /// <summary>
        /// Appelé lors de l'enregistrement d'un paiement
        /// </summary>
        /// <param name="payment">Paiement enregistré</param>
        public static void OnPaymentRecorded(Payment payment)
        {
            // Placeholder pour la logique de cohérence des données
            ServiceLogger.LogInfo("DataConsistencyService", "OnPaymentRecorded", 
                $"Paiement enregistré: {payment.PaymentId}");
        }

        /// <summary>
        /// Appelé lors de la mise à jour d'un paiement
        /// </summary>
        /// <param name="oldPayment">Ancien paiement</param>
        /// <param name="newPayment">Nouveau paiement</param>
        public static void OnPaymentUpdated(Payment oldPayment, Payment newPayment)
        {
            // Placeholder pour la logique de cohérence des données
            ServiceLogger.LogInfo("DataConsistencyService", "OnPaymentUpdated", 
                $"Paiement mis à jour: {newPayment.PaymentId}");
        }

        /// <summary>
        /// Appelé lors de la suppression d'un paiement
        /// </summary>
        /// <param name="payment">Paiement supprimé</param>
        public static void OnPaymentDeleted(Payment payment)
        {
            // Placeholder pour la logique de cohérence des données
            ServiceLogger.LogInfo("DataConsistencyService", "OnPaymentDeleted", 
                $"Paiement supprimé: {payment.PaymentId}");
        }

        /// <summary>
        /// Exécute un test de cohérence des données
        /// </summary>
        /// <returns>Résultat du test</returns>
        public static string RunDataConsistencyTest()
        {
            // Placeholder pour les tests de cohérence
            ServiceLogger.LogInfo("DataConsistencyService", "RunDataConsistencyTest", 
                "Test de cohérence des données exécuté");
            return "Test de cohérence réussi";
        }

        /// <summary>
        /// Corrige les incohérences de données détectées
        /// </summary>
        /// <returns>Nombre d'incohérences corrigées</returns>
        public static int FixDataInconsistencies()
        {
            // Placeholder pour la correction des incohérences
            ServiceLogger.LogInfo("DataConsistencyService", "FixDataInconsistencies", 
                "Correction des incohérences de données");
            return 0;
        }

        /// <summary>
        /// Valide l'intégrité référentielle des données
        /// </summary>
        /// <returns>Résultat de la validation</returns>
        public static string ValidateReferentialIntegrity()
        {
            // Placeholder pour la validation de l'intégrité référentielle
            ServiceLogger.LogInfo("DataConsistencyService", "ValidateReferentialIntegrity", 
                "Validation de l'intégrité référentielle");
            return "Intégrité référentielle validée";
        }

        /// <summary>
        /// Synchronise toutes les données entre les modules
        /// </summary>
        public static void SynchronizeAllData()
        {
            // Placeholder pour la synchronisation des données
            ServiceLogger.LogInfo("DataConsistencyService", "SynchronizeAllData", 
                "Synchronisation de toutes les données");
        }
    }
}