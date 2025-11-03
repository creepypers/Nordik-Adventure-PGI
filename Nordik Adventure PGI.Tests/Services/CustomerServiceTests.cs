using NUnit.Framework;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestFixture]
    public class CustomerServiceTests
    {
        [Test]
        public void GetAllCustomers_ReturnsCustomerList()
        {
            // Act
            var customers = CustomerService.GetAllCustomers();

            // Assert
            Assert.That(customers, Is.Not.Null);
            Assert.That(customers, Is.InstanceOf<List<Customer>>());
        }

        [Test]
        public void GetCustomerById_WithValidId_ReturnsCustomer()
        {
            // Arrange
            var allCustomers = CustomerService.GetAllCustomers();
            if (allCustomers.Count > 0)
            {
                var firstCustomer = allCustomers.First();

                // Act
                var foundCustomer = CustomerService.GetCustomerById(firstCustomer.CustomerId);

                // Assert
                Assert.That(foundCustomer, Is.Not.Null);
                Assert.That(foundCustomer.CustomerId, Is.EqualTo(firstCustomer.CustomerId));
            }
        }

        [Test]
        public void GetCustomerById_WithInvalidId_ReturnsNull()
        {
            // Act
            var foundCustomer = CustomerService.GetCustomerById("INVALID-ID-12345");

            // Assert
            Assert.That(foundCustomer, Is.Null);
        }

        [Test]
        public void GetCustomerByName_WithValidName_ReturnsCustomer()
        {
            // Arrange
            var allCustomers = CustomerService.GetAllCustomers();
            if (allCustomers.Count > 0)
            {
                var firstCustomer = allCustomers.First();

                // Act
                var foundCustomer = CustomerService.GetCustomerByName(firstCustomer.Name);

                // Assert
                Assert.That(foundCustomer, Is.Not.Null);
                Assert.That(foundCustomer.Name, Is.EqualTo(firstCustomer.Name));
            }
        }

        [Test]
        public void GetCustomerByName_WithInvalidName_ReturnsNull()
        {
            // Act
            var foundCustomer = CustomerService.GetCustomerByName("Invalid Customer Name 12345");

            // Assert
            Assert.That(foundCustomer, Is.Null);
        }

        [Test]
        public void AddCustomer_WithValidCustomer_AddsSuccessfully()
        {
            // Arrange
            var initialCount = CustomerService.GetAllCustomers().Count;
            var newCustomer = new Customer
            {
                CustomerId = "TEST-CUST-001",
                Name = "Test Customer",
                Company = "Test Company",
                Email = "test@example.com",
                Phone = "123-456-7890",
                Address = "123 Test Street",
                City = "Test City",
                Province = "QC",
                PostalCode = "H1H 1H1",
                Country = "Canada"
            };

            // Act
            CustomerService.AddCustomer(newCustomer);

            // Assert
            var updatedCount = CustomerService.GetAllCustomers().Count;
            Assert.That(updatedCount, Is.EqualTo(initialCount + 1));
            
            var addedCustomer = CustomerService.GetCustomerById("TEST-CUST-001");
            Assert.That(addedCustomer, Is.Not.Null);
            Assert.That(addedCustomer.Name, Is.EqualTo("Test Customer"));
        }

        [Test]
        public void AddCustomer_WithNullCustomer_ThrowsException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => CustomerService.AddCustomer(null));
        }

        [Test]
        public void UpdateCustomer_WithValidCustomer_UpdatesSuccessfully()
        {
            // Arrange
            var allCustomers = CustomerService.GetAllCustomers();
            if (allCustomers.Count > 0)
            {
                var customerToUpdate = allCustomers.First();
                var originalName = customerToUpdate.Name;
                customerToUpdate.Name = "Updated Customer Name";

                // Act
                CustomerService.UpdateCustomer(customerToUpdate);

                // Assert
                var updatedCustomer = CustomerService.GetCustomerById(customerToUpdate.CustomerId);
                Assert.That(updatedCustomer, Is.Not.Null);
                Assert.That(updatedCustomer.Name, Is.EqualTo("Updated Customer Name"));
                
                // Restore original name
                customerToUpdate.Name = originalName;
                CustomerService.UpdateCustomer(customerToUpdate);
            }
        }

        [Test]
        public void DeleteCustomer_WithValidId_DeletesSuccessfully()
        {
            // Arrange - First add a test customer
            var testCustomer = new Customer
            {
                CustomerId = "DELETE-TEST-001",
                Name = "Customer to Delete",
                Email = "delete@test.com",
                Phone = "123-456-7890",
                Address = "123 Delete Street",
                Type = CustomerType.Particulier,
                Status = CustomerStatus.Prospect
            };
            CustomerService.AddCustomer(testCustomer);

            // Act
            CustomerService.DeleteCustomer("DELETE-TEST-001");

            // Assert
            var deletedCustomer = CustomerService.GetCustomerById("DELETE-TEST-001");
            Assert.That(deletedCustomer, Is.Null);
        }

        // Tests for new status management functionality

        [Test]
        public void ValidateCustomerType_WithValidType_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => CustomerService.ValidateCustomerType(CustomerType.Particulier));
            Assert.DoesNotThrow(() => CustomerService.ValidateCustomerType(CustomerType.Entreprise));
        }

        [Test]
        public void ValidateUniqueEmail_WithUniqueEmail_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => CustomerService.ValidateUniqueEmail("unique@test.com"));
        }

        [Test]
        public void ValidateUniqueEmail_WithDuplicateEmail_ThrowsException()
        {
            // Arrange
            var existingCustomers = CustomerService.GetAllCustomers();
            if (existingCustomers.Count > 0)
            {
                var existingEmail = existingCustomers.First().Email;

                // Act & Assert
                Assert.Throws<InvalidOperationException>(() => 
                    CustomerService.ValidateUniqueEmail(existingEmail));
            }
        }

        [Test]
        public void CanCreateOrder_WithActiveCustomer_ReturnsTrue()
        {
            // Arrange
            var activeCustomers = CustomerService.GetCustomersByStatus(CustomerStatus.Actif);
            if (activeCustomers.Count > 0)
            {
                var activeCustomer = activeCustomers.First();

                // Act
                var canOrder = CustomerService.CanCreateOrder(activeCustomer.CustomerId);

                // Assert
                Assert.That(canOrder, Is.True);
            }
        }

        [Test]
        public void CanCreateOrder_WithProspectCustomer_ReturnsFalse()
        {
            // Arrange
            var prospectCustomers = CustomerService.GetCustomersByStatus(CustomerStatus.Prospect);
            if (prospectCustomers.Count > 0)
            {
                var prospectCustomer = prospectCustomers.First();

                // Act
                var canOrder = CustomerService.CanCreateOrder(prospectCustomer.CustomerId);

                // Assert
                Assert.That(canOrder, Is.False);
            }
        }

        [Test]
        public void CanCreateOrder_WithInactiveCustomer_ReturnsFalse()
        {
            // Arrange
            var inactiveCustomers = CustomerService.GetCustomersByStatus(CustomerStatus.Inactif);
            if (inactiveCustomers.Count > 0)
            {
                var inactiveCustomer = inactiveCustomers.First();

                // Act
                var canOrder = CustomerService.CanCreateOrder(inactiveCustomer.CustomerId);

                // Assert
                Assert.That(canOrder, Is.False);
            }
        }

        [Test]
        public void ProcessFirstOrder_WithProspectCustomer_ChangesToActive()
        {
            // Arrange
            var testCustomer = new Customer
            {
                CustomerId = "PROSPECT-TEST-001",
                Name = "Prospect Test Customer",
                Email = "prospect@test.com",
                Phone = "123-456-7890",
                Address = "123 Prospect Street",
                Type = CustomerType.Particulier,
                Status = CustomerStatus.Prospect
            };
            CustomerService.AddCustomer(testCustomer);

            // Act
            CustomerService.ProcessFirstOrder("PROSPECT-TEST-001");

            // Assert
            var updatedCustomer = CustomerService.GetCustomerById("PROSPECT-TEST-001");
            Assert.That(updatedCustomer, Is.Not.Null);
            Assert.That(updatedCustomer.Status, Is.EqualTo(CustomerStatus.Actif));

            // Cleanup
            CustomerService.DeleteCustomer("PROSPECT-TEST-001");
        }

        [Test]
        public void UpdateCustomerStatus_WithValidCustomer_UpdatesStatus()
        {
            // Arrange
            var testCustomer = new Customer
            {
                CustomerId = "STATUS-TEST-001",
                Name = "Status Test Customer",
                Email = "status@test.com",
                Phone = "123-456-7890",
                Address = "123 Status Street",
                Type = CustomerType.Particulier,
                Status = CustomerStatus.Prospect
            };
            CustomerService.AddCustomer(testCustomer);

            // Act
            CustomerService.UpdateCustomerStatus("STATUS-TEST-001", CustomerStatus.Actif);

            // Assert
            var updatedCustomer = CustomerService.GetCustomerById("STATUS-TEST-001");
            Assert.That(updatedCustomer, Is.Not.Null);
            Assert.That(updatedCustomer.Status, Is.EqualTo(CustomerStatus.Actif));

            // Cleanup
            CustomerService.DeleteCustomer("STATUS-TEST-001");
        }

        [Test]
        public void GetCustomersByStatus_WithValidStatus_ReturnsFilteredList()
        {
            // Act
            var activeCustomers = CustomerService.GetCustomersByStatus(CustomerStatus.Actif);
            var prospectCustomers = CustomerService.GetCustomersByStatus(CustomerStatus.Prospect);

            // Assert
            Assert.That(activeCustomers, Is.Not.Null);
            Assert.That(prospectCustomers, Is.Not.Null);
            Assert.That(activeCustomers.All(c => c.Status == CustomerStatus.Actif), Is.True);
            Assert.That(prospectCustomers.All(c => c.Status == CustomerStatus.Prospect), Is.True);
        }

        [Test]
        public void GetCustomersByType_WithValidType_ReturnsFilteredList()
        {
            // Act
            var particulierCustomers = CustomerService.GetCustomersByType(CustomerType.Particulier);
            var entrepriseCustomers = CustomerService.GetCustomersByType(CustomerType.Entreprise);

            // Assert
            Assert.That(particulierCustomers, Is.Not.Null);
            Assert.That(entrepriseCustomers, Is.Not.Null);
            Assert.That(particulierCustomers.All(c => c.Type == CustomerType.Particulier), Is.True);
            Assert.That(entrepriseCustomers.All(c => c.Type == CustomerType.Entreprise), Is.True);
        }

        [Test]
        public void GetCustomerStatusDistribution_ReturnsValidDistribution()
        {
            // Act
            var distribution = CustomerService.GetCustomerStatusDistribution();

            // Assert
            Assert.That(distribution, Is.Not.Null);
            Assert.That(distribution.Keys.All(k => Enum.IsDefined(typeof(CustomerStatus), k)), Is.True);
            Assert.That(distribution.Values.All(v => v >= 0), Is.True);
        }

        [Test]
        public void GetCustomerTypeDistribution_ReturnsValidDistribution()
        {
            // Act
            var distribution = CustomerService.GetCustomerTypeDistribution();

            // Assert
            Assert.That(distribution, Is.Not.Null);
            Assert.That(distribution.Keys.All(k => Enum.IsDefined(typeof(CustomerType), k)), Is.True);
            Assert.That(distribution.Values.All(v => v >= 0), Is.True);
        }

        [Test]
        public void SearchCustomers_WithValidTerm_ReturnsMatchingCustomers()
        {
            // Act
            var searchResults = CustomerService.SearchCustomers("Test");

            // Assert
            Assert.That(searchResults, Is.Not.Null);
            Assert.That(searchResults, Is.InstanceOf<List<Customer>>());
        }

        [Test]
        public void GetCustomerStatistics_WithValidName_ReturnsStatistics()
        {
            // Arrange
            var allCustomers = CustomerService.GetAllCustomers();
            if (allCustomers.Count > 0)
            {
                var firstCustomer = allCustomers.First();

                // Act
                var stats = CustomerService.GetCustomerStatistics(firstCustomer.Name);

                // Assert
                Assert.That(stats, Is.Not.Null);
                Assert.That(stats, Is.InstanceOf<CustomerStatistics>());
            }
        }
    }
}