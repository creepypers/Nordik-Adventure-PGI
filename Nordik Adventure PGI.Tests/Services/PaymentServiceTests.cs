using NUnit.Framework;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestFixture]
    public class PaymentServiceTests
    {
        [SetUp]
        public void Setup()
        {
            PaymentService.ResetData();
            InvoiceService.ResetData();
        }

        [Test]
        public void GetAllPayments_InitialState_ReturnsTestData()
        {
            // Act
            var payments = PaymentService.GetAllPayments();

            // Assert
            Assert.That(payments, Is.Not.Null);
            Assert.That(payments.Count, Is.GreaterThan(0));
        }

        [Test]
        public void RecordPayment_ValidPayment_AddsToCollection()
        {
            // Arrange
            var initialCount = PaymentService.GetAllPayments().Count;
            var newPayment = new Payment
            {
                PaymentId = "PAY-TEST001",
                InvoiceNumber = "INV-001",
                CustomerName = "Test Customer",
                Amount = 250.00m,
                PaymentDate = DateTime.Now,
                PaymentMethod = "Virement bancaire",
                Reference = "REF-001"
            };

            // Act
            PaymentService.RecordPayment(newPayment);

            // Assert
            var payments = PaymentService.GetAllPayments();
            Assert.That(payments.Count, Is.EqualTo(initialCount + 1));
            Assert.That(payments.Any(p => p.PaymentId == "PAY-TEST001"), Is.True);
        }

        [Test]
        public void RecordPayment_NullPayment_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => PaymentService.RecordPayment(null));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void RecordPayment_DuplicateId_ThrowsServiceException()
        {
            // Arrange
            var payment1 = new Payment { PaymentId = "DUP-001", InvoiceNumber = "INV-001", CustomerName = "Customer 1", Amount = 100m, PaymentDate = DateTime.Now, PaymentMethod = "Carte", Reference = "REF1" };
            var payment2 = new Payment { PaymentId = "DUP-001", InvoiceNumber = "INV-002", CustomerName = "Customer 2", Amount = 200m, PaymentDate = DateTime.Now, PaymentMethod = "Virement", Reference = "REF2" };

            // Act
            PaymentService.RecordPayment(payment1);

            // Assert
            var ex = Assert.Throws<ServiceException>(() => PaymentService.RecordPayment(payment2));
            Assert.That(ex.ErrorCode, Is.EqualTo("DUPLICATE_KEY"));
        }

        [Test]
        public void GetPaymentById_ExistingId_ReturnsPayment()
        {
            // Arrange
            var payment = new Payment { PaymentId = "FIND-001", InvoiceNumber = "INV-001", CustomerName = "Find Customer", Amount = 150m, PaymentDate = DateTime.Now, PaymentMethod = "Carte", Reference = "REF-FIND" };
            PaymentService.RecordPayment(payment);

            // Act
            var foundPayment = PaymentService.GetPaymentById("FIND-001");

            // Assert
            Assert.That(foundPayment, Is.Not.Null);
            Assert.That(foundPayment.PaymentId, Is.EqualTo("FIND-001"));
            Assert.That(foundPayment.CustomerName, Is.EqualTo("Find Customer"));
        }

        [Test]
        public void GetPaymentById_NonExistingId_ReturnsNull()
        {
            // Act
            var payment = PaymentService.GetPaymentById("NONEXISTENT");

            // Assert
            Assert.That(payment, Is.Null);
        }

        [Test]
        public void UpdatePayment_ExistingPayment_UpdatesProperties()
        {
            // Arrange
            var payment = new Payment { PaymentId = "UPD-001", InvoiceNumber = "INV-001", CustomerName = "Original Customer", Amount = 100m, PaymentDate = DateTime.Now, PaymentMethod = "Carte", Reference = "REF-ORIG" };
            PaymentService.RecordPayment(payment);

            // Act
            payment.CustomerName = "Updated Customer";
            payment.Amount = 200m;
            payment.PaymentMethod = "Virement bancaire";
            PaymentService.UpdatePayment(payment);

            // Assert
            var updatedPayment = PaymentService.GetPaymentById("UPD-001");
            Assert.That(updatedPayment.CustomerName, Is.EqualTo("Updated Customer"));
            Assert.That(updatedPayment.Amount, Is.EqualTo(200m));
            Assert.That(updatedPayment.PaymentMethod, Is.EqualTo("Virement bancaire"));
        }

        [Test]
        public void UpdatePayment_NonExistingPayment_ThrowsServiceException()
        {
            // Arrange
            var payment = new Payment { PaymentId = "NONEXISTENT", InvoiceNumber = "INV-001", CustomerName = "Test", Amount = 100m, PaymentDate = DateTime.Now, PaymentMethod = "Carte", Reference = "REF" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => PaymentService.UpdatePayment(payment));
            Assert.That(ex.ErrorCode, Is.EqualTo("NOT_FOUND"));
        }

        [Test]
        public void GetPaymentsByInvoice_ExistingInvoice_ReturnsFilteredPayments()
        {
            // Arrange
            var payment1 = new Payment { PaymentId = "INV-PAY-001", InvoiceNumber = "TARGET-INV", CustomerName = "Customer 1", Amount = 100m, PaymentDate = DateTime.Now, PaymentMethod = "Carte", Reference = "REF1" };
            var payment2 = new Payment { PaymentId = "INV-PAY-002", InvoiceNumber = "OTHER-INV", CustomerName = "Customer 2", Amount = 200m, PaymentDate = DateTime.Now, PaymentMethod = "Virement", Reference = "REF2" };
            var payment3 = new Payment { PaymentId = "INV-PAY-003", InvoiceNumber = "TARGET-INV", CustomerName = "Customer 3", Amount = 300m, PaymentDate = DateTime.Now, PaymentMethod = "Espèces", Reference = "REF3" };

            PaymentService.RecordPayment(payment1);
            PaymentService.RecordPayment(payment2);
            PaymentService.RecordPayment(payment3);

            // Act
            var invoicePayments = PaymentService.GetPaymentsByInvoice("TARGET-INV");

            // Assert
            Assert.That(invoicePayments.Count, Is.EqualTo(2));
            Assert.That(invoicePayments.All(p => p.InvoiceNumber == "TARGET-INV"), Is.True);
        }

        [Test]
        public void GetPaymentsByCustomer_ExistingCustomer_ReturnsFilteredPayments()
        {
            // Arrange
            var payment1 = new Payment { PaymentId = "CUST-PAY-001", InvoiceNumber = "INV-001", CustomerName = "Target Customer", Amount = 100m, PaymentDate = DateTime.Now, PaymentMethod = "Carte", Reference = "REF1" };
            var payment2 = new Payment { PaymentId = "CUST-PAY-002", InvoiceNumber = "INV-002", CustomerName = "Other Customer", Amount = 200m, PaymentDate = DateTime.Now, PaymentMethod = "Virement", Reference = "REF2" };
            var payment3 = new Payment { PaymentId = "CUST-PAY-003", InvoiceNumber = "INV-003", CustomerName = "Target Customer", Amount = 300m, PaymentDate = DateTime.Now, PaymentMethod = "Espèces", Reference = "REF3" };

            PaymentService.RecordPayment(payment1);
            PaymentService.RecordPayment(payment2);
            PaymentService.RecordPayment(payment3);

            // Act
            var customerPayments = PaymentService.GetPaymentsByCustomer("Target Customer");

            // Assert
            Assert.That(customerPayments.Count, Is.EqualTo(2));
            Assert.That(customerPayments.All(p => p.CustomerName == "Target Customer"), Is.True);
        }

        [Test]
        public void GetPaymentsByDateRange_ValidRange_ReturnsFilteredPayments()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-10);
            var endDate = DateTime.Now.AddDays(-5);
            
            var payment1 = new Payment { PaymentId = "DATE-PAY-001", InvoiceNumber = "INV-001", CustomerName = "Customer 1", Amount = 100m, PaymentDate = DateTime.Now.AddDays(-7), PaymentMethod = "Carte", Reference = "REF1" };
            var payment2 = new Payment { PaymentId = "DATE-PAY-002", InvoiceNumber = "INV-002", CustomerName = "Customer 2", Amount = 200m, PaymentDate = DateTime.Now.AddDays(-15), PaymentMethod = "Virement", Reference = "REF2" };
            var payment3 = new Payment { PaymentId = "DATE-PAY-003", InvoiceNumber = "INV-003", CustomerName = "Customer 3", Amount = 300m, PaymentDate = DateTime.Now.AddDays(-6), PaymentMethod = "Espèces", Reference = "REF3" };

            PaymentService.RecordPayment(payment1);
            PaymentService.RecordPayment(payment2);
            PaymentService.RecordPayment(payment3);

            // Act
            var datePayments = PaymentService.GetPaymentsByDateRange(startDate, endDate);

            // Assert
            Assert.That(datePayments.Count, Is.EqualTo(2));
            Assert.That(datePayments.All(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate), Is.True);
        }

        [Test]
        public void RecordPayment_EmptyCustomerName_ThrowsServiceException()
        {
            // Arrange
            var payment = new Payment { PaymentId = "EMPTY-001", InvoiceNumber = "INV-001", CustomerName = "", Amount = 100m, PaymentDate = DateTime.Now, PaymentMethod = "Carte", Reference = "REF" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => PaymentService.RecordPayment(payment));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void RecordPayment_NegativeAmount_ThrowsServiceException()
        {
            // Arrange
            var payment = new Payment { PaymentId = "NEG-001", InvoiceNumber = "INV-001", CustomerName = "Customer", Amount = -100m, PaymentDate = DateTime.Now, PaymentMethod = "Carte", Reference = "REF" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => PaymentService.RecordPayment(payment));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void RecordPayment_ZeroAmount_ThrowsServiceException()
        {
            // Arrange
            var payment = new Payment { PaymentId = "ZERO-001", InvoiceNumber = "INV-001", CustomerName = "Customer", Amount = 0m, PaymentDate = DateTime.Now, PaymentMethod = "Carte", Reference = "REF" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => PaymentService.RecordPayment(payment));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void RecordPayment_EmptyInvoiceNumber_ThrowsServiceException()
        {
            // Arrange
            var payment = new Payment { PaymentId = "EMPTY-INV-001", InvoiceNumber = "", CustomerName = "Customer", Amount = 100m, PaymentDate = DateTime.Now, PaymentMethod = "Carte", Reference = "REF" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => PaymentService.RecordPayment(payment));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }
    }
}