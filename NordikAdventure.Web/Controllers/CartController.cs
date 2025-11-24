using Microsoft.AspNetCore.Mvc;
using Nordik_Adventure_PGI.Data;
using NordikAdventure.Web.Services;
using NordikAdventure.Web.ViewModels;

namespace NordikAdventure.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly NordikContext _context;
        private readonly ShoppingCartService _shoppingCartService;

        public CartController(NordikContext context, ShoppingCartService shoppingCartService)
        {
            _context = context;
            _shoppingCartService = shoppingCartService;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _shoppingCartService.GetCartItemsAsync();
            var cartViewModel = items.Select(item => new CartItem
            {
                ProductId = item.ProductId,
                ProductName = item.Product?.Name ?? "Produit inconnu",
                Price = item.Product?.Price ?? 0,
                Quantity = item.Quantity
            }).ToList();

            return View(cartViewModel);
        }

        public async Task<IActionResult> AddToCart(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product != null)
            {
                await _shoppingCartService.AddToCartAsync(product, 1);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product != null)
            {
                await _shoppingCartService.RemoveFromCartAsync(product);
            }
            return RedirectToAction("Index");
        }
        
        public async Task<IActionResult> ClearCart()
        {
            await _shoppingCartService.ClearCartAsync();
            return RedirectToAction("Index");
        }
    }
}
