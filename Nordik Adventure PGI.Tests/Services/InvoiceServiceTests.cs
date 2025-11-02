using NUnit.Framework;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestFixture]
    public class InvoiceServiceTests
    {
        [SetUp]
        public void Setup()
        {
            InvoiceService.ResetData();
        }

        [Test]
        public void GetAllInvoices_InitialState_ReturnsTestData()
        {
            // Act
            var invoices = InvoiceService.GetAllInvoices();

            // Assert
            Assert.That(invoices, Is.Not.Null);
            Assert.That(invoices.Count, Is.GreaterThan(0));
        }

        [Test]
        public void CreateInvoice_ValidInvoice_AddsToCollection()
        {
            // Arrange
            var initialCount = InvoiceService.GetAllInvoices().Count;
            var newInvoice = new Invoice
            {
                InvoiceNumber = "TEST-001",
                CustomerName = "Test Customer",
                InvoiceDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(30),
                TotalAmount = 500.00m,
                Status = "En attente"
            };

            // Act
            InvoiceService.CreateInvoice(newInvoice);

            // Assert
            var invoices = InvoiceService.GetAllInvoices();
            Assert.That(invoices.Count, Is.EqualTo(initialCount + 1));
            Assert.That(invoices.Any(i => i.InvoiceNumber == "TEST-001"), Is.True);
        }

        [Test]
        public void CreateInvoice_NullInvoice_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InvoiceService.CreateInvoice(null));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateInvoice_DuplicateNumber_ThrowsServiceException()
        {
            // Arrange
            var invoice1 = new Invoice { InvoiceNumber = "DUP-001", CustomerName = "Customer 1", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), TotalAmount = 100m, Status = "En attente" };
            var invoice2 = new Invoice { InvoiceNumber = "DUP-001", CustomerName = "Customer 2", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), TotalAmount = 200m, Status = "En attente" };

            // Act
            InvoiceService.CreateInvoice(invoice1);

            // Assert
            var ex = Assert.Throws<ServiceException>(() => InvoiceService.CreateInvoice(invoice2));
            Assert.That(ex.ErrorCode, Is.EqualTo("DUPLICATE_KEY"));
        }

        [Test]
        public void GetInvoiceByNumber_ExistingNumber_ReturnsInvoice()
        {
            // Arrange
            var invoice = new Invoice { InvoiceNumber = "FIND-001", CustomerName = "Find Customer", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), TotalAmount = 150m, Status = "En attente" };
            InvoiceService.CreateInvoice(invoice);

            // Act
            var foundInvoice = InvoiceService.GetInvoiceByNumber("FIND-001");

            // Assert
            Assert.That(foundInvoice, Is.Not.Null);
            Assert.That(foundInvoice.InvoiceNumber, Is.EqualTo("FIND-001"));
            Assert.That(foundInvoice.CustomerName, Is.EqualTo("Find Customer"));
        }

        [Test]
        public void GetInvoiceByNumber_NonExistingNumber_ReturnsNull()
        {
            // Act
            var invoice = InvoiceService.GetInvoiceByNumber("NONEXISTENT");

            // Assert
            Assert.That(invoice, Is.Null);
        }

        [Test]
        public void UpdateInvoice_ExistingInvoice_UpdatesProperties()
        {
            // Arrange
            var invoice = new Invoice { InvoiceNumber = "UPD-001", CustomerName = "Original Customer", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), TotalAmount = 100m, Status = "En attente" };
            InvoiceService.CreateInvoice(invoice);

            // Act
            invoice.CustomerName = "Updated Customer";
            invoice.Status = "Payée";
            invoice.TotalAmount = 200m;
            InvoiceService.UpdateInvoice(invoice);

            // Assert
            var updatedInvoice = InvoiceService.GetInvoiceByNumber("UPD-001");
            Assert.That(updatedInvoice.CustomerName, Is.EqualTo("Updated Customer"));
            Assert.That(updatedInvoice.Status, Is.EqualTo("Payée"));
            Assert.That(updatedInvoice.TotalAmount, Is.EqualTo(200m));
        }

        [Test]
        public void UpdateInvoice_NonExistingInvoice_ThrowsServiceException()
        {
            // Arrange
            var invoice = new Invoice { InvoiceNumber = "NONEXISTENT", CustomerName = "Test", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), TotalAmount = 100m, Status = "En attente" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InvoiceService.UpdateInvoice(invoice));
            Assert.That(ex.ErrorCode, Is.EqualTo("NOT_FOUND"));
        }

        [Test]
        public void DeleteInvoice_ExistingInvoice_RemovesFromCollection()
        {
            // Arrange
            var invoice = new Invoice { InvoiceNumber = "DEL-001", CustomerName = "Delete Customer", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), TotalAmount = 100m, Status = "En attente" };
            InvoiceService.CreateInvoice(invoice);
            var initialCount = InvoiceService.GetAllInvoices().Count;

            // Act
            InvoiceService.DeleteInvoice("DEL-001");

            // Assert
            var invoices = InvoiceService.GetAllInvoices();
            Assert.That(invoices.Count, Is.EqualTo(initialCount - 1));
            Assert.That(invoices.Any(i => i.InvoiceNumber == "DEL-001"), Is.False);
        }

        [Test]
        public void DeleteInvoice_NonExistingInvoice_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InvoiceService.DeleteInvoice("NONEXISTENT"));
            Assert.That(ex.ErrorCode, Is.EqualTo("NOT_FOUND"));
        }

        [Test]
        public void GetInvoicesByCustomer_ExistingCustomer_ReturnsFilteredInvoices()
        {
            // Arrange
            var invoice1 = new Invoice { InvoiceNumber = "CUST-001", CustomerName = "Target Customer", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), TotalAmount = 100m, Status = "En attente" };
            var invoice2 = new Invoice { InvoiceNumber = "CUST-002", CustomerName = "Other Customer", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), TotalAmount = 200m, Status = "En attente" };
            var invoice3 = new Invoice { InvoiceNumber = "CUST-003", CustomerName = "Target Customer", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), TotalAmount = 300m, Status = "Payée" };

            InvoiceService.CreateInvoice(invoice1);
            InvoiceService.CreateInvoice(invoice2);
            InvoiceService.CreateInvoice(invoice3);

            // Act
            var customerInvoices = InvoiceService.GetInvoicesByCustomer("Target Customer");

            // Assert
            Assert.That(customerInvoices.Count, Is.EqualTo(2));
            Assert.That(customerInvoices.All(i => i.CustomerName == "Target Customer"), Is.True);
        }

        [Test]
        public void GetOverdueInvoices_HasOverdueInvoices_ReturnsOverdueOnly()
        {
            // Arrange
            var overdueInvoice = new Invoice { InvoiceNumber = "OVER-001", CustomerName = "Customer 1", InvoiceDate = DateTime.Now.AddDays(-60), DueDate = DateTime.Now.AddDays(-30), TotalAmount = 100m, Status = "En attente" };
            var currentInvoice = new Invoice { InvoiceNumber = "CURR-001", CustomerName = "Customer 2", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), TotalAmount = 200m, Status = "En attente" };

            InvoiceService.CreateInvoice(overdueInvoice);
            InvoiceService.CreateInvoice(currentInvoice);

            // Act
            var overdueInvoices = InvoiceService.GetOverdueInvoices();

            // Assert
            Assert.That(overdueInvoices.Any(i => i.InvoiceNumber == "OVER-001"), Is.True);
            Assert.That(overdueInvoices.Any(i => i.InvoiceNumber == "CURR-001"), Is.False);
        }

        [Test]
        public void CreateInvoiceFromSale_ValidSale_CreatesInvoice()
        {
            // Arrange
            var sale = new Sale
            {
                SaleId = "SALE-001",
                CustomerName = "Test Customer",
                SaleDate = DateTime.Now,
                TotalAmount = 500m,
                Status = "Confirmée"
            };

            // Act
            var invoice = InvoiceService.CreateInvoiceFromSale(sale);

            // Assert
            Assert.That(invoice, Is.Not.Null);
            Assert.That(invoice.CustomerName, Is.EqualTo(sale.CustomerName));
            Assert.That(invoice.TotalAmount, Is.EqualTo(sale.TotalAmount));
            Assert.That(invoice.InvoiceDate.Date, Is.EqualTo(sale.SaleDate.Date));
            Assert.That(invoice.Status, Is.EqualTo("En attente"));
        }

        [Test]
        public void CreateInvoiceFromSale_NullSale_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InvoiceService.CreateInvoiceFromSale(null));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateInvoice_EmptyCustomerName_ThrowsServiceException()
        {
            // Arrange
            var invoice = new Invoice { InvoiceNumber = "EMPTY-001", CustomerName = "", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), TotalAmount = 100m, Status = "En attente" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InvoiceService.CreateInvoice(invoice));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateInvoice_NegativeAmount_ThrowsServiceException()
        {
            // Arrange
            var invoice = new Invoice { InvoiceNumber = "NEG-001", CustomerName = "Customer", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(30), TotalAmount = -100m, Status = "En attente" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InvoiceService.CreateInvoice(invoice));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateInvoice_DueDateBeforeInvoiceDate_ThrowsServiceException()
        {
            // Arrange
            var invoice = new Invoice { InvoiceNumber = "DATE-001", CustomerName = "Customer", InvoiceDate = DateTime.Now, DueDate = DateTime.Now.AddDays(-1), TotalAmount = 100m, Status = "En attente" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InvoiceService.CreateInvoice(invoice));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }
    }
}