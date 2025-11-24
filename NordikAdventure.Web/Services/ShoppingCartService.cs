using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Nordik_Adventure_PGI.Data;
using Nordik_Adventure_PGI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NordikAdventure.Web.Services
{
    public class ShoppingCartService
    {
        private readonly NordikContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public string ShoppingCartId { get; set; }

        public ShoppingCartService(NordikContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public static ShoppingCartService GetCart(IServiceProvider services)
        {
            ISession session = services.GetRequiredService<IHttpContextAccessor>()?.HttpContext.Session;
            var context = services.GetService<NordikContext>();
            var httpContextAccessor = services.GetService<IHttpContextAccessor>();

            string cartId = session.GetString("CartId") ?? Guid.NewGuid().ToString();
            session.SetString("CartId", cartId);

            return new ShoppingCartService(context, httpContextAccessor) { ShoppingCartId = cartId };
        }

        public async Task AddToCartAsync(Product product, int quantity)
        {
            // Ensure cart exists
            var cart = await _context.ShoppingCarts.FindAsync(ShoppingCartId);
            if (cart == null)
            {
                cart = new ShoppingCart { CartId = ShoppingCartId, DateCreated = DateTime.Now };
                
                // If user is logged in, associate the cart
                var user = _httpContextAccessor.HttpContext.User;
                if (user.Identity.IsAuthenticated)
                {
                    var customerIdClaim = user.FindFirst("CustomerId");
                    if (customerIdClaim != null && int.TryParse(customerIdClaim.Value, out int customerId))
                    {
                        cart.CustomerId = customerId;
                    }
                }
                
                _context.ShoppingCarts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var shoppingCartItem = await _context.ShoppingCartItems.SingleOrDefaultAsync(
                s => s.Product.ProductId == product.ProductId && s.CartId == ShoppingCartId);

            if (shoppingCartItem == null)
            {
                shoppingCartItem = new ShoppingCartItem
                {
                    CartId = ShoppingCartId,
                    Product = product,
                    Quantity = quantity,
                    DateCreated = DateTime.Now
                };
                _context.ShoppingCartItems.Add(shoppingCartItem);
            }
            else
            {
                shoppingCartItem.Quantity += quantity;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<int> RemoveFromCartAsync(Product product)
        {
            var shoppingCartItem = await _context.ShoppingCartItems.SingleOrDefaultAsync(
                s => s.Product.ProductId == product.ProductId && s.CartId == ShoppingCartId);

            var localAmount = 0;

            if (shoppingCartItem != null)
            {
                if (shoppingCartItem.Quantity > 1)
                {
                    shoppingCartItem.Quantity--;
                    localAmount = shoppingCartItem.Quantity;
                }
                else
                {
                    _context.ShoppingCartItems.Remove(shoppingCartItem);
                }
            }

            await _context.SaveChangesAsync();

            return localAmount;
        }

        public async Task<List<ShoppingCartItem>> GetCartItemsAsync()
        {
            return await _context.ShoppingCartItems
                .Where(c => c.CartId == ShoppingCartId)
                .Include(s => s.Product)
                .ToListAsync();
        }

        public async Task ClearCartAsync()
        {
            var cartItems = _context.ShoppingCartItems
                .Where(cart => cart.CartId == ShoppingCartId);

            _context.ShoppingCartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();
        }

        public async Task<decimal> GetCartTotalAsync()
        {
            var total = await _context.ShoppingCartItems
                .Where(c => c.CartId == ShoppingCartId)
                .Select(c => c.Product.Price * c.Quantity)
                .SumAsync();
            return total;
        }

        public async Task<int> GetCartCountAsync()
        {
            return await _context.ShoppingCartItems
                .Where(c => c.CartId == ShoppingCartId)
                .SumAsync(c => c.Quantity);
        }
        
        public async Task MigrateCartAsync(string userName)
        {
            var shoppingCart = await _context.ShoppingCarts.SingleOrDefaultAsync(c => c.CartId == ShoppingCartId);
            if (shoppingCart != null && shoppingCart.CustomerId == null)
            {
                // Find customer by email (username)
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == userName);
                if (customer != null)
                {
                    shoppingCart.CustomerId = customer.CustomerId;
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}
