using NUnit.Framework;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestFixture]
    public class ProductServiceTests
    {
        [Test]
        public void GetAllProducts_ReturnsProductList()
        {
            // Act
            var products = ProductService.GetAllProducts();

            // Assert
            Assert.That(products, Is.Not.Null);
            Assert.That(products, Is.InstanceOf<List<Product>>());
        }

        [Test]
        public void GetAvailableProducts_ReturnsActiveProductsWithStock()
        {
            // Act
            var availableProducts = ProductService.GetAvailableProducts();

            // Assert
            Assert.That(availableProducts, Is.Not.Null);
            Assert.That(availableProducts.All(p => p.Status == ProductStatus.Active && p.Quantity > 0), Is.True);
        }

        [Test]
        public void SearchProducts_WithValidTerm_ReturnsMatchingProducts()
        {
            // Act
            var searchResults = ProductService.SearchProducts("Laptop");

            // Assert
            Assert.That(searchResults, Is.Not.Null);
            Assert.That(searchResults, Is.InstanceOf<List<Product>>());
        }

        [Test]
        public void SearchProducts_WithEmptyTerm_ReturnsAllProducts()
        {
            // Act
            var searchResults = ProductService.SearchProducts("");

            // Assert
            Assert.That(searchResults, Is.Not.Null);
            var allProducts = ProductService.GetAllProducts();
            Assert.That(searchResults.Count, Is.EqualTo(allProducts.Count));
        }

        [Test]
        public void GetProductsByCategory_WithValidCategory_ReturnsFilteredProducts()
        {
            // Arrange
            var allProducts = ProductService.GetAllProducts();
            if (allProducts.Count > 0)
            {
                var firstCategory = allProducts.First().Category;

                // Act
                var categoryProducts = ProductService.GetProductsByCategory(firstCategory);

                // Assert
                Assert.That(categoryProducts, Is.Not.Null);
                Assert.That(categoryProducts.All(p => p.Category == firstCategory), Is.True);
            }
        }

        [Test]
        public void GetProductsByStatus_WithValidStatus_ReturnsFilteredProducts()
        {
            // Act
            var activeProducts = ProductService.GetProductsByStatus(ProductStatus.Active);

            // Assert
            Assert.That(activeProducts, Is.Not.Null);
            Assert.That(activeProducts.All(p => p.Status == ProductStatus.Active), Is.True);
        }

        [Test]
        public void GetLowStockProducts_ReturnsProductsBelowThreshold()
        {
            // Act
            var lowStockProducts = ProductService.GetLowStockProducts();

            // Assert
            Assert.That(lowStockProducts, Is.Not.Null);
            Assert.That(lowStockProducts.All(p => p.IsLowStock), Is.True);
        }

        [Test]
        public void GetProductBySku_WithValidSku_ReturnsProduct()
        {
            // Arrange
            var allProducts = ProductService.GetAllProducts();
            if (allProducts.Count > 0)
            {
                var firstProduct = allProducts.First();

                // Act
                var foundProduct = ProductService.GetProductBySku(firstProduct.SKU);

                // Assert
                Assert.That(foundProduct, Is.Not.Null);
                Assert.That(foundProduct.SKU, Is.EqualTo(firstProduct.SKU));
            }
        }

        [Test]
        public void GetProductBySku_WithInvalidSku_ReturnsNull()
        {
            // Act
            var foundProduct = ProductService.GetProductBySku("INVALID-SKU-12345");

            // Assert
            Assert.That(foundProduct, Is.Null);
        }

        [Test]
        public void AddProduct_WithValidProduct_AddsSuccessfully()
        {
            // Arrange
            var initialCount = ProductService.GetAllProducts().Count;
            var newProduct = new Product
            {
                SKU = "TEST-SKU-001",
                Name = "Test Product",
                Category = "Test Category",
                Quantity = 10,
                Threshold = 5,
                Supplier = "Test Supplier",
                SalePrice = 99.99m,
                CostPrice = 50.00m,
                Status = ProductStatus.Active
            };

            // Act
            ProductService.AddProduct(newProduct);

            // Assert
            var updatedCount = ProductService.GetAllProducts().Count;
            Assert.That(updatedCount, Is.EqualTo(initialCount + 1));
            
            var addedProduct = ProductService.GetProductBySku("TEST-SKU-001");
            Assert.That(addedProduct, Is.Not.Null);
            Assert.That(addedProduct.Name, Is.EqualTo("Test Product"));
        }

        [Test]
        public void UpdateProduct_WithValidProduct_UpdatesSuccessfully()
        {
            // Arrange
            var allProducts = ProductService.GetAllProducts();
            if (allProducts.Count > 0)
            {
                var productToUpdate = allProducts.First();
                var originalName = productToUpdate.Name;
                productToUpdate.Name = "Updated Product Name";

                // Act
                ProductService.UpdateProduct(productToUpdate);

                // Assert
                var updatedProduct = ProductService.GetProductBySku(productToUpdate.SKU);
                Assert.That(updatedProduct, Is.Not.Null);
                Assert.That(updatedProduct.Name, Is.EqualTo("Updated Product Name"));
                
                // Restore original name
                productToUpdate.Name = originalName;
                ProductService.UpdateProduct(productToUpdate);
            }
        }

        [Test]
        public void DeleteProduct_WithValidSku_DeletesSuccessfully()
        {
            // Arrange - First add a test product
            var testProduct = new Product
            {
                SKU = "DELETE-TEST-001",
                Name = "Product to Delete",
                Category = "Test",
                Quantity = 1,
                Threshold = 1,
                Supplier = "Test",
                SalePrice = 10.00m,
                CostPrice = 5.00m,
                Status = ProductStatus.Active
            };
            ProductService.AddProduct(testProduct);

            // Act
            var result = ProductService.DeleteProduct("DELETE-TEST-001");

            // Assert
            Assert.That(result, Is.True);
            var deletedProduct = ProductService.GetProductBySku("DELETE-TEST-001");
            Assert.That(deletedProduct, Is.Null);
        }

        [Test]
        public void DeleteProduct_WithInvalidSku_ReturnsFalse()
        {
            // Act
            var result = ProductService.DeleteProduct("INVALID-SKU-12345");

            // Assert
            Assert.That(result, Is.False);
        }
    }
}