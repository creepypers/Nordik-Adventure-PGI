using System;
using System.Collections.Generic;

using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service de validation transversale pour toutes les règles métier du système
    /// Implémente les exigences 1.1, 1.2, 5.1, 9.1
    /// </summary>
    public static class ValidationService
    {
        #region Product Validation

        /// <summary>
        /// Valide qu'un SKU de produit est unique dans le système
        /// Exigence 1.1: QUAND un nouveau produit est créé ALORS le système DOIT vérifier que le SKU est unique
        /// </summary>
        /// <param name="sku">SKU à valider</param>
        /// <param name="excludeProductSku">SKU à exclure de la validation (pour les mises à jour)</param>
        /// <returns>True si le SKU est unique, False sinon</returns>
        public static async Task<bool> ValidateUniqueSkuAsync(string sku, string? excludeProductSku = null)
        {
            if (string.IsNullOrWhiteSpace(sku))
                return false;

            return await Task.Run(() =>
            {
                var existingProducts = ProductService.GetAllProducts();
                
                // Vérifier l'unicité en excluant le produit en cours de modification si spécifié
                var duplicateProduct = existingProducts.FirstOrDefault(p => 
                    p.SKU.Equals(sku, StringComparison.OrdinalIgnoreCase) &&
                    (excludeProductSku == null || !p.SKU.Equals(excludeProductSku, StringComparison.OrdinalIgnoreCase)));

                return duplicateProduct == null;
            });
        }

        /// <summary>
        /// Valide que le prix de vente est supérieur au coût d'achat
        /// Exigence 1.2: QUAND le prix de vente est défini ALORS le système DOIT s'assurer qu'il est supérieur au coût d'achat
        /// </summary>
        /// <param name="salePrice">Prix de vente</param>
        /// <param name="costPrice">Coût d'achat</param>
        /// <returns>True si le prix de vente est supérieur au coût d'achat</returns>
        public static async Task<bool> ValidatePricingRulesAsync(decimal salePrice, decimal costPrice)
        {
            return await Task.Run(() =>
            {
                // Le prix de vente doit être strictement supérieur au coût d'achat
                return salePrice > costPrice && salePrice > 0 && costPrice >= 0;
            });
        }

        /// <summary>
        /// Valide que les seuils de stock sont des valeurs positives
        /// Exigence 1.3: QUAND les seuils de stock sont définis ALORS le système DOIT valider que ce sont des valeurs positives
        /// </summary>
        /// <param name="threshold">Seuil de réapprovisionnement</param>
        /// <param name="minimumStock">Stock minimum</param>
        /// <returns>True si les seuils sont valides</returns>
        public static bool ValidateStockThresholds(int threshold, int minimumStock)
        {
            return threshold >= 0 && minimumStock >= 0;
        }

        /// <summary>
        /// Valide qu'un produit peut être supprimé (pas lié à des factures ou mouvements)
        /// Exigence 1.4: QUAND une tentative de suppression de produit est faite ET que le produit est lié à une facture ou mouvement d'inventaire ALORS le système DOIT refuser la suppression
        /// </summary>
        /// <param name="sku">SKU du produit à supprimer</param>
        /// <returns>True si le produit peut être supprimé</returns>
        public static async Task<bool> CanDeleteProductAsync(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
                return false;

            return await Task.Run(() =>
            {
                // Vérifier s'il y a des mouvements de stock pour ce produit
                var stockMovements = ProductService.GetStockMovementsByProduct(sku);
                if (stockMovements.Any())
                    return false;

                // Vérifier s'il y a des ventes pour ce produit
                var allSales = SaleService.GetAllSales();
                var hasLinkedSales = allSales.Any(sale => 
                    sale.Items.Any(item => item.ProductSku.Equals(sku, StringComparison.OrdinalIgnoreCase)));
                
                return !hasLinkedSales;
            });
        }

        /// <summary>
        /// Valide toutes les règles métier pour un produit
        /// </summary>
        /// <param name="product">Produit à valider</param>
        /// <param name="isUpdate">True si c'est une mise à jour, False si c'est une création</param>
        /// <returns>Résultat de validation avec les erreurs éventuelles</returns>
        public static async Task<ValidationResult> ValidateProductAsync(Product product, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (product == null)
            {
                result.AddError("Le produit ne peut pas être null");
                return result;
            }

            // Validation des champs obligatoires
            if (string.IsNullOrWhiteSpace(product.SKU))
                result.AddError("Le SKU est obligatoire");

            if (string.IsNullOrWhiteSpace(product.Name))
                result.AddError("Le nom du produit est obligatoire");

            if (string.IsNullOrWhiteSpace(product.Category))
                result.AddError("La catégorie est obligatoire");

            // Validation de l'unicité du SKU
            if (!string.IsNullOrWhiteSpace(product.SKU))
            {
                var excludeSku = isUpdate ? product.SKU : null;
                var isSkuUnique = await ValidateUniqueSkuAsync(product.SKU, excludeSku);
                if (!isSkuUnique)
                    result.AddError($"Le SKU '{product.SKU}' existe déjà dans le système");
            }

            // Validation des règles de prix
            var isPricingValid = await ValidatePricingRulesAsync(product.SalePrice, product.CostPrice);
            if (!isPricingValid)
                result.AddError("Le prix de vente doit être supérieur au coût d'achat et tous les prix doivent être positifs");

            // Validation des seuils de stock
            if (!ValidateStockThresholds(product.Threshold, product.MinimumStock))
                result.AddError("Les seuils de stock doivent être des valeurs positives");

            // Validation des quantités
            if (product.Quantity < 0)
                result.AddError("La quantité ne peut pas être négative");

            if (product.ReservedQuantity < 0)
                result.AddError("La quantité réservée ne peut pas être négative");

            if (product.ReservedQuantity > product.Quantity)
                result.AddError("La quantité réservée ne peut pas être supérieure à la quantité disponible");

            return result;
        }

        #endregion

        #region Customer Validation

        /// <summary>
        /// Valide qu'un email de client est unique dans le système
        /// Exigence 5.1: QUAND un nouveau client est créé ALORS le système DOIT s'assurer qu'il a un identifiant unique et une adresse courriel valide
        /// </summary>
        /// <param name="email">Email à valider</param>
        /// <param name="excludeCustomerId">ID du client à exclure de la validation (pour les mises à jour)</param>
        /// <returns>True si l'email est unique, False sinon</returns>
        public static async Task<bool> ValidateUniqueEmailAsync(string email, string? excludeCustomerId = null)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return await Task.Run(() =>
            {
                var existingCustomers = CustomerService.GetAllCustomers();
                
                // Vérifier l'unicité en excluant le client en cours de modification si spécifié
                var duplicateCustomer = existingCustomers.FirstOrDefault(c => 
                    c.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                    (excludeCustomerId == null || !c.CustomerId.Equals(excludeCustomerId, StringComparison.OrdinalIgnoreCase)));

                return duplicateCustomer == null;
            });
        }

        /// <summary>
        /// Valide le format d'une adresse email
        /// </summary>
        /// <param name="email">Email à valider</param>
        /// <returns>True si le format est valide</returns>
        public static bool ValidateEmailFormat(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Utilisation d'une regex pour valider le format de l'email
                var emailRegex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", RegexOptions.IgnoreCase);
                return emailRegex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Valide qu'un ID de client est unique dans le système
        /// </summary>
        /// <param name="customerId">ID du client à valider</param>
        /// <param name="excludeCustomerId">ID du client à exclure de la validation (pour les mises à jour)</param>
        /// <returns>True si l'ID est unique</returns>
        public static async Task<bool> ValidateUniqueCustomerIdAsync(string customerId, string? excludeCustomerId = null)
        {
            if (string.IsNullOrWhiteSpace(customerId))
                return false;

            return await Task.Run(() =>
            {
                var existingCustomers = CustomerService.GetAllCustomers();
                
                var duplicateCustomer = existingCustomers.FirstOrDefault(c => 
                    c.CustomerId.Equals(customerId, StringComparison.OrdinalIgnoreCase) &&
                    (excludeCustomerId == null || !c.CustomerId.Equals(excludeCustomerId, StringComparison.OrdinalIgnoreCase)));

                return duplicateCustomer == null;
            });
        }

        /// <summary>
        /// Valide qu'un client peut passer commande selon son statut
        /// Exigence 5.4: QUAND un client inactif tente de passer commande ALORS le système DOIT refuser la commande
        /// Exigence 5.5: QUAND un prospect tente de passer commande ALORS le système DOIT refuser tant qu'il n'est pas converti en client actif
        /// </summary>
        /// <param name="customerId">ID du client</param>
        /// <returns>True si le client peut passer commande</returns>
        public static async Task<bool> CanCreateOrderAsync(string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId))
                return false;

            return await Task.Run(() =>
            {
                var customer = CustomerService.GetCustomerById(customerId);
                if (customer == null)
                    return false;

                // Seuls les clients Actifs et Fidèles peuvent passer commande
                return customer.Status == CustomerStatus.Actif || customer.Status == CustomerStatus.Fidèle;
            });
        }

        /// <summary>
        /// Valide qu'un client peut être supprimé (pas de ventes associées)
        /// Exigence 9.3: QUAND un client est supprimé ET qu'il a des ventes associées ALORS le système DOIT refuser la suppression
        /// </summary>
        /// <param name="customerId">ID du client à supprimer</param>
        /// <returns>True si le client peut être supprimé</returns>
        public static async Task<bool> CanDeleteCustomerAsync(string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId))
                return false;

            return await Task.Run(() =>
            {
                var customer = CustomerService.GetCustomerById(customerId);
                if (customer == null)
                    return false;

                // Vérifier s'il y a des ventes pour ce client
                var customerSales = SaleService.GetSalesByCustomer(customer.Name);
                return !customerSales.Any();
            });
        }

        /// <summary>
        /// Valide toutes les règles métier pour un client
        /// </summary>
        /// <param name="customer">Client à valider</param>
        /// <param name="isUpdate">True si c'est une mise à jour, False si c'est une création</param>
        /// <returns>Résultat de validation avec les erreurs éventuelles</returns>
        public static async Task<ValidationResult> ValidateCustomerAsync(Customer customer, bool isUpdate = false)
        {
            ValidationResult result = new ValidationResult();

            if (customer == null)
            {
                result.AddError("Le client ne peut pas être null");
                return result;
            }

            // Validation des champs obligatoires selon l'exigence 5.2
            if (string.IsNullOrWhiteSpace(customer.Name))
                result.AddError("Le nom du client est obligatoire");

            if (string.IsNullOrWhiteSpace(customer.Email))
                result.AddError("L'email du client est obligatoire");

            if (string.IsNullOrWhiteSpace(customer.Phone))
                result.AddError("Le téléphone du client est obligatoire");

            if (string.IsNullOrWhiteSpace(customer.CustomerId))
                result.AddError("L'identifiant du client est obligatoire");

            // Validation du format de l'email
            if (!string.IsNullOrWhiteSpace(customer.Email) && !ValidateEmailFormat(customer.Email))
                result.AddError("Le format de l'email n'est pas valide");

            // Validation de l'unicité de l'email
            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                var excludeId = isUpdate ? customer.CustomerId : null;
                var isEmailUnique = await ValidateUniqueEmailAsync(customer.Email, excludeId);
                if (!isEmailUnique)
                    result.AddError($"L'email '{customer.Email}' est déjà utilisé par un autre client");
            }

            // Validation de l'unicité de l'ID client
            if (!string.IsNullOrWhiteSpace(customer.CustomerId))
            {
                var excludeId = isUpdate ? customer.CustomerId : null;
                var isIdUnique = await ValidateUniqueCustomerIdAsync(customer.CustomerId, excludeId);
                if (!isIdUnique)
                    result.AddError($"L'identifiant '{customer.CustomerId}' est déjà utilisé par un autre client");
            }

            // Validation du type de client
            if (!Enum.IsDefined(typeof(CustomerType), customer.Type))
                result.AddError("Le type de client n'est pas valide");

            // Validation du statut client
            if (!Enum.IsDefined(typeof(CustomerStatus), customer.Status))
                result.AddError("Le statut du client n'est pas valide");

            // Validation des montants (ne peuvent pas être négatifs)
            if (customer.TotalSalesAmount < 0)
                result.AddError("Le montant total des ventes ne peut pas être négatif");

            if (customer.TotalOrderCount < 0)
                result.AddError("Le nombre total de commandes ne peut pas être négatif");

            return result;
        }

        #endregion

        #region Invoice Validation

        /// <summary>
        /// Valide qu'une facture non payée ne peut pas être supprimée
        /// Exigence 9.1: QUAND une facture non payée existe ALORS le système DOIT empêcher sa suppression
        /// </summary>
        /// <param name="invoiceNumber">Numéro de facture</param>
        /// <returns>True si la facture peut être supprimée</returns>
        public static async Task<bool> CanDeleteInvoiceAsync(string invoiceNumber)
        {
            if (string.IsNullOrWhiteSpace(invoiceNumber))
                return false;

            return await Task.Run(() =>
            {
                var invoice = InvoiceService.GetInvoiceByNumber(invoiceNumber);
                if (invoice == null)
                    return true; // Si la facture n'existe pas, elle peut être "supprimée"

                // Une facture ne peut être supprimée que si elle est entièrement payée
                return invoice.IsFullyPaid;
            });
        }

        /// <summary>
        /// Valide qu'un paiement n'excède pas le montant dû
        /// Exigence 3.4: QUAND un paiement est enregistré ALORS le système DOIT vérifier qu'il n'excède pas le montant dû
        /// </summary>
        /// <param name="invoiceNumber">Numéro de facture</param>
        /// <param name="paymentAmount">Montant du paiement</param>
        /// <returns>True si le paiement est valide</returns>
        public static async Task<bool> ValidatePaymentAmountAsync(string invoiceNumber, decimal paymentAmount)
        {
            if (string.IsNullOrWhiteSpace(invoiceNumber) || paymentAmount <= 0)
                return false;

            return await Task.Run(() =>
            {
                var invoice = InvoiceService.GetInvoiceByNumber(invoiceNumber);
                if (invoice == null)
                    return false;

                // Le paiement ne doit pas excéder le montant dû
                return paymentAmount <= invoice.AmountDue;
            });
        }

        #endregion

        #region Stock Validation

        /// <summary>
        /// Valide qu'il y a suffisamment de stock pour une vente
        /// Exigence 3.1: QUAND une vente est validée ALORS le système DOIT vérifier que le stock est suffisant pour chaque produit
        /// </summary>
        /// <param name="saleItems">Articles de la vente</param>
        /// <returns>True si le stock est suffisant pour tous les articles</returns>
        public static async Task<bool> ValidateStockAvailabilityAsync(List<SaleItem> saleItems)
        {
            if (saleItems == null || !saleItems.Any())
                return false;

            return await Task.Run(() =>
            {
                foreach (var item in saleItems)
                {
                    var product = ProductService.GetProductBySku(item.ProductSku);
                    if (product == null || product.AvailableStock < item.Quantity)
                        return false;
                }
                return true;
            });
        }

        #endregion

        #region Interaction Validation

        /// <summary>
        /// Valide qu'une interaction client est correctement formatée
        /// Exigence 5.6: QUAND une interaction client est enregistrée ALORS le système DOIT exiger : date, signature employé, rattachement à un client existant
        /// </summary>
        /// <param name="interaction">Interaction à valider</param>
        /// <returns>Résultat de validation</returns>
        public static async Task<ValidationResult> ValidateCustomerInteractionAsync(CustomerInteraction interaction)
        {
            var result = new ValidationResult();

            if (interaction == null)
            {
                result.AddError("L'interaction ne peut pas être null");
                return result;
            }

            // Validation des champs obligatoires
            if (string.IsNullOrWhiteSpace(interaction.CustomerId))
                result.AddError("L'identifiant du client est obligatoire");

            if (string.IsNullOrWhiteSpace(interaction.CreatedBy))
                result.AddError("La signature de l'employé est obligatoire");

            if (interaction.Date == default(DateTime))
                result.AddError("La date de l'interaction est obligatoire");

            // Validation que le client existe
            if (!string.IsNullOrWhiteSpace(interaction.CustomerId))
            {
                await Task.Run(() =>
                {
                    var customer = CustomerService.GetCustomerById(interaction.CustomerId);
                    if (customer == null)
                        result.AddError($"Le client avec l'ID '{interaction.CustomerId}' n'existe pas");
                });
            }

            // Validation du niveau de satisfaction (entre 1 et 5 ou null)
            if (interaction.Rating.HasValue && (interaction.Rating.Value < 1 || interaction.Rating.Value > 5))
                result.AddError("Le niveau de satisfaction doit être entre 1 et 5");

            return result;
        }

        #endregion

        #region General Validation Helpers

        /// <summary>
        /// Valide qu'une chaîne n'est pas vide ou null
        /// </summary>
        /// <param name="value">Valeur à valider</param>
        /// <param name="fieldName">Nom du champ pour le message d'erreur</param>
        /// <returns>True si la valeur est valide</returns>
        public static bool ValidateRequiredString(string value, string fieldName = "Champ")
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        /// <summary>
        /// Valide qu'un montant est positif
        /// </summary>
        /// <param name="amount">Montant à valider</param>
        /// <returns>True si le montant est positif</returns>
        public static bool ValidatePositiveAmount(decimal amount)
        {
            return amount >= 0;
        }

        /// <summary>
        /// Valide qu'une quantité est positive
        /// </summary>
        /// <param name="quantity">Quantité à valider</param>
        /// <returns>True si la quantité est positive</returns>
        public static bool ValidatePositiveQuantity(int quantity)
        {
            return quantity >= 0;
        }

        /// <summary>
        /// Valide qu'une date n'est pas dans le futur (pour les enregistrements historiques)
        /// </summary>
        /// <param name="date">Date à valider</param>
        /// <returns>True si la date est valide</returns>
        public static bool ValidateHistoricalDate(DateTime date)
        {
            return date <= DateTime.Now;
        }

        #endregion
    }


}