using NUnit.Framework;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestFixture]
    public class BasicIntegrationTests
    {
        [Test]
        public void AllServices_GetAllMethods_ReturnValidData()
        {
            // Test that all services can return their data without throwing exceptions
            
            // Act & Assert
            Assert.DoesNotThrow(() =>
            {
                var customers = CustomerService.GetAllCustomers();
                Assert.That(customers, Is.Not.Null);
                
                var products = ProductService.GetAllProducts();
                Assert.That(products, Is.Not.Null);
                
                var sales = SaleService.GetAllSales();
                Assert.That(sales, Is.Not.Null);
                
                var invoices = InvoiceService.GetAllInvoices();
                Assert.That(invoices, Is.Not.Null);
                
                var payments = PaymentService.GetAllPayments();
                Assert.That(payments, Is.Not.Null);
                
                var users = UserService.GetAllUsers();
                Assert.That(users, Is.Not.Null);
                
                var interactions = InteractionService.GetAllInteractions();
                Assert.That(interactions, Is.Not.Null);
                
                var campaigns = MarketingCampaignService.GetAllCampaigns();
                Assert.That(campaigns, Is.Not.Null);
                
                var entries = AccountingService.GetAllEntries();
                Assert.That(entries, Is.Not.Null);
            });
        }

        [Test]
        public void FinancialReportService_GetDashboardSummary_ReturnsValidData()
        {
            // Act
            var summary = FinancialReportService.GetDashboardSummary();

            // Assert
            Assert.That(summary, Is.Not.Null);
            Assert.That(summary.TotalSales, Is.GreaterThanOrEqualTo(0));
            Assert.That(summary.TotalPayments, Is.GreaterThanOrEqualTo(0));
            Assert.That(summary.TotalCustomers, Is.GreaterThanOrEqualTo(0));
            Assert.That(summary.RecentSales, Is.Not.Null);
            Assert.That(summary.RecentPayments, Is.Not.Null);
        }

        [Test]
        public void FinancialReportService_GetReports_ReturnValidData()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-30);
            var endDate = DateTime.Now;

            // Act & Assert
            Assert.DoesNotThrow(() =>
            {
                var salesReport = FinancialReportService.GetSalesReport(startDate, endDate);
                Assert.That(salesReport, Is.Not.Null);
                
                var paymentReport = FinancialReportService.GetPaymentReport(startDate, endDate);
                Assert.That(paymentReport, Is.Not.Null);
                
                var customerAnalytics = FinancialReportService.GetCustomerAnalytics();
                Assert.That(customerAnalytics, Is.Not.Null);
                
                var productPerformance = FinancialReportService.GetProductPerformance();
                Assert.That(productPerformance, Is.Not.Null);
            });
        }

        [Test]
        public void ServiceCRUDOperations_BasicWorkflow_WorksCorrectly()
        {
            // Test basic CRUD operations across services
            
            // Test Customer CRUD
            var initialCustomerCount = CustomerService.GetAllCustomers().Count;
            var testCustomer = new Customer
            {
                CustomerId = "INTEGRATION-TEST-001",
                Name = "Integration Test Customer",
                Email = "integration@test.com",
                Phone = "123-456-7890",
                Address = "123 Test Street"
            };
            
            CustomerService.AddCustomer(testCustomer);
            Assert.That(CustomerService.GetAllCustomers().Count, Is.EqualTo(initialCustomerCount + 1));
            
            var retrievedCustomer = CustomerService.GetCustomerById("INTEGRATION-TEST-001");
            Assert.That(retrievedCustomer, Is.Not.Null);
            Assert.That(retrievedCustomer.Name, Is.EqualTo("Integration Test Customer"));
            
            // Test Product CRUD
            var initialProductCount = ProductService.GetAllProducts().Count;
            var testProduct = new Product
            {
                SKU = "INTEGRATION-TEST-SKU",
                Name = "Integration Test Product",
                Category = "Test Category",
                Quantity = 10,
                Threshold = 5,
                SalePrice = 99.99m,
                CostPrice = 50.00m,
                Status = ProductStatus.Active
            };
            
            ProductService.AddProduct(testProduct);
            Assert.That(ProductService.GetAllProducts().Count, Is.EqualTo(initialProductCount + 1));
            
            var retrievedProduct = ProductService.GetProductBySku("INTEGRATION-TEST-SKU");
            Assert.That(retrievedProduct, Is.Not.Null);
            Assert.That(retrievedProduct.Name, Is.EqualTo("Integration Test Product"));
            
            // Test Sale Creation
            var initialSaleCount = SaleService.GetAllSales().Count;
            var testSale = new Sale
            {
                SaleId = "INTEGRATION-SALE-001",
                CustomerName = "Integration Test Customer",
                Date = DateTime.Now,
                PaymentStatus = "En attente"
            };
            
            testSale.Items.Add(new SaleItem
            {
                ProductSku = "INTEGRATION-TEST-SKU",
                ProductName = "Integration Test Product",
                Quantity = 2,
                UnitPrice = 99.99m
            });
            testSale.CalculateTotals();
            
            SaleService.CreateSale(testSale);
            Assert.That(SaleService.GetAllSales().Count, Is.EqualTo(initialSaleCount + 1));
            
            var retrievedSale = SaleService.GetSaleById("INTEGRATION-SALE-001");
            Assert.That(retrievedSale, Is.Not.Null);
            Assert.That(retrievedSale.CustomerName, Is.EqualTo("Integration Test Customer"));
            
            // Cleanup
            SaleService.DeleteSale("INTEGRATION-SALE-001");
            ProductService.DeleteProduct("INTEGRATION-TEST-SKU");
            CustomerService.DeleteCustomer("INTEGRATION-TEST-001");
        }

        [Test]
        public void SearchAndFilterOperations_WorkCorrectly()
        {
            // Test search and filter operations across services
            
            // Test Product Search
            var productSearchResults = ProductService.SearchProducts("Laptop");
            Assert.That(productSearchResults, Is.Not.Null);
            
            // Test Customer Search
            var customerSearchResults = CustomerService.SearchCustomers("Test");
            Assert.That(customerSearchResults, Is.Not.Null);
            
            // Test Sales by Date Range
            var salesInRange = SaleService.GetSalesByDateRange(DateTime.Now.AddDays(-30), DateTime.Now);
            Assert.That(salesInRange, Is.Not.Null);
            
            // Test Low Stock Products
            var lowStockProducts = ProductService.GetLowStockProducts();
            Assert.That(lowStockProducts, Is.Not.Null);
            
            // Test Recent Sales
            var recentSales = SaleService.GetRecentSales(30);
            Assert.That(recentSales, Is.Not.Null);
        }

        [Test]
        public void ErrorHandling_InvalidOperations_ThrowAppropriateExceptions()
        {
            // Test that services handle invalid operations appropriately
            
            // Test null parameter handling
            Assert.Throws<ArgumentNullException>(() => CustomerService.AddCustomer(null));
            
            // Test non-existent ID lookups return null
            Assert.That(CustomerService.GetCustomerById("NON-EXISTENT-ID"), Is.Null);
            Assert.That(ProductService.GetProductBySku("NON-EXISTENT-SKU"), Is.Null);
            Assert.That(SaleService.GetSaleById("NON-EXISTENT-SALE-ID"), Is.Null);
            
            // Test delete operations on non-existent items return false
            var customerDeleteResult = CustomerService.DeleteCustomer("NON-EXISTENT-ID");
            Assert.That(customerDeleteResult, Is.False);
            
            var productDeleteResult = ProductService.DeleteProduct("NON-EXISTENT-SKU");
            Assert.That(productDeleteResult, Is.False);
        }
    }
}