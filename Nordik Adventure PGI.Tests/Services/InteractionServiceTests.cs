using NUnit.Framework;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestFixture]
    public class InteractionServiceTests
    {
        [SetUp]
        public void Setup()
        {
            InteractionService.ResetData();
        }

        [Test]
        public void GetAllInteractions_InitialState_ReturnsTestData()
        {
            // Act
            var interactions = InteractionService.GetAllInteractions();

            // Assert
            Assert.That(interactions, Is.Not.Null);
            Assert.That(interactions.Count, Is.GreaterThan(0));
        }

        [Test]
        public void CreateInteraction_ValidInteraction_AddsToCollection()
        {
            // Arrange
            var initialCount = InteractionService.GetAllInteractions().Count;
            var newInteraction = new CustomerInteraction
            {
                InteractionId = "INT-TEST001",
                CustomerId = "CUST-001",
                CustomerName = "Test Customer",
                InteractionType = "Appel téléphonique",
                Subject = "Test Subject",
                Description = "Test Description",
                InteractionDate = DateTime.Now,
                Status = "Terminée"
            };

            // Act
            InteractionService.CreateInteraction(newInteraction);

            // Assert
            var interactions = InteractionService.GetAllInteractions();
            Assert.That(interactions.Count, Is.EqualTo(initialCount + 1));
            Assert.That(interactions.Any(i => i.InteractionId == "INT-TEST001"), Is.True);
        }

        [Test]
        public void CreateInteraction_NullInteraction_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InteractionService.CreateInteraction(null));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateInteraction_DuplicateId_ThrowsServiceException()
        {
            // Arrange
            var interaction1 = new CustomerInteraction { InteractionId = "DUP-001", CustomerId = "CUST-001", CustomerName = "Customer 1", InteractionType = "Email", Subject = "Subject 1", Description = "Description 1", InteractionDate = DateTime.Now, Status = "En cours" };
            var interaction2 = new CustomerInteraction { InteractionId = "DUP-001", CustomerId = "CUST-002", CustomerName = "Customer 2", InteractionType = "Appel", Subject = "Subject 2", Description = "Description 2", InteractionDate = DateTime.Now, Status = "Terminée" };

            // Act
            InteractionService.CreateInteraction(interaction1);

            // Assert
            var ex = Assert.Throws<ServiceException>(() => InteractionService.CreateInteraction(interaction2));
            Assert.That(ex.ErrorCode, Is.EqualTo("DUPLICATE_KEY"));
        }

        [Test]
        public void GetInteractionById_ExistingId_ReturnsInteraction()
        {
            // Arrange
            var interaction = new CustomerInteraction { InteractionId = "FIND-001", CustomerId = "CUST-001", CustomerName = "Find Customer", InteractionType = "Email", Subject = "Find Subject", Description = "Find Description", InteractionDate = DateTime.Now, Status = "En cours" };
            InteractionService.CreateInteraction(interaction);

            // Act
            var foundInteraction = InteractionService.GetInteractionById("FIND-001");

            // Assert
            Assert.That(foundInteraction, Is.Not.Null);
            Assert.That(foundInteraction.InteractionId, Is.EqualTo("FIND-001"));
            Assert.That(foundInteraction.CustomerName, Is.EqualTo("Find Customer"));
        }

        [Test]
        public void GetInteractionById_NonExistingId_ReturnsNull()
        {
            // Act
            var interaction = InteractionService.GetInteractionById("NONEXISTENT");

            // Assert
            Assert.That(interaction, Is.Null);
        }

        [Test]
        public void UpdateInteraction_ExistingInteraction_UpdatesProperties()
        {
            // Arrange
            var interaction = new CustomerInteraction { InteractionId = "UPD-001", CustomerId = "CUST-001", CustomerName = "Original Customer", InteractionType = "Email", Subject = "Original Subject", Description = "Original Description", InteractionDate = DateTime.Now, Status = "En cours" };
            InteractionService.CreateInteraction(interaction);

            // Act
            interaction.CustomerName = "Updated Customer";
            interaction.Subject = "Updated Subject";
            interaction.Status = "Terminée";
            InteractionService.UpdateInteraction(interaction);

            // Assert
            var updatedInteraction = InteractionService.GetInteractionById("UPD-001");
            Assert.That(updatedInteraction.CustomerName, Is.EqualTo("Updated Customer"));
            Assert.That(updatedInteraction.Subject, Is.EqualTo("Updated Subject"));
            Assert.That(updatedInteraction.Status, Is.EqualTo("Terminée"));
        }

        [Test]
        public void UpdateInteraction_NonExistingInteraction_ThrowsServiceException()
        {
            // Arrange
            var interaction = new CustomerInteraction { InteractionId = "NONEXISTENT", CustomerId = "CUST-001", CustomerName = "Test", InteractionType = "Email", Subject = "Subject", Description = "Description", InteractionDate = DateTime.Now, Status = "En cours" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InteractionService.UpdateInteraction(interaction));
            Assert.That(ex.ErrorCode, Is.EqualTo("NOT_FOUND"));
        }

        [Test]
        public void DeleteInteraction_ExistingInteraction_RemovesFromCollection()
        {
            // Arrange
            var interaction = new CustomerInteraction { InteractionId = "DEL-001", CustomerId = "CUST-001", CustomerName = "Delete Customer", InteractionType = "Appel", Subject = "Delete Subject", Description = "Delete Description", InteractionDate = DateTime.Now, Status = "Terminée" };
            InteractionService.CreateInteraction(interaction);
            var initialCount = InteractionService.GetAllInteractions().Count;

            // Act
            InteractionService.DeleteInteraction("DEL-001");

            // Assert
            var interactions = InteractionService.GetAllInteractions();
            Assert.That(interactions.Count, Is.EqualTo(initialCount - 1));
            Assert.That(interactions.Any(i => i.InteractionId == "DEL-001"), Is.False);
        }

        [Test]
        public void DeleteInteraction_NonExistingInteraction_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InteractionService.DeleteInteraction("NONEXISTENT"));
            Assert.That(ex.ErrorCode, Is.EqualTo("NOT_FOUND"));
        }

        [Test]
        public void GetInteractionsByCustomer_ExistingCustomer_ReturnsFilteredInteractions()
        {
            // Arrange
            var interaction1 = new CustomerInteraction { InteractionId = "CUST-INT-001", CustomerId = "TARGET-CUST", CustomerName = "Target Customer", InteractionType = "Email", Subject = "Subject 1", Description = "Description 1", InteractionDate = DateTime.Now, Status = "En cours" };
            var interaction2 = new CustomerInteraction { InteractionId = "CUST-INT-002", CustomerId = "OTHER-CUST", CustomerName = "Other Customer", InteractionType = "Appel", Subject = "Subject 2", Description = "Description 2", InteractionDate = DateTime.Now, Status = "Terminée" };
            var interaction3 = new CustomerInteraction { InteractionId = "CUST-INT-003", CustomerId = "TARGET-CUST", CustomerName = "Target Customer", InteractionType = "Réunion", Subject = "Subject 3", Description = "Description 3", InteractionDate = DateTime.Now, Status = "Planifiée" };

            InteractionService.CreateInteraction(interaction1);
            InteractionService.CreateInteraction(interaction2);
            InteractionService.CreateInteraction(interaction3);

            // Act
            var customerInteractions = InteractionService.GetInteractionsByCustomer("TARGET-CUST");

            // Assert
            Assert.That(customerInteractions.Count, Is.EqualTo(2));
            Assert.That(customerInteractions.All(i => i.CustomerId == "TARGET-CUST"), Is.True);
        }

        [Test]
        public void GetInteractionsByType_ExistingType_ReturnsFilteredInteractions()
        {
            // Arrange
            var interaction1 = new CustomerInteraction { InteractionId = "TYPE-INT-001", CustomerId = "CUST-001", CustomerName = "Customer 1", InteractionType = "Email", Subject = "Subject 1", Description = "Description 1", InteractionDate = DateTime.Now, Status = "En cours" };
            var interaction2 = new CustomerInteraction { InteractionId = "TYPE-INT-002", CustomerId = "CUST-002", CustomerName = "Customer 2", InteractionType = "Appel téléphonique", Subject = "Subject 2", Description = "Description 2", InteractionDate = DateTime.Now, Status = "Terminée" };
            var interaction3 = new CustomerInteraction { InteractionId = "TYPE-INT-003", CustomerId = "CUST-003", CustomerName = "Customer 3", InteractionType = "Email", Subject = "Subject 3", Description = "Description 3", InteractionDate = DateTime.Now, Status = "Planifiée" };

            InteractionService.CreateInteraction(interaction1);
            InteractionService.CreateInteraction(interaction2);
            InteractionService.CreateInteraction(interaction3);

            // Act
            var emailInteractions = InteractionService.GetInteractionsByType("Email");

            // Assert
            Assert.That(emailInteractions.Count, Is.EqualTo(2));
            Assert.That(emailInteractions.All(i => i.InteractionType == "Email"), Is.True);
        }

        [Test]
        public void CreateInteraction_EmptyCustomerName_ThrowsServiceException()
        {
            // Arrange
            var interaction = new CustomerInteraction { InteractionId = "EMPTY-001", CustomerId = "CUST-001", CustomerName = "", InteractionType = "Email", Subject = "Subject", Description = "Description", InteractionDate = DateTime.Now, Status = "En cours" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InteractionService.CreateInteraction(interaction));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateInteraction_EmptySubject_ThrowsServiceException()
        {
            // Arrange
            var interaction = new CustomerInteraction { InteractionId = "EMPTY-SUBJ-001", CustomerId = "CUST-001", CustomerName = "Customer", InteractionType = "Email", Subject = "", Description = "Description", InteractionDate = DateTime.Now, Status = "En cours" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InteractionService.CreateInteraction(interaction));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateInteraction_EmptyInteractionType_ThrowsServiceException()
        {
            // Arrange
            var interaction = new CustomerInteraction { InteractionId = "EMPTY-TYPE-001", CustomerId = "CUST-001", CustomerName = "Customer", InteractionType = "", Subject = "Subject", Description = "Description", InteractionDate = DateTime.Now, Status = "En cours" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InteractionService.CreateInteraction(interaction));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateInteraction_FutureInteractionDate_ThrowsServiceException()
        {
            // Arrange
            var interaction = new CustomerInteraction { InteractionId = "FUTURE-001", CustomerId = "CUST-001", CustomerName = "Customer", InteractionType = "Email", Subject = "Subject", Description = "Description", InteractionDate = DateTime.Now.AddDays(1), Status = "En cours" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => InteractionService.CreateInteraction(interaction));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }
    }
}