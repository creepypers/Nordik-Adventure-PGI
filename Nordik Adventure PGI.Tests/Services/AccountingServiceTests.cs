using NUnit.Framework;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestFixture]
    public class AccountingServiceTests
    {
        [SetUp]
        public void Setup()
        {
            AccountingService.ResetData();
        }

        [Test]
        public void GetAllEntries_InitialState_ReturnsTestData()
        {
            // Act
            var entries = AccountingService.GetAllEntries();

            // Assert
            Assert.That(entries, Is.Not.Null);
            Assert.That(entries.Count, Is.GreaterThan(0));
        }

        [Test]
        public void CreateEntry_ValidEntry_AddsToCollection()
        {
            // Arrange
            var initialCount = AccountingService.GetAllEntries().Count;
            var newEntry = new AccountingEntry
            {
                EntryId = "ACC-TEST001",
                Date = DateTime.Now,
                Description = "Test Entry",
                DebitAccount = "Banque",
                CreditAccount = "Ventes",
                Amount = 500.00m,
                Reference = "REF-001",
                EntryType = "Vente"
            };

            // Act
            AccountingService.CreateEntry(newEntry);

            // Assert
            var entries = AccountingService.GetAllEntries();
            Assert.That(entries.Count, Is.EqualTo(initialCount + 1));
            Assert.That(entries.Any(e => e.EntryId == "ACC-TEST001"), Is.True);
        }

        [Test]
        public void CreateEntry_NullEntry_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => AccountingService.CreateEntry(null));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateEntry_DuplicateId_ThrowsServiceException()
        {
            // Arrange
            var entry1 = new AccountingEntry { EntryId = "DUP-001", Date = DateTime.Now, Description = "Entry 1", DebitAccount = "Banque", CreditAccount = "Ventes", Amount = 100m, Reference = "REF1", EntryType = "Vente" };
            var entry2 = new AccountingEntry { EntryId = "DUP-001", Date = DateTime.Now, Description = "Entry 2", DebitAccount = "Caisse", CreditAccount = "Ventes", Amount = 200m, Reference = "REF2", EntryType = "Vente" };

            // Act
            AccountingService.CreateEntry(entry1);

            // Assert
            var ex = Assert.Throws<ServiceException>(() => AccountingService.CreateEntry(entry2));
            Assert.That(ex.ErrorCode, Is.EqualTo("DUPLICATE_KEY"));
        }

        [Test]
        public void GetEntryById_ExistingId_ReturnsEntry()
        {
            // Arrange
            var entry = new AccountingEntry { EntryId = "FIND-001", Date = DateTime.Now, Description = "Find Entry", DebitAccount = "Banque", CreditAccount = "Ventes", Amount = 150m, Reference = "REF-FIND", EntryType = "Vente" };
            AccountingService.CreateEntry(entry);

            // Act
            var foundEntry = AccountingService.GetEntryById("FIND-001");

            // Assert
            Assert.That(foundEntry, Is.Not.Null);
            Assert.That(foundEntry.EntryId, Is.EqualTo("FIND-001"));
            Assert.That(foundEntry.Description, Is.EqualTo("Find Entry"));
        }

        [Test]
        public void GetEntryById_NonExistingId_ReturnsNull()
        {
            // Act
            var entry = AccountingService.GetEntryById("NONEXISTENT");

            // Assert
            Assert.That(entry, Is.Null);
        }

        [Test]
        public void UpdateEntry_ExistingEntry_UpdatesProperties()
        {
            // Arrange
            var entry = new AccountingEntry { EntryId = "UPD-001", Date = DateTime.Now, Description = "Original Entry", DebitAccount = "Banque", CreditAccount = "Ventes", Amount = 100m, Reference = "REF-ORIG", EntryType = "Vente" };
            AccountingService.CreateEntry(entry);

            // Act
            entry.Description = "Updated Entry";
            entry.Amount = 200m;
            entry.DebitAccount = "Caisse";
            AccountingService.UpdateEntry(entry);

            // Assert
            var updatedEntry = AccountingService.GetEntryById("UPD-001");
            Assert.That(updatedEntry.Description, Is.EqualTo("Updated Entry"));
            Assert.That(updatedEntry.Amount, Is.EqualTo(200m));
            Assert.That(updatedEntry.DebitAccount, Is.EqualTo("Caisse"));
        }

        [Test]
        public void UpdateEntry_NonExistingEntry_ThrowsServiceException()
        {
            // Arrange
            var entry = new AccountingEntry { EntryId = "NONEXISTENT", Date = DateTime.Now, Description = "Test", DebitAccount = "Banque", CreditAccount = "Ventes", Amount = 100m, Reference = "REF", EntryType = "Vente" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => AccountingService.UpdateEntry(entry));
            Assert.That(ex.ErrorCode, Is.EqualTo("NOT_FOUND"));
        }

        [Test]
        public void DeleteEntry_ExistingEntry_RemovesFromCollection()
        {
            // Arrange
            var entry = new AccountingEntry { EntryId = "DEL-001", Date = DateTime.Now, Description = "Delete Entry", DebitAccount = "Banque", CreditAccount = "Ventes", Amount = 100m, Reference = "REF-DEL", EntryType = "Vente" };
            AccountingService.CreateEntry(entry);
            var initialCount = AccountingService.GetAllEntries().Count;

            // Act
            AccountingService.DeleteEntry("DEL-001");

            // Assert
            var entries = AccountingService.GetAllEntries();
            Assert.That(entries.Count, Is.EqualTo(initialCount - 1));
            Assert.That(entries.Any(e => e.EntryId == "DEL-001"), Is.False);
        }

        [Test]
        public void DeleteEntry_NonExistingEntry_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => AccountingService.DeleteEntry("NONEXISTENT"));
            Assert.That(ex.ErrorCode, Is.EqualTo("NOT_FOUND"));
        }

        [Test]
        public void GetEntriesByType_ExistingType_ReturnsFilteredEntries()
        {
            // Arrange
            var entry1 = new AccountingEntry { EntryId = "TYPE-001", Date = DateTime.Now, Description = "Sale Entry 1", DebitAccount = "Banque", CreditAccount = "Ventes", Amount = 100m, Reference = "REF1", EntryType = "Vente" };
            var entry2 = new AccountingEntry { EntryId = "TYPE-002", Date = DateTime.Now, Description = "Payment Entry", DebitAccount = "Banque", CreditAccount = "Clients", Amount = 200m, Reference = "REF2", EntryType = "Paiement" };
            var entry3 = new AccountingEntry { EntryId = "TYPE-003", Date = DateTime.Now, Description = "Sale Entry 2", DebitAccount = "Caisse", CreditAccount = "Ventes", Amount = 300m, Reference = "REF3", EntryType = "Vente" };

            AccountingService.CreateEntry(entry1);
            AccountingService.CreateEntry(entry2);
            AccountingService.CreateEntry(entry3);

            // Act
            var saleEntries = AccountingService.GetEntriesByType("Vente");

            // Assert
            Assert.That(saleEntries.Count, Is.EqualTo(2));
            Assert.That(saleEntries.All(e => e.EntryType == "Vente"), Is.True);
        }

        [Test]
        public void GetEntriesByDateRange_ValidRange_ReturnsFilteredEntries()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-10);
            var endDate = DateTime.Now.AddDays(-5);
            
            var entry1 = new AccountingEntry { EntryId = "DATE-001", Date = DateTime.Now.AddDays(-7), Description = "Entry 1", DebitAccount = "Banque", CreditAccount = "Ventes", Amount = 100m, Reference = "REF1", EntryType = "Vente" };
            var entry2 = new AccountingEntry { EntryId = "DATE-002", Date = DateTime.Now.AddDays(-15), Description = "Entry 2", DebitAccount = "Banque", CreditAccount = "Ventes", Amount = 200m, Reference = "REF2", EntryType = "Vente" };
            var entry3 = new AccountingEntry { EntryId = "DATE-003", Date = DateTime.Now.AddDays(-6), Description = "Entry 3", DebitAccount = "Banque", CreditAccount = "Ventes", Amount = 300m, Reference = "REF3", EntryType = "Vente" };

            AccountingService.CreateEntry(entry1);
            AccountingService.CreateEntry(entry2);
            AccountingService.CreateEntry(entry3);

            // Act
            var dateEntries = AccountingService.GetEntriesByDateRange(startDate, endDate);

            // Assert
            Assert.That(dateEntries.Count, Is.EqualTo(2));
            Assert.That(dateEntries.All(e => e.Date >= startDate && e.Date <= endDate), Is.True);
        }

        [Test]
        public void CalculateBalance_WithEntries_ReturnsCorrectBalance()
        {
            // Arrange
            AccountingService.ResetData(); // Start with clean data
            var entry1 = new AccountingEntry { EntryId = "BAL-001", Date = DateTime.Now, Description = "Credit Entry", DebitAccount = "Banque", CreditAccount = "Ventes", Amount = 1000m, Reference = "REF1", EntryType = "Vente" };
            var entry2 = new AccountingEntry { EntryId = "BAL-002", Date = DateTime.Now, Description = "Debit Entry", DebitAccount = "Achats", CreditAccount = "Banque", Amount = 300m, Reference = "REF2", EntryType = "Achat" };

            AccountingService.CreateEntry(entry1);
            AccountingService.CreateEntry(entry2);

            // Act
            var balance = AccountingService.CalculateBalance();

            // Assert - Balance should be positive (more credits than debits to Banque)
            Assert.That(balance, Is.GreaterThan(0));
        }

        [Test]
        public void CreateEntryFromSale_ValidSale_CreatesAccountingEntry()
        {
            // Arrange
            var sale = new Sale
            {
                SaleId = "SALE-ACC-001",
                CustomerName = "Test Customer",
                SaleDate = DateTime.Now,
                TotalAmount = 500m,
                Status = "Confirmée"
            };

            // Act
            var entry = AccountingService.CreateEntryFromSale(sale);

            // Assert
            Assert.That(entry, Is.Not.Null);
            Assert.That(entry.Amount, Is.EqualTo(sale.TotalAmount));
            Assert.That(entry.Date.Date, Is.EqualTo(sale.SaleDate.Date));
            Assert.That(entry.EntryType, Is.EqualTo("Vente"));
            Assert.That(entry.Reference, Contains.Substring(sale.SaleId));
        }

        [Test]
        public void CreateEntryFromSale_NullSale_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => AccountingService.CreateEntryFromSale(null));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateEntryFromPayment_ValidPayment_CreatesAccountingEntry()
        {
            // Arrange
            var payment = new Payment
            {
                PaymentId = "PAY-ACC-001",
                InvoiceNumber = "INV-001",
                CustomerName = "Test Customer",
                Amount = 300m,
                PaymentDate = DateTime.Now,
                PaymentMethod = "Virement bancaire",
                Reference = "REF-PAY-001"
            };

            // Act
            var entry = AccountingService.CreateEntryFromPayment(payment);

            // Assert
            Assert.That(entry, Is.Not.Null);
            Assert.That(entry.Amount, Is.EqualTo(payment.Amount));
            Assert.That(entry.Date.Date, Is.EqualTo(payment.PaymentDate.Date));
            Assert.That(entry.EntryType, Is.EqualTo("Paiement"));
            Assert.That(entry.Reference, Contains.Substring(payment.PaymentId));
        }

        [Test]
        public void CreateEntryFromPayment_NullPayment_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => AccountingService.CreateEntryFromPayment(null));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateEntry_EmptyDescription_ThrowsServiceException()
        {
            // Arrange
            var entry = new AccountingEntry { EntryId = "EMPTY-DESC-001", Date = DateTime.Now, Description = "", DebitAccount = "Banque", CreditAccount = "Ventes", Amount = 100m, Reference = "REF", EntryType = "Vente" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => AccountingService.CreateEntry(entry));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateEntry_NegativeAmount_ThrowsServiceException()
        {
            // Arrange
            var entry = new AccountingEntry { EntryId = "NEG-001", Date = DateTime.Now, Description = "Negative Entry", DebitAccount = "Banque", CreditAccount = "Ventes", Amount = -100m, Reference = "REF", EntryType = "Vente" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => AccountingService.CreateEntry(entry));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateEntry_EmptyDebitAccount_ThrowsServiceException()
        {
            // Arrange
            var entry = new AccountingEntry { EntryId = "EMPTY-DEBIT-001", Date = DateTime.Now, Description = "Entry", DebitAccount = "", CreditAccount = "Ventes", Amount = 100m, Reference = "REF", EntryType = "Vente" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => AccountingService.CreateEntry(entry));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateEntry_EmptyCreditAccount_ThrowsServiceException()
        {
            // Arrange
            var entry = new AccountingEntry { EntryId = "EMPTY-CREDIT-001", Date = DateTime.Now, Description = "Entry", DebitAccount = "Banque", CreditAccount = "", Amount = 100m, Reference = "REF", EntryType = "Vente" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => AccountingService.CreateEntry(entry));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }
    }
}