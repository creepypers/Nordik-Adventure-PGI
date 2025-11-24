using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nordik_Adventure_PGI.Data;
using Nordik_Adventure_PGI.Models;
using NordikAdventure.Web.Services;
using NordikAdventure.Web.ViewModels;
using System.Security.Claims;

namespace NordikAdventure.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly NordikContext _context;
        private readonly ShoppingCartService _shoppingCartService;

        public AccountController(NordikContext context, ShoppingCartService shoppingCartService)
        {
            _context = context;
            _shoppingCartService = shoppingCartService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.Email == model.Email);

                if (customer != null && !string.IsNullOrEmpty(customer.PasswordHash) && BCrypt.Net.BCrypt.Verify(model.Password, customer.PasswordHash))
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, customer.Email),
                        new Claim("FullName", customer.Name),
                        new Claim("CustomerId", customer.CustomerId.ToString())
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = model.RememberMe
                    };

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

                    // Migrate cart
                    await _shoppingCartService.MigrateCartAsync(model.Email);

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect.");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (await _context.Customers.AnyAsync(c => c.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "Cet email est déjà utilisé.");
                    return View(model);
                }

                var customer = new Customer
                {
                    Name = model.Name,
                    Email = model.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    Address = model.Address,
                    City = model.City,
                    Province = model.Province,
                    PostalCode = model.PostalCode,
                    Country = model.Country,
                    CreatedDate = DateTime.Now,
                    Status = "Active"
                };

                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();

                // Auto login after register
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, customer.Email),
                    new Claim("FullName", customer.Name),
                    new Claim("CustomerId", customer.CustomerId.ToString())
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
