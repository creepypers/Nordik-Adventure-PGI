using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestFixture]
    public class StockMovementServiceTests
    {
        private Product _testProduct;

        [SetUp]
        public void Setup()
        {
            // Créer un produit de test
            _testProduct = new Product
            {
                SKU = "TEST001",
                Name = "Produit Test",
                Category = "Test",
                Quantity = 100,
                Threshold = 20,
                MinimumStock = 10,
                SalePrice = 50.00m,
                CostPrice = 30.00m,
                Status = ProductStatus.Actif,
                ReservedQuantity = 0
            };

            // Ajouter le produit au service
            ProductService.AddProduct(_testProduct);
        }

        [TearDown]
        public void Cleanup()
        {
            // Nettoyer après chaque test
            ProductService.DeleteProduct(_testProduct.SKU);
        }

        [Test]
        public async Task ProcessStockMovementAsync_WithInMovement_ShouldIncreaseStock()
        {
            // Arrange
            var initialQuantity = _testProduct.Quantity;
            var movementQuantity = 25;

            // Act
            var result = await StockMovementService.ProcessStockMovementAsync(
                _testProduct.SKU, movementQuantity, MovementType.IN, "TEST", "Test d'entrée");

            // Assert
            Assert.That(result, Is.True, "Le mouvement d'entrée devrait réussir");
            
            var updatedProduct = ProductService.GetProductBySku(_testProduct.SKU);
            Assert.That(updatedProduct, Is.Not.Null, "Le produit devrait exister");
            Assert.That(updatedProduct.Quantity, Is.EqualTo(initialQuantity + movementQuantity), 
                "La quantité devrait être augmentée");

            // Vérifier que le mouvement a été enregistré
            var movements = StockMovementService.GetStockMovementsByProduct(_testProduct.SKU);
            Assert.That(movements.Any(m => m.Type == MovementType.IN && m.Quantity == movementQuantity), Is.True,
                "Le mouvement d'entrée devrait être enregistré");
        }

        [Test]
        public async Task ProcessStockMovementAsync_WithOutMovement_ShouldDecreaseStock()
        {
            // Arrange
            var initialQuantity = _testProduct.Quantity;
            var movementQuantity = 15;

            // Act
            var result = await StockMovementService.ProcessStockMovementAsync(
                _testProduct.SKU, movementQuantity, MovementType.OUT, "SALE001", "Test de sortie");

            // Assert
            Assert.That(result, Is.True, "Le mouvement de sortie devrait réussir");
            
            var updatedProduct = ProductService.GetProductBySku(_testProduct.SKU);
            Assert.That(updatedProduct, Is.Not.Null, "Le produit devrait exister");
            Assert.That(updatedProduct.Quantity, Is.EqualTo(initialQuantity - movementQuantity), 
                "La quantité devrait être diminuée");
        }

        [Test]
        public async Task ProcessStockMovementAsync_WithInsufficientStock_ShouldFail()
        {
            // Arrange
            var movementQuantity = _testProduct.Quantity + 50; // Plus que disponible

            // Act
            var result = await StockMovementService.ProcessStockMovementAsync(
                _testProduct.SKU, movementQuantity, MovementType.OUT, "SALE002", "Test stock insuffisant");

            // Assert
            Assert.That(result, Is.False, "Le mouvement devrait échouer avec un stock insuffisant");
            
            var updatedProduct = ProductService.GetProductBySku(_testProduct.SKU);
            Assert.That(updatedProduct.Quantity, Is.EqualTo(_testProduct.Quantity), 
                "La quantité ne devrait pas changer");
        }

        [Test]
        public async Task ProcessPurchaseReceiptAsync_WithValidItems_ShouldUpdateAllStocks()
        {
            // Arrange
            var purchaseItems = new List<PurchaseItem>
            {
                new PurchaseItem { ProductSku = _testProduct.SKU, ProductName = _testProduct.Name, Quantity = 30 }
            };
            var initialQuantity = _testProduct.Quantity;

            // Act
            var result = await StockMovementService.ProcessPurchaseReceiptAsync("PO001", purchaseItems);

            // Assert
            Assert.That(result, Is.True, "La réception d'achat devrait réussir");
            
            var updatedProduct = ProductService.GetProductBySku(_testProduct.SKU);
            Assert.That(updatedProduct.Quantity, Is.EqualTo(initialQuantity + 30), 
                "Le stock devrait être augmenté de 30");
        }

        [Test]
        public async Task ProcessSaleMovementsAsync_WithValidItems_ShouldUpdateAllStocks()
        {
            // Arrange
            var saleItems = new List<SaleItem>
            {
                new SaleItem { ProductSku = _testProduct.SKU, ProductName = _testProduct.Name, Quantity = 25 }
            };
            var initialQuantity = _testProduct.Quantity;

            // Act
            var result = await StockMovementService.ProcessSaleMovementsAsync("SALE001", saleItems);

            // Assert
            Assert.That(result, Is.True, "Le traitement de la vente devrait réussir");
            
            var updatedProduct = ProductService.GetProductBySku(_testProduct.SKU);
            Assert.That(updatedProduct.Quantity, Is.EqualTo(initialQuantity - 25), 
                "Le stock devrait être diminué de 25");
        }

        [Test]
        public void GetStockMovementStatistics_ShouldReturnValidStatistics()
        {
            // Act
            var statistics = StockMovementService.GetStockMovementStatistics();

            // Assert
            Assert.That(statistics, Is.Not.Null, "Les statistiques ne devraient pas être nulles");
            Assert.That(statistics.TotalMovements, Is.GreaterThanOrEqualTo(0), "Le total des mouvements devrait être positif ou nul");
            Assert.That(statistics.InMovements, Is.GreaterThanOrEqualTo(0), "Le nombre de mouvements IN devrait être positif ou nul");
            Assert.That(statistics.OutMovements, Is.GreaterThanOrEqualTo(0), "Le nombre de mouvements OUT devrait être positif ou nul");
            Assert.That(statistics.ActiveAlerts, Is.GreaterThanOrEqualTo(0), "Le nombre d'alertes actives devrait être positif ou nul");
        }

        [Test]
        public async Task CheckAllReorderAlertsAsync_ShouldNotThrowException()
        {
            // Act & Assert
            Assert.DoesNotThrowAsync(async () => await StockMovementService.CheckAllReorderAlertsAsync(),
                "La vérification globale des alertes ne devrait pas lever d'exception");
        }
    }
}