using NUnit.Framework;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestFixture]
    public class MarketingCampaignServiceTests
    {
        [SetUp]
        public void Setup()
        {
            MarketingCampaignService.ResetData();
        }

        [Test]
        public void GetAllCampaigns_InitialState_ReturnsTestData()
        {
            // Act
            var campaigns = MarketingCampaignService.GetAllCampaigns();

            // Assert
            Assert.That(campaigns, Is.Not.Null);
            Assert.That(campaigns.Count, Is.GreaterThan(0));
        }

        [Test]
        public void CreateCampaign_ValidCampaign_AddsToCollection()
        {
            // Arrange
            var initialCount = MarketingCampaignService.GetAllCampaigns().Count;
            var newCampaign = new MarketingCampaign
            {
                CampaignId = "CAMP-TEST001",
                Name = "Test Campaign",
                Description = "Test Description",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                Budget = 5000.00m,
                Status = "Planifiée",
                Type = "Email",
                TargetCustomers = new List<string> { "Customer1", "Customer2" },
                CreatedBy = "TestUser"
            };

            // Act
            MarketingCampaignService.CreateCampaign(newCampaign);

            // Assert
            var campaigns = MarketingCampaignService.GetAllCampaigns();
            Assert.That(campaigns.Count, Is.EqualTo(initialCount + 1));
            Assert.That(campaigns.Any(c => c.CampaignId == "CAMP-TEST001"), Is.True);
        }

        [Test]
        public void CreateCampaign_NullCampaign_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.CreateCampaign(null));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateCampaign_DuplicateId_ThrowsServiceException()
        {
            // Arrange
            var campaign1 = new MarketingCampaign { CampaignId = "DUP-001", Name = "Campaign 1", Description = "Description 1", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 1000m, Status = "Planifiée", Type = "Email", TargetCustomers = new List<string>(), CreatedBy = "User1" };
            var campaign2 = new MarketingCampaign { CampaignId = "DUP-001", Name = "Campaign 2", Description = "Description 2", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 2000m, Status = "Active", Type = "Publicité", TargetCustomers = new List<string>(), CreatedBy = "User2" };

            // Act
            MarketingCampaignService.CreateCampaign(campaign1);

            // Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.CreateCampaign(campaign2));
            Assert.That(ex.ErrorCode, Is.EqualTo("DUPLICATE_KEY"));
        }

        [Test]
        public void GetCampaignById_ExistingId_ReturnsCampaign()
        {
            // Arrange
            var campaign = new MarketingCampaign { CampaignId = "FIND-001", Name = "Find Campaign", Description = "Find Description", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 1500m, Status = "Planifiée", Type = "Email", TargetCustomers = new List<string>(), CreatedBy = "FindUser" };
            MarketingCampaignService.CreateCampaign(campaign);

            // Act
            var foundCampaign = MarketingCampaignService.GetCampaignById("FIND-001");

            // Assert
            Assert.That(foundCampaign, Is.Not.Null);
            Assert.That(foundCampaign.CampaignId, Is.EqualTo("FIND-001"));
            Assert.That(foundCampaign.Name, Is.EqualTo("Find Campaign"));
        }

        [Test]
        public void GetCampaignById_NonExistingId_ReturnsNull()
        {
            // Act
            var campaign = MarketingCampaignService.GetCampaignById("NONEXISTENT");

            // Assert
            Assert.That(campaign, Is.Null);
        }

        [Test]
        public void UpdateCampaign_ExistingCampaign_UpdatesProperties()
        {
            // Arrange
            var campaign = new MarketingCampaign { CampaignId = "UPD-001", Name = "Original Campaign", Description = "Original Description", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 1000m, Status = "Planifiée", Type = "Email", TargetCustomers = new List<string>(), CreatedBy = "OriginalUser" };
            MarketingCampaignService.CreateCampaign(campaign);

            // Act
            campaign.Name = "Updated Campaign";
            campaign.Budget = 2000m;
            campaign.Status = "Active";
            MarketingCampaignService.UpdateCampaign(campaign);

            // Assert
            var updatedCampaign = MarketingCampaignService.GetCampaignById("UPD-001");
            Assert.That(updatedCampaign.Name, Is.EqualTo("Updated Campaign"));
            Assert.That(updatedCampaign.Budget, Is.EqualTo(2000m));
            Assert.That(updatedCampaign.Status, Is.EqualTo("Active"));
        }

        [Test]
        public void UpdateCampaign_NonExistingCampaign_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign { CampaignId = "NONEXISTENT", Name = "Test", Description = "Test", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 1000m, Status = "Planifiée", Type = "Email", TargetCustomers = new List<string>(), CreatedBy = "TestUser" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.UpdateCampaign(campaign));
            Assert.That(ex.ErrorCode, Is.EqualTo("NOT_FOUND"));
        }

        [Test]
        public void DeleteCampaign_ExistingCampaign_RemovesFromCollection()
        {
            // Arrange
            var campaign = new MarketingCampaign { CampaignId = "DEL-001", Name = "Delete Campaign", Description = "Delete Description", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 1000m, Status = "Planifiée", Type = "Email", TargetCustomers = new List<string>(), CreatedBy = "DeleteUser" };
            MarketingCampaignService.CreateCampaign(campaign);
            var initialCount = MarketingCampaignService.GetAllCampaigns().Count;

            // Act
            MarketingCampaignService.DeleteCampaign("DEL-001");

            // Assert
            var campaigns = MarketingCampaignService.GetAllCampaigns();
            Assert.That(campaigns.Count, Is.EqualTo(initialCount - 1));
            Assert.That(campaigns.Any(c => c.CampaignId == "DEL-001"), Is.False);
        }

        [Test]
        public void DeleteCampaign_NonExistingCampaign_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.DeleteCampaign("NONEXISTENT"));
            Assert.That(ex.ErrorCode, Is.EqualTo("NOT_FOUND"));
        }

        [Test]
        public void GetActiveCampaigns_HasActiveCampaigns_ReturnsActiveOnly()
        {
            // Arrange
            var activeCampaign = new MarketingCampaign { CampaignId = "ACTIVE-001", Name = "Active Campaign", Description = "Active Description", StartDate = DateTime.Now.AddDays(-5), EndDate = DateTime.Now.AddDays(25), Budget = 1000m, Status = "Active", Type = "Email", TargetCustomers = new List<string>(), CreatedBy = "User1" };
            var plannedCampaign = new MarketingCampaign { CampaignId = "PLANNED-001", Name = "Planned Campaign", Description = "Planned Description", StartDate = DateTime.Now.AddDays(5), EndDate = DateTime.Now.AddDays(35), Budget = 2000m, Status = "Planifiée", Type = "Publicité", TargetCustomers = new List<string>(), CreatedBy = "User2" };
            var completedCampaign = new MarketingCampaign { CampaignId = "COMPLETED-001", Name = "Completed Campaign", Description = "Completed Description", StartDate = DateTime.Now.AddDays(-35), EndDate = DateTime.Now.AddDays(-5), Budget = 1500m, Status = "Terminée", Type = "Événement", TargetCustomers = new List<string>(), CreatedBy = "User3" };

            MarketingCampaignService.CreateCampaign(activeCampaign);
            MarketingCampaignService.CreateCampaign(plannedCampaign);
            MarketingCampaignService.CreateCampaign(completedCampaign);

            // Act
            var activeCampaigns = MarketingCampaignService.GetActiveCampaigns();

            // Assert
            Assert.That(activeCampaigns.Any(c => c.CampaignId == "ACTIVE-001"), Is.True);
            Assert.That(activeCampaigns.Any(c => c.CampaignId == "PLANNED-001"), Is.False);
            Assert.That(activeCampaigns.Any(c => c.CampaignId == "COMPLETED-001"), Is.False);
        }

        [Test]
        public void GetCampaignsByStatus_ExistingStatus_ReturnsFilteredCampaigns()
        {
            // Arrange
            var campaign1 = new MarketingCampaign { CampaignId = "STATUS-001", Name = "Campaign 1", Description = "Description 1", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 1000m, Status = "Planifiée", Type = "Email", TargetCustomers = new List<string>(), CreatedBy = "User1" };
            var campaign2 = new MarketingCampaign { CampaignId = "STATUS-002", Name = "Campaign 2", Description = "Description 2", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 2000m, Status = "Active", Type = "Publicité", TargetCustomers = new List<string>(), CreatedBy = "User2" };
            var campaign3 = new MarketingCampaign { CampaignId = "STATUS-003", Name = "Campaign 3", Description = "Description 3", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 1500m, Status = "Planifiée", Type = "Événement", TargetCustomers = new List<string>(), CreatedBy = "User3" };

            MarketingCampaignService.CreateCampaign(campaign1);
            MarketingCampaignService.CreateCampaign(campaign2);
            MarketingCampaignService.CreateCampaign(campaign3);

            // Act
            var plannedCampaigns = MarketingCampaignService.GetCampaignsByStatus("Planifiée");

            // Assert
            Assert.That(plannedCampaigns.Count, Is.EqualTo(2));
            Assert.That(plannedCampaigns.All(c => c.Status == "Planifiée"), Is.True);
        }

        [Test]
        public void CreateCampaign_EmptyName_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign { CampaignId = "EMPTY-NAME-001", Name = "", Description = "Description", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 1000m, Status = "Planifiée", Type = "Email", TargetCustomers = new List<string>(), CreatedBy = "User" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.CreateCampaign(campaign));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateCampaign_NegativeBudget_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign { CampaignId = "NEG-BUDGET-001", Name = "Campaign", Description = "Description", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = -1000m, Status = "Planifiée", Type = "Email", TargetCustomers = new List<string>(), CreatedBy = "User" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.CreateCampaign(campaign));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateCampaign_EndDateBeforeStartDate_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign { CampaignId = "INVALID-DATE-001", Name = "Campaign", Description = "Description", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(-1), Budget = 1000m, Status = "Planifiée", Type = "Email", TargetCustomers = new List<string>(), CreatedBy = "User" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.CreateCampaign(campaign));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateCampaign_EmptyCreatedBy_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign { CampaignId = "EMPTY-CREATOR-001", Name = "Campaign", Description = "Description", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 1000m, Status = "Planifiée", Type = "Email", TargetCustomers = new List<string>(), CreatedBy = "" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.CreateCampaign(campaign));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateCampaign_InvalidStatus_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign { CampaignId = "INVALID-STATUS-001", Name = "Campaign", Description = "Description", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 1000m, Status = "InvalidStatus", Type = "Email", TargetCustomers = new List<string>(), CreatedBy = "User" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.CreateCampaign(campaign));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateCampaign_InvalidType_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign { CampaignId = "INVALID-TYPE-001", Name = "Campaign", Description = "Description", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30), Budget = 1000m, Status = "Planifiée", Type = "InvalidType", TargetCustomers = new List<string>(), CreatedBy = "User" };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.CreateCampaign(campaign));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void UpdateCampaign_TerminatedCampaign_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign 
            { 
                CampaignId = "TERMINATED-001", 
                Name = "Terminated Campaign", 
                Description = "Description", 
                StartDate = DateTime.Now.AddDays(-30), 
                EndDate = DateTime.Now.AddDays(-1), 
                Budget = 1000m, 
                Status = "Terminée", 
                Type = "Email", 
                TargetCustomers = new List<string>(), 
                CreatedBy = "User" 
            };
            MarketingCampaignService.CreateCampaign(campaign);

            // Act & Assert
            campaign.Name = "Updated Name";
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.UpdateCampaign(campaign));
            Assert.That(ex.ErrorCode, Is.EqualTo("BUSINESS_RULE_VIOLATION"));
            Assert.That(ex.Message, Does.Contain("terminée ne peut pas être modifiée"));
        }

        [Test]
        public void UpdateCampaign_ArchivedCampaign_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign 
            { 
                CampaignId = "ARCHIVED-001", 
                Name = "Archived Campaign", 
                Description = "Description", 
                StartDate = DateTime.Now.AddDays(-30), 
                EndDate = DateTime.Now.AddDays(-1), 
                Budget = 1000m, 
                Status = "Terminée", 
                Type = "Email", 
                TargetCustomers = new List<string>(), 
                CreatedBy = "User",
                IsArchived = true,
                ArchivedDate = DateTime.Now.AddDays(-5)
            };
            MarketingCampaignService.CreateCampaign(campaign);

            // Act & Assert
            campaign.Name = "Updated Name";
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.UpdateCampaign(campaign));
            Assert.That(ex.ErrorCode, Is.EqualTo("BUSINESS_RULE_VIOLATION"));
            Assert.That(ex.Message, Does.Contain("archivée ne peut pas être modifiée"));
        }

        [Test]
        public void CalculateResponseRate_TerminatedCampaign_CalculatesCorrectly()
        {
            // Arrange
            var campaign = new MarketingCampaign 
            { 
                CampaignId = "RESPONSE-001", 
                Name = "Response Campaign", 
                Description = "Description", 
                StartDate = DateTime.Now.AddDays(-30), 
                EndDate = DateTime.Now.AddDays(-1), 
                Budget = 1000m, 
                Status = "Terminée", 
                Type = "Email", 
                TargetCustomers = new List<string> { "Customer1", "Customer2", "Customer3" }, 
                CreatedBy = "User",
                TotalSent = 100,
                TotalResponses = 15
            };

            // Act
            MarketingCampaignService.CalculateResponseRate(campaign);

            // Assert
            Assert.That(campaign.ResponseRate, Is.EqualTo(15.0m));
        }

        [Test]
        public void CalculateResponseRate_NonTerminatedCampaign_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign 
            { 
                CampaignId = "ACTIVE-RESPONSE-001", 
                Name = "Active Campaign", 
                Description = "Description", 
                StartDate = DateTime.Now.AddDays(-5), 
                EndDate = DateTime.Now.AddDays(25), 
                Budget = 1000m, 
                Status = "Active", 
                Type = "Email", 
                TargetCustomers = new List<string>(), 
                CreatedBy = "User" 
            };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.CalculateResponseRate(campaign));
            Assert.That(ex.ErrorCode, Is.EqualTo("BUSINESS_RULE_VIOLATION"));
        }

        [Test]
        public void ArchiveCampaign_TerminatedCampaign_ArchivesSuccessfully()
        {
            // Arrange
            var campaign = new MarketingCampaign 
            { 
                CampaignId = "ARCHIVE-001", 
                Name = "Archive Campaign", 
                Description = "Description", 
                StartDate = DateTime.Now.AddDays(-30), 
                EndDate = DateTime.Now.AddDays(-1), 
                Budget = 1000m, 
                Status = "Terminée", 
                Type = "Email", 
                TargetCustomers = new List<string>(), 
                CreatedBy = "User" 
            };
            MarketingCampaignService.CreateCampaign(campaign);

            // Act
            MarketingCampaignService.ArchiveCampaign("ARCHIVE-001");

            // Assert
            var archivedCampaign = MarketingCampaignService.GetCampaignById("ARCHIVE-001");
            Assert.That(archivedCampaign.IsArchived, Is.True);
            Assert.That(archivedCampaign.ArchivedDate, Is.Not.Null);
            Assert.That(archivedCampaign.ArchivedDate.Value.Date, Is.EqualTo(DateTime.Now.Date));
        }

        [Test]
        public void ArchiveCampaign_NonTerminatedCampaign_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign 
            { 
                CampaignId = "ACTIVE-ARCHIVE-001", 
                Name = "Active Campaign", 
                Description = "Description", 
                StartDate = DateTime.Now.AddDays(-5), 
                EndDate = DateTime.Now.AddDays(25), 
                Budget = 1000m, 
                Status = "Active", 
                Type = "Email", 
                TargetCustomers = new List<string>(), 
                CreatedBy = "User" 
            };
            MarketingCampaignService.CreateCampaign(campaign);

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.ArchiveCampaign("ACTIVE-ARCHIVE-001"));
            Assert.That(ex.ErrorCode, Is.EqualTo("BUSINESS_RULE_VIOLATION"));
        }

        [Test]
        public void GetArchivedCampaigns_HasArchivedCampaigns_ReturnsArchivedOnly()
        {
            // Arrange
            var activeCampaign = new MarketingCampaign 
            { 
                CampaignId = "ACTIVE-002", 
                Name = "Active Campaign", 
                Description = "Description", 
                StartDate = DateTime.Now.AddDays(-5), 
                EndDate = DateTime.Now.AddDays(25), 
                Budget = 1000m, 
                Status = "Active", 
                Type = "Email", 
                TargetCustomers = new List<string>(), 
                CreatedBy = "User" 
            };
            
            var archivedCampaign = new MarketingCampaign 
            { 
                CampaignId = "ARCHIVED-002", 
                Name = "Archived Campaign", 
                Description = "Description", 
                StartDate = DateTime.Now.AddDays(-30), 
                EndDate = DateTime.Now.AddDays(-1), 
                Budget = 1000m, 
                Status = "Terminée", 
                Type = "Email", 
                TargetCustomers = new List<string>(), 
                CreatedBy = "User",
                IsArchived = true,
                ArchivedDate = DateTime.Now.AddDays(-5)
            };

            MarketingCampaignService.CreateCampaign(activeCampaign);
            MarketingCampaignService.CreateCampaign(archivedCampaign);

            // Act
            var archivedCampaigns = MarketingCampaignService.GetArchivedCampaigns();

            // Assert
            Assert.That(archivedCampaigns.Any(c => c.CampaignId == "ARCHIVED-002"), Is.True);
            Assert.That(archivedCampaigns.Any(c => c.CampaignId == "ACTIVE-002"), Is.False);
        }

        [Test]
        public void UpdateCampaignResponseData_ValidData_UpdatesCorrectly()
        {
            // Arrange
            var campaign = new MarketingCampaign 
            { 
                CampaignId = "RESPONSE-DATA-001", 
                Name = "Response Data Campaign", 
                Description = "Description", 
                StartDate = DateTime.Now.AddDays(-10), 
                EndDate = DateTime.Now.AddDays(20), 
                Budget = 1000m, 
                Status = "Active", 
                Type = "Email", 
                TargetCustomers = new List<string>(), 
                CreatedBy = "User" 
            };
            MarketingCampaignService.CreateCampaign(campaign);

            // Act
            MarketingCampaignService.UpdateCampaignResponseData("RESPONSE-DATA-001", 200, 30);

            // Assert
            var updatedCampaign = MarketingCampaignService.GetCampaignById("RESPONSE-DATA-001");
            Assert.That(updatedCampaign.TotalSent, Is.EqualTo(200));
            Assert.That(updatedCampaign.TotalResponses, Is.EqualTo(30));
            Assert.That(updatedCampaign.ResponseRate, Is.EqualTo(15.0m));
        }

        [Test]
        public void UpdateCampaignResponseData_ResponsesExceedSent_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign 
            { 
                CampaignId = "INVALID-RESPONSE-001", 
                Name = "Invalid Response Campaign", 
                Description = "Description", 
                StartDate = DateTime.Now.AddDays(-10), 
                EndDate = DateTime.Now.AddDays(20), 
                Budget = 1000m, 
                Status = "Active", 
                Type = "Email", 
                TargetCustomers = new List<string>(), 
                CreatedBy = "User" 
            };
            MarketingCampaignService.CreateCampaign(campaign);

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.UpdateCampaignResponseData("INVALID-RESPONSE-001", 100, 150));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateCampaign_EventTooSoon_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign 
            { 
                CampaignId = "EVENT-SOON-001", 
                Name = "Event Too Soon", 
                Description = "Description", 
                StartDate = DateTime.Now.AddDays(3), 
                EndDate = DateTime.Now.AddDays(4), 
                Budget = 1000m, 
                Status = "Planifiée", 
                Type = "Événement", 
                TargetCustomers = new List<string>(), 
                CreatedBy = "User" 
            };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.CreateCampaign(campaign));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
            Assert.That(ex.Message, Does.Contain("7 jours à l'avance"));
        }

        [Test]
        public void CreateCampaign_EmailTooLong_ThrowsServiceException()
        {
            // Arrange
            var campaign = new MarketingCampaign 
            { 
                CampaignId = "EMAIL-LONG-001", 
                Name = "Email Too Long", 
                Description = "Description", 
                StartDate = DateTime.Now.AddDays(10), 
                EndDate = DateTime.Now.AddDays(100), 
                Budget = 1000m, 
                Status = "Planifiée", 
                Type = "Email", 
                TargetCustomers = new List<string>(), 
                CreatedBy = "User" 
            };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => MarketingCampaignService.CreateCampaign(campaign));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
            Assert.That(ex.Message, Does.Contain("90 jours"));
        }
    }
}