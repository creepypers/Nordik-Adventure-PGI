using System.Threading.Tasks;
using NUnit.Framework;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Tests.Services
{
    /// <summary>
    /// Tests de base pour le ValidationService
    /// Vérifie l'implémentation des exigences 1.1, 1.2, 5.1, 9.1
    /// </summary>
    [TestFixture]
    public class ValidationServiceBasicTests
    {
        [Test]
        public async Task ValidateUniqueSkuAsync_WithNewUniqueSku_ShouldReturnTrue()
        {
            // Arrange
            string uniqueSku = "TEST-UNIQUE-001";

            // Act
            var result = await ValidationService.ValidateUniqueSkuAsync(uniqueSku);

            // Assert
            Assert.That(result, Is.True, "Un SKU unique devrait être valide");
        }

        [Test]
        public async Task ValidateUniqueSkuAsync_WithExistingSku_ShouldReturnFalse()
        {
            // Arrange - utiliser un SKU qui existe déjà dans les données d'exemple
            string existingSku = "TENT-001";

            // Act
            var result = await ValidationService.ValidateUniqueSkuAsync(existingSku);

            // Assert
            Assert.That(result, Is.False, "Un SKU existant ne devrait pas être valide");
        }

        [Test]
        public async Task ValidatePricingRulesAsync_WithValidPrices_ShouldReturnTrue()
        {
            // Arrange
            decimal salePrice = 100.00m;
            decimal costPrice = 60.00m;

            // Act
            var result = await ValidationService.ValidatePricingRulesAsync(salePrice, costPrice);

            // Assert
            Assert.That(result, Is.True, "Prix de vente supérieur au coût d'achat devrait être valide");
        }

        [Test]
        public async Task ValidatePricingRulesAsync_WithEqualPrices_ShouldReturnFalse()
        {
            // Arrange
            decimal salePrice = 100.00m;
            decimal costPrice = 100.00m;

            // Act
            var result = await ValidationService.ValidatePricingRulesAsync(salePrice, costPrice);

            // Assert
            Assert.That(result, Is.False, "Prix de vente égal au coût d'achat ne devrait pas être valide");
        }

        [Test]
        public async Task ValidateUniqueEmailAsync_WithNewUniqueEmail_ShouldReturnTrue()
        {
            // Arrange
            string uniqueEmail = "test.unique@example.com";

            // Act
            var result = await ValidationService.ValidateUniqueEmailAsync(uniqueEmail);

            // Assert
            Assert.That(result, Is.True, "Un email unique devrait être valide");
        }

        [Test]
        public async Task ValidateUniqueEmailAsync_WithExistingEmail_ShouldReturnFalse()
        {
            // Arrange - utiliser un email qui existe déjà dans les données d'exemple
            string existingEmail = "jean.tremblay@aventuresnordiques.ca";

            // Act
            var result = await ValidationService.ValidateUniqueEmailAsync(existingEmail);

            // Assert
            Assert.That(result, Is.False, "Un email existant ne devrait pas être valide");
        }

        [Test]
        public void ValidateEmailFormat_WithValidEmails_ShouldReturnTrue()
        {
            // Act & Assert
            Assert.That(ValidationService.ValidateEmailFormat("test@example.com"), Is.True);
            Assert.That(ValidationService.ValidateEmailFormat("user.name@domain.co.uk"), Is.True);
            Assert.That(ValidationService.ValidateEmailFormat("test123@test-domain.org"), Is.True);
        }

        [Test]
        public void ValidateEmailFormat_WithInvalidEmails_ShouldReturnFalse()
        {
            // Act & Assert
            Assert.That(ValidationService.ValidateEmailFormat("invalid-email"), Is.False);
            Assert.That(ValidationService.ValidateEmailFormat("@domain.com"), Is.False);
            Assert.That(ValidationService.ValidateEmailFormat("user@"), Is.False);
            Assert.That(ValidationService.ValidateEmailFormat(""), Is.False);
            Assert.That(ValidationService.ValidateEmailFormat(null), Is.False);
        }

        [Test]
        public void ValidateStockThresholds_WithPositiveValues_ShouldReturnTrue()
        {
            // Act & Assert
            Assert.That(ValidationService.ValidateStockThresholds(10, 5), Is.True);
            Assert.That(ValidationService.ValidateStockThresholds(0, 0), Is.True);
        }

        [Test]
        public void ValidateStockThresholds_WithNegativeValues_ShouldReturnFalse()
        {
            // Act & Assert
            Assert.That(ValidationService.ValidateStockThresholds(-1, 5), Is.False);
            Assert.That(ValidationService.ValidateStockThresholds(10, -1), Is.False);
            Assert.That(ValidationService.ValidateStockThresholds(-1, -1), Is.False);
        }

        [Test]
        public async Task ValidateProductAsync_WithValidProduct_ShouldReturnValidResult()
        {
            // Arrange
            var product = new Product
            {
                SKU = "TEST-VALID-001",
                Name = "Produit Test",
                Category = "Test",
                SalePrice = 100.00m,
                CostPrice = 60.00m,
                Quantity = 10,
                Threshold = 5,
                MinimumStock = 3,
                ReservedQuantity = 2
            };

            // Act
            var result = await ValidationService.ValidateProductAsync(product);

            // Assert
            Assert.That(result.IsValid, Is.True, $"Le produit devrait être valide. Erreurs: {result}");
        }

        [Test]
        public async Task ValidateCustomerAsync_WithValidCustomer_ShouldReturnValidResult()
        {
            // Arrange
            var customer = new Customer
            {
                CustomerId = "TEST-CUST-001",
                Name = "Client Test",
                Email = "client.test@example.com",
                Phone = "(418) 555-0000",
                Type = CustomerType.Particulier,
                Status = CustomerStatus.Actif,
                TotalSalesAmount = 1000.00m,
                TotalOrderCount = 5
            };

            // Act
            var result = await ValidationService.ValidateCustomerAsync(customer);

            // Assert
            Assert.That(result.IsValid, Is.True, $"Le client devrait être valide. Erreurs: {result}");
        }
    }
}