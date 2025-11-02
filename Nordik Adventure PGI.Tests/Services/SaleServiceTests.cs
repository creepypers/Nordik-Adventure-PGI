using NUnit.Framework;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestFixture]
    public class SaleServiceTests
    {
        [Test]
        public void GetAllSales_ReturnsSalesList()
        {
            // Act
            var sales = SaleService.GetAllSales();

            // Assert
            Assert.That(sales, Is.Not.Null);
            Assert.That(sales, Is.InstanceOf<List<Sale>>());
        }

        [Test]
        public void GetSaleById_WithValidId_ReturnsSale()
        {
            // Arrange
            var allSales = SaleService.GetAllSales();
            if (allSales.Count > 0)
            {
                var firstSale = allSales.First();

                // Act
                var foundSale = SaleService.GetSaleById(firstSale.SaleId);

                // Assert
                Assert.That(foundSale, Is.Not.Null);
                Assert.That(foundSale.SaleId, Is.EqualTo(firstSale.SaleId));
            }
        }

        [Test]
        public void GetSaleById_WithInvalidId_ReturnsNull()
        {
            // Act
            var foundSale = SaleService.GetSaleById("INVALID-ID-12345");

            // Assert
            Assert.That(foundSale, Is.Null);
        }

        [Test]
        public void CreateSale_WithValidSale_CreatesSuccessfully()
        {
            // Arrange
            var initialCount = SaleService.GetAllSales().Count;
            var newSale = new Sale
            {
                SaleId = "TEST-SALE-001",
                CustomerName = "Test Customer",
                Date = DateTime.Now,
                PaymentStatus = "En attente",
                PaymentMethod = "Comptant"
            };

            // Add some items to make it a valid sale
            newSale.Items.Add(new SaleItem
            {
                ProductSku = "TEST-SKU",
                ProductName = "Test Product",
                Quantity = 1,
                UnitPrice = 100.00m
            });
            newSale.CalculateTotals();

            // Act
            SaleService.CreateSale(newSale);

            // Assert
            var updatedCount = SaleService.GetAllSales().Count;
            Assert.That(updatedCount, Is.EqualTo(initialCount + 1));
            
            var addedSale = SaleService.GetSaleById("TEST-SALE-001");
            Assert.That(addedSale, Is.Not.Null);
            Assert.That(addedSale.CustomerName, Is.EqualTo("Test Customer"));
        }

        [Test]
        public void UpdateSale_WithValidSale_UpdatesSuccessfully()
        {
            // Arrange
            var allSales = SaleService.GetAllSales();
            if (allSales.Count > 0)
            {
                var saleToUpdate = allSales.First();
                var originalCustomerName = saleToUpdate.CustomerName;
                saleToUpdate.CustomerName = "Updated Customer Name";

                // Act
                SaleService.UpdateSale(saleToUpdate);

                // Assert
                var updatedSale = SaleService.GetSaleById(saleToUpdate.SaleId);
                Assert.That(updatedSale, Is.Not.Null);
                Assert.That(updatedSale.CustomerName, Is.EqualTo("Updated Customer Name"));
                
                // Restore original name
                saleToUpdate.CustomerName = originalCustomerName;
                SaleService.UpdateSale(saleToUpdate);
            }
        }

        [Test]
        public void DeleteSale_WithValidId_DeletesSuccessfully()
        {
            // Arrange - First create a test sale
            var testSale = new Sale
            {
                SaleId = "DELETE-TEST-001",
                CustomerName = "Sale to Delete",
                Date = DateTime.Now,
                PaymentStatus = "En attente"
            };
            testSale.Items.Add(new SaleItem
            {
                ProductSku = "TEST-SKU",
                ProductName = "Test Product",
                Quantity = 1,
                UnitPrice = 10.00m
            });
            testSale.CalculateTotals();
            
            SaleService.CreateSale(testSale);

            // Act
            SaleService.DeleteSale("DELETE-TEST-001");

            // Assert
            var deletedSale = SaleService.GetSaleById("DELETE-TEST-001");
            Assert.That(deletedSale, Is.Null);
        }

        [Test]
        public void GetSalesByCustomer_WithValidCustomer_ReturnsFilteredSales()
        {
            // Arrange
            var allSales = SaleService.GetAllSales();
            if (allSales.Count > 0)
            {
                var firstSale = allSales.First();

                // Act
                var customerSales = SaleService.GetSalesByCustomer(firstSale.CustomerName);

                // Assert
                Assert.That(customerSales, Is.Not.Null);
                Assert.That(customerSales.All(s => s.CustomerName == firstSale.CustomerName), Is.True);
            }
        }

        [Test]
        public void GetSalesByDateRange_WithValidRange_ReturnsFilteredSales()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-30);
            var endDate = DateTime.Now;

            // Act
            var dateSales = SaleService.GetSalesByDateRange(startDate, endDate);

            // Assert
            Assert.That(dateSales, Is.Not.Null);
            Assert.That(dateSales.All(s => s.Date >= startDate && s.Date <= endDate), Is.True);
        }

        [Test]
        public void GetSalesByPaymentStatus_WithValidStatus_ReturnsFilteredSales()
        {
            // Act
            var pendingSales = SaleService.GetSalesByPaymentStatus("En attente");

            // Assert
            Assert.That(pendingSales, Is.Not.Null);
            Assert.That(pendingSales.All(s => s.PaymentStatus == "En attente"), Is.True);
        }

        [Test]
        public void GetRecentSales_ReturnsRecentSales()
        {
            // Act
            var recentSales = SaleService.GetRecentSales(30);

            // Assert
            Assert.That(recentSales, Is.Not.Null);
            Assert.That(recentSales, Is.InstanceOf<List<Sale>>());
        }

        [Test]
        public void GetTotalSalesAmount_ReturnsValidAmount()
        {
            // Act
            var totalAmount = SaleService.GetTotalSalesAmount();

            // Assert
            Assert.That(totalAmount, Is.GreaterThanOrEqualTo(0));
        }

        [Test]
        public void GetTotalSalesAmount_WithDateRange_ReturnsValidAmount()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-30);
            var endDate = DateTime.Now;

            // Act
            var totalAmount = SaleService.GetTotalSalesAmount(startDate, endDate);

            // Assert
            Assert.That(totalAmount, Is.GreaterThanOrEqualTo(0));
        }
    }
}