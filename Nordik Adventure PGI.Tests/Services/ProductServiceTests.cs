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
            Assert.That(availableProducts.All(p => p.Status == ProductStatus.Actif && p.Quantity > 0), Is.True);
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
            var activeProducts = ProductService.GetProductsByStatus(ProductStatus.Actif);

            // Assert
            Assert.That(activeProducts, Is.Not.Null);
            Assert.That(activeProducts.All(p => p.Status == ProductStatus.Actif), Is.True);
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
                Status = ProductStatus.Actif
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
                Status = ProductStatus.Actif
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

        // ===== TESTS POUR LES NOUVELLES RÈGLES MÉTIER =====

        [Test]
        public void ValidateStockThresholds_WithPositiveValues_ReturnsTrue()
        {
            // Act
            var result = ProductService.ValidateStockThresholds(10, 5);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void ValidateStockThresholds_WithZeroValues_ReturnsTrue()
        {
            // Act
            var result = ProductService.ValidateStockThresholds(0, 0);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void ValidateStockThresholds_WithNegativeValues_ReturnsFalse()
        {
            // Act
            var result1 = ProductService.ValidateStockThresholds(-1, 5);
            var result2 = ProductService.ValidateStockThresholds(5, -1);
            var result3 = ProductService.ValidateStockThresholds(-1, -1);

            // Assert
            Assert.That(result1, Is.False);
            Assert.That(result2, Is.False);
            Assert.That(result3, Is.False);
        }

        [Test]
        public void CalculateGrossMargin_WithValidPrices_ReturnsCorrectPercentage()
        {
            // Arrange
            decimal salePrice = 100m;
            decimal costPrice = 60m;
            decimal expectedMargin = 40m; // ((100-60)/100)*100 = 40%

            // Act
            var result = ProductService.CalculateGrossMargin(salePrice, costPrice);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMargin));
        }

        [Test]
        public void CalculateGrossMargin_WithZeroSalePrice_ReturnsZero()
        {
            // Act
            var result = ProductService.CalculateGrossMargin(0m, 50m);

            // Assert
            Assert.That(result, Is.EqualTo(0m));
        }

        [Test]
        public void CalculateGrossMargin_WithNegativeSalePrice_ReturnsZero()
        {
            // Act
            var result = ProductService.CalculateGrossMargin(-10m, 50m);

            // Assert
            Assert.That(result, Is.EqualTo(0m));
        }

        [Test]
        public void CalculateProductGrossMargin_WithValidSku_ReturnsMargin()
        {
            // Arrange
            var products = ProductService.GetAllProducts();
            if (products.Count > 0)
            {
                var product = products.First();
                var expectedMargin = ProductService.CalculateGrossMargin(product.SalePrice, product.CostPrice);

                // Act
                var result = ProductService.CalculateProductGrossMargin(product.SKU);

                // Assert
                Assert.That(result, Is.Not.Null);
                Assert.That(result.Value, Is.EqualTo(expectedMargin));
            }
        }

        [Test]
        public void CalculateProductGrossMargin_WithInvalidSku_ReturnsNull()
        {
            // Act
            var result = ProductService.CalculateProductGrossMargin("INVALID-SKU");

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void CalculateTotalStockValue_ReturnsCorrectValue()
        {
            // Arrange
            var products = ProductService.GetAllProducts();
            var expectedValue = products.Sum(p => p.Quantity * p.CostPrice);

            // Act
            var result = ProductService.CalculateTotalStockValue();

            // Assert
            Assert.That(result, Is.EqualTo(expectedValue));
        }

        [Test]
        public void CalculateStockValueByCategory_ReturnsCorrectValues()
        {
            // Act
            var result = ProductService.CalculateStockValueByCategory();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.InstanceOf<Dictionary<string, decimal>>());
            
            // Vérifier que la somme des valeurs par catégorie égale la valeur totale
            var totalFromCategories = result.Values.Sum();
            var totalStock = ProductService.CalculateTotalStockValue();
            Assert.That(totalFromCategories, Is.EqualTo(totalStock));
        }

        [Test]
        public async Task CreateProductAsync_WithValidProduct_ReturnsTrue()
        {
            // Arrange
            var newProduct = new Product
            {
                SKU = "ASYNC-TEST-001",
                Name = "Async Test Product",
                Category = "Test",
                Quantity = 10,
                Threshold = 5,
                MinimumStock = 3,
                Supplier = "Test Supplier",
                SalePrice = 100m,
                CostPrice = 60m,
                Status = ProductStatus.Actif
            };

            // Act
            var result = await ProductService.CreateProductAsync(newProduct);

            // Assert
            Assert.That(result, Is.True);
            var createdProduct = ProductService.GetProductBySku("ASYNC-TEST-001");
            Assert.That(createdProduct, Is.Not.Null);
            
            // Cleanup
            ProductService.DeleteProduct("ASYNC-TEST-001");
        }

        [Test]
        public async Task CreateProductAsync_WithInvalidProduct_ReturnsFalse()
        {
            // Arrange - Product with sale price lower than cost price (violates business rule)
            var invalidProduct = new Product
            {
                SKU = "INVALID-TEST-001",
                Name = "Invalid Test Product",
                Category = "Test",
                Quantity = 10,
                Threshold = 5,
                MinimumStock = 3,
                Supplier = "Test Supplier",
                SalePrice = 50m,  // Lower than cost price
                CostPrice = 100m, // Higher than sale price - violates business rule
                Status = ProductStatus.Actif
            };

            // Act
            var result = await ProductService.CreateProductAsync(invalidProduct);

            // Assert
            Assert.That(result, Is.False);
            var createdProduct = ProductService.GetProductBySku("INVALID-TEST-001");
            Assert.That(createdProduct, Is.Null);
        }

        [Test]
        public async Task UpdateProductAsync_WithValidProduct_ReturnsTrue()
        {
            // Arrange - First create a product
            var testProduct = new Product
            {
                SKU = "UPDATE-TEST-001",
                Name = "Original Name",
                Category = "Test",
                Quantity = 10,
                Threshold = 5,
                MinimumStock = 3,
                Supplier = "Test Supplier",
                SalePrice = 100m,
                CostPrice = 60m,
                Status = ProductStatus.Actif
            };
            await ProductService.CreateProductAsync(testProduct);

            // Modify the product
            testProduct.Name = "Updated Name";
            testProduct.SalePrice = 120m;

            // Act
            var result = await ProductService.UpdateProductAsync(testProduct);

            // Assert
            Assert.That(result, Is.True);
            var updatedProduct = ProductService.GetProductBySku("UPDATE-TEST-001");
            Assert.That(updatedProduct, Is.Not.Null);
            Assert.That(updatedProduct.Name, Is.EqualTo("Updated Name"));
            Assert.That(updatedProduct.SalePrice, Is.EqualTo(120m));
            
            // Cleanup
            ProductService.DeleteProduct("UPDATE-TEST-001");
        }

        [Test]
        public async Task CanDeleteProductAsync_WithProductWithoutConstraints_ReturnsTrue()
        {
            // Arrange - Create a product without any sales or movements
            var testProduct = new Product
            {
                SKU = "DELETE-SAFE-001",
                Name = "Safe to Delete",
                Category = "Test",
                Quantity = 1,
                Threshold = 1,
                MinimumStock = 1,
                Supplier = "Test Supplier",
                SalePrice = 100m,
                CostPrice = 60m,
                Status = ProductStatus.Actif
            };
            await ProductService.CreateProductAsync(testProduct);

            // Act
            var result = await ProductService.CanDeleteProductAsync("DELETE-SAFE-001");

            // Assert
            Assert.That(result, Is.True);
            
            // Cleanup
            ProductService.DeleteProduct("DELETE-SAFE-001");
        }

        [Test]
        public async Task DeleteProductAsync_WithValidConstraints_ReturnsTrue()
        {
            // Arrange - Create a product that can be safely deleted
            var testProduct = new Product
            {
                SKU = "DELETE-ASYNC-001",
                Name = "Async Delete Test",
                Category = "Test",
                Quantity = 1,
                Threshold = 1,
                MinimumStock = 1,
                Supplier = "Test Supplier",
                SalePrice = 100m,
                CostPrice = 60m,
                Status = ProductStatus.Actif
            };
            await ProductService.CreateProductAsync(testProduct);

            // Act
            var result = await ProductService.DeleteProductAsync("DELETE-ASYNC-001");

            // Assert
            Assert.That(result, Is.True);
            var deletedProduct = ProductService.GetProductBySku("DELETE-ASYNC-001");
            Assert.That(deletedProduct, Is.Null);
        }
    }
}