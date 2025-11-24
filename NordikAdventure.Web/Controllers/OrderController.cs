using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nordik_Adventure_PGI.Data;
using Nordik_Adventure_PGI.Models;
using NordikAdventure.Web.Services;
using NordikAdventure.Web.ViewModels;
using System.Security.Claims;

namespace NordikAdventure.Web.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly NordikContext _context;
        private readonly ShoppingCartService _shoppingCartService;

        public OrderController(NordikContext context, ShoppingCartService shoppingCartService)
        {
            _context = context;
            _shoppingCartService = shoppingCartService;
        }

        public async Task<IActionResult> Checkout()
        {
            var items = await _shoppingCartService.GetCartItemsAsync();
            if (items == null || !items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var cartViewModel = items.Select(item => new CartItem
            {
                ProductId = item.ProductId,
                ProductName = item.Product?.Name ?? "Produit inconnu",
                Price = item.Product?.Price ?? 0,
                Quantity = item.Quantity
            }).ToList();

            return View(cartViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder()
        {
            var items = await _shoppingCartService.GetCartItemsAsync();
            if (items == null || !items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var customerId = int.Parse(User.FindFirst("CustomerId")?.Value ?? "0");
            var customerName = User.FindFirst("FullName")?.Value ?? "Client Web";

            var sale = new Sale
            {
                SaleId = "WEB-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                Date = DateTime.Now,
                CustomerId = customerId,
                CustomerName = customerName,
                PaymentStatus = "Payé", // Simulating payment
                PaymentMethod = "Carte de Crédit",
                OrderStatus = "Nouveau",
                DeliveryDate = DateTime.Now.AddDays(5)
            };

            foreach (var item in items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    // Check stock
                    if (product.StockQuantity < item.Quantity)
                    {
                        TempData["Error"] = $"Stock insuffisant pour {product.Name}.";
                        return RedirectToAction("Checkout");
                    }

                    // Update stock
                    product.StockQuantity -= item.Quantity;
                    
                    // Create SaleItem
                    var saleItem = new SaleItem
                    {
                        SaleId = sale.SaleId,
                        ProductId = item.ProductId,
                        ProductSku = product.SKU,
                        ProductName = product.Name,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price // Use current price from DB
                    };
                    
                    sale.Items.Add(saleItem);
                }
            }

            sale.CalculateTotals();

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            // Clear cart
            await _shoppingCartService.ClearCartAsync();

            return RedirectToAction("Confirmation", new { id = sale.SaleId });
        }

        public async Task<IActionResult> Confirmation(string id)
        {
            var sale = await _context.Sales
                .Include(s => s.Items)
                .FirstOrDefaultAsync(s => s.SaleId == id);

            if (sale == null)
            {
                return NotFound();
            }

            return View(sale);
        }
    }
}
