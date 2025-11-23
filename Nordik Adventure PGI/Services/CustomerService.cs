using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service for managing customers
    /// </summary>
    public static class CustomerService
    {
        public static List<Customer> GetAllCustomers()
        {
            using var context = new NordikContext();
            return context.Customers.ToList();
        }

        public static Customer? GetCustomerById(int customerId)
        {
            using var context = new NordikContext();
            return context.Customers.FirstOrDefault(c => c.CustomerId == customerId);
        }

        public static Customer? GetCustomerByName(string name)
        {
            using var context = new NordikContext();
            return context.Customers.FirstOrDefault(c => c.Name == name);
        }

        public static void AddCustomer(Customer customer)
        {
            using var context = new NordikContext();
            customer.CustomerId = 0;
            customer.CreatedDate = DateTime.Now;
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        public static void UpdateCustomer(Customer customer)
        {
            using var context = new NordikContext();
            var existing = context.Customers.FirstOrDefault(c => c.CustomerId == customer.CustomerId);
            if (existing != null)
            {
                existing.Name = customer.Name;
                existing.Company = customer.Company;
                existing.Email = customer.Email;
                existing.Phone = customer.Phone;
                existing.Address = customer.Address;
                existing.City = customer.City;
                existing.PostalCode = customer.PostalCode;
                existing.Country = customer.Country;
                existing.Status = customer.Status;
                existing.Rating = customer.Rating;
                existing.TotalPurchases = customer.TotalPurchases;
                existing.LastContactDate = customer.LastContactDate;
                
                context.SaveChanges();
            }
        }

        public static void DeleteCustomer(int customerId)
        {
            using var context = new NordikContext();
            var customer = context.Customers.FirstOrDefault(c => c.CustomerId == customerId);
            if (customer != null)
            {
                context.Customers.Remove(customer);
                context.SaveChanges();
            }
        }

        public static CustomerHistoryResult GetCustomerHistory(string customerName)
        {
            using var context = new NordikContext();
            var customer = context.Customers.FirstOrDefault(c => c.Name == customerName);
            if (customer == null)
            {
                return new CustomerHistoryResult { HasHistory = false };
            }

            var sales = context.Sales.Where(s => s.CustomerName == customerName).ToList();
            
            return new CustomerHistoryResult
            {
                HasHistory = true,
                Statistics = new CustomerStatistics
                {
                    TotalOrders = sales.Count,
                    TotalPurchases = sales.Sum(s => s.Total),
                    LastOrderDate = sales.Any() ? sales.Max(s => s.Date) : (DateTime?)null
                }
            };
        }
    }

    /// <summary>
    /// Result class for customer history queries
    /// </summary>
    public class CustomerHistoryResult
    {
        public bool HasHistory { get; set; }
        public CustomerStatistics? Statistics { get; set; }
    }

    /// <summary>
    /// Customer statistics data
    /// </summary>
    public class CustomerStatistics
    {
        public int TotalOrders { get; set; }
        public decimal TotalPurchases { get; set; }
        public DateTime? LastOrderDate { get; set; }
    }
}
