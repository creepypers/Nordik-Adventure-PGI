using System;
using System.Reflection;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service utilitaire pour réinitialiser les données de test
    /// </summary>
    public static class DataResetService
    {
        /// <summary>
        /// Réinitialise toutes les données des services pour les tests
        /// </summary>
        public static void ResetAllData()
        {
            try
            {
                // Réinitialiser ProductService
                ResetServiceData(typeof(ProductService));
                
                // Réinitialiser CustomerService
                ResetServiceData(typeof(CustomerService));
                
                // Réinitialiser InvoiceService
                ResetServiceData(typeof(InvoiceService));
                
                // Réinitialiser PaymentService
                ResetServiceData(typeof(PaymentService));
                
                // Réinitialiser SaleService
                ResetServiceData(typeof(SaleService));
                
                ServiceLogger.LogInfo("DataResetService", "ResetAllData", "Toutes les données ont été réinitialisées");
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataResetService", "ResetAllData", "Erreur lors de la réinitialisation des données", ex);
                throw;
            }
        }
        
        /// <summary>
        /// Réinitialise les données d'un service spécifique
        /// </summary>
        /// <param name="serviceType">Type du service à réinitialiser</param>
        private static void ResetServiceData(Type serviceType)
        {
            try
            {
                // Chercher une méthode ResetData dans le service
                var resetMethod = serviceType.GetMethod("ResetData", BindingFlags.Public | BindingFlags.Static);
                if (resetMethod != null)
                {
                    resetMethod.Invoke(null, null);
                    ServiceLogger.LogInfo("DataResetService", "ResetServiceData", $"Données réinitialisées pour {serviceType.Name}");
                }
                else
                {
                    ServiceLogger.LogWarning("DataResetService", "ResetServiceData", $"Méthode ResetData non trouvée pour {serviceType.Name}");
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.LogError("DataResetService", "ResetServiceData", $"Erreur lors de la réinitialisation de {serviceType.Name}", ex);
                throw;
            }
        }
    }
}