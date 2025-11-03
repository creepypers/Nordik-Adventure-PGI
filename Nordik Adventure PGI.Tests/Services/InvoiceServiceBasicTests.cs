using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestClass]
    public class InvoiceServiceBasicTests
    {
        [TestMethod]
        public void CalculateTaxes_WithValidSubtotal_ShouldCalculateCorrectTaxes()
        {
            // Arrange
            decimal subtotal = 100.00m;

            // Act
            var (tps, tvq, total) = InvoiceService.CalculateTaxes(subtotal);

            // Assert
            Assert.AreEqual(5.00m, tps, "TPS should be 5% of subtotal");
            Assert.AreEqual(9.98m, tvq, 0.01m, "TVQ should be 9.975% of subtotal (rounded)");
            Assert.AreEqual(114.98m, total, 0.01m, "Total should be subtotal + TPS + TVQ");
        }

        [TestMethod]
        public void GenerateUniqueInvoiceNumber_ShouldGenerateUniqueNumbers()
        {
            // Act
            var number1 = InvoiceService.GenerateUniqueInvoiceNumber();
            var number2 = InvoiceService.GenerateUniqueInvoiceNumber();

            // Assert
            Assert.AreNotEqual(number1, number2, "Generated invoice numbers should be unique");
            Assert.IsTrue(number1.StartsWith("F-"), "Invoice number should start with F-");
            Assert.IsTrue(number2.StartsWith("F-"), "Invoice number should start with F-");
        }
    }
}