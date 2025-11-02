using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service pour gérer les clients
    /// </summary>
    public static class CustomerService
    {
        private static List<Customer> _customers = new();

        static CustomerService()
        {
            LoadSampleCustomers();
        }

        /// <summary>
        /// Obtient tous les clients
        /// </summary>
        public static List<Customer> GetAllCustomers()
        {
            return _customers.ToList();
        }

        /// <summary>
        /// Trouve un client par son ID
        /// </summary>
        public static Customer? GetCustomerById(string customerId)
        {
            return _customers.FirstOrDefault(c => c.CustomerId.Equals(customerId, System.StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Trouve un client par son nom
        /// </summary>
        public static Customer? GetCustomerByName(string name)
        {
            return _customers.FirstOrDefault(c => c.Name.Equals(name, System.StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Ajoute un nouveau client
        /// </summary>
        public static void AddCustomer(Customer customer)
        {
            if (!_customers.Any(c => c.CustomerId.Equals(customer.CustomerId, System.StringComparison.OrdinalIgnoreCase)))
            {
                _customers.Add(customer);
            }
        }

        /// <summary>
        /// Met à jour les statistiques d'achat d'un client
        /// </summary>
        public static void UpdateCustomerPurchases(string customerName, decimal amount)
        {
            var customer = GetCustomerByName(customerName);
            if (customer != null)
            {
                customer.TotalPurchases += amount;
                customer.TotalOrders++;
            }
        }

        /// <summary>
        /// Charge des clients d'exemple
        /// </summary>
        private static void LoadSampleCustomers()
        {
            _customers = new List<Customer>
            {
                new Customer
                {
                    CustomerId = "CUST-001",
                    Name = "Jean Tremblay",
                    Company = "Aventures Nordiques Inc.",
                    Email = "jean.tremblay@aventuresnordiques.ca",
                    Phone = "(418) 555-0123",
                    Address = "123 Rue des Érables",
                    City = "Québec",
                    Province = "QC",
                    PostalCode = "G1R 2S3",
                    TotalPurchases = 1140.00m,
                    TotalOrders = 2
                },
                new Customer
                {
                    CustomerId = "CUST-002",
                    Name = "Marie Dubois",
                    Company = "Expéditions Boréales",
                    Email = "marie.dubois@expeditionsboréales.com",
                    Phone = "(514) 555-0456",
                    Address = "456 Avenue du Mont-Royal",
                    City = "Montréal",
                    Province = "QC",
                    PostalCode = "H2T 1N6",
                    TotalPurchases = 207.00m,
                    TotalOrders = 1
                },
                new Customer
                {
                    CustomerId = "CUST-003",
                    Name = "Pierre Gagnon",
                    Company = "",
                    Email = "pierre.gagnon@email.com",
                    Phone = "(819) 555-0789",
                    Address = "789 Chemin du Lac",
                    City = "Gatineau",
                    Province = "QC",
                    PostalCode = "J8T 3K9",
                    TotalPurchases = 0.00m,
                    TotalOrders = 0
                },
                new Customer
                {
                    CustomerId = "CUST-004",
                    Name = "Sophie Lavoie",
                    Company = "Club de Plein Air Saguenay",
                    Email = "sophie.lavoie@cpasaguenay.org",
                    Phone = "(418) 555-0321",
                    Address = "321 Boulevard du Royaume",
                    City = "Saguenay",
                    Province = "QC",
                    PostalCode = "G7H 5A1",
                    TotalPurchases = 0.00m,
                    TotalOrders = 0
                },
                new Customer
                {
                    CustomerId = "CUST-005",
                    Name = "Marc Bouchard",
                    Company = "Équipements de Montagne Charlevoix",
                    Email = "marc.bouchard@emcharlevoix.ca",
                    Phone = "(418) 555-0654",
                    Address = "654 Rue Principale",
                    City = "Baie-Saint-Paul",
                    Province = "QC",
                    PostalCode = "G3Z 1G5",
                    TotalPurchases = 0.00m,
                    TotalOrders = 0
                },
                new Customer
                {
                    CustomerId = "CUST-006",
                    Name = "Isabelle Roy",
                    Company = "",
                    Email = "isabelle.roy@gmail.com",
                    Phone = "(450) 555-0987",
                    Address = "987 Rue des Pins",
                    City = "Sherbrooke",
                    Province = "QC",
                    PostalCode = "J1H 2R4",
                    TotalPurchases = 0.00m,
                    TotalOrders = 0
                }
            };
        }
    }
}