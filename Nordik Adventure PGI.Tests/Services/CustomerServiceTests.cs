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
                Address = "123 Delete Street"
            };
            CustomerService.AddCustomer(testCustomer);

            // Act
            var result = CustomerService.DeleteCustomer("DELETE-TEST-001");

            // Assert
            Assert.That(result, Is.True);
            var deletedCustomer = CustomerService.GetCustomerById("DELETE-TEST-001");
            Assert.That(deletedCustomer, Is.Null);
        }

        [Test]
        public void DeleteCustomer_WithInvalidId_ReturnsFalse()
        {
            // Act
            var result = CustomerService.DeleteCustomer("INVALID-ID-12345");

            // Assert
            Assert.That(result, Is.False);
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
        public void GetCustomerStatistics_WithValidId_ReturnsStatistics()
        {
            // Arrange
            var allCustomers = CustomerService.GetAllCustomers();
            if (allCustomers.Count > 0)
            {
                var firstCustomer = allCustomers.First();

                // Act
                var stats = CustomerService.GetCustomerStatistics(firstCustomer.CustomerId);

                // Assert
                Assert.That(stats, Is.Not.Null);
                Assert.That(stats, Is.InstanceOf<CustomerStatistics>());
            }
        }
    }
}