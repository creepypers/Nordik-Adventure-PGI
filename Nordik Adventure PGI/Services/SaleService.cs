using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;
using Microsoft.EntityFrameworkCore;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service for managing sales
    /// </summary>
    public static class SaleService
    {
        public static List<Sale> GetAllSales()
        {
            using var context = new NordikContext();
            return context.Sales.Include(s => s.Items).ToList();
        }

        public static Sale? GetSaleById(string saleId)
        {
            using var context = new NordikContext();
            return context.Sales.Include(s => s.Items).FirstOrDefault(s => s.SaleId == saleId);
        }

        public static List<Sale> GetSalesByCustomer(string customerName)
        {
            using var context = new NordikContext();
            return context.Sales.Include(s => s.Items).Where(s => s.CustomerName == customerName).ToList();
        }

        public static List<Sale> GetSalesByDateRange(DateTime startDate, DateTime endDate)
        {
            using var context = new NordikContext();
            return context.Sales.Include(s => s.Items).Where(s => s.Date >= startDate && s.Date <= endDate).ToList();
        }

        public static void CreateSale(Sale sale) => AddSale(sale);

        public static void AddSale(Sale sale)
        {
            using var context = new NordikContext();
            if (string.IsNullOrEmpty(sale.SaleId))
            {
                var count = context.Sales.Count() + 1;
                sale.SaleId = $"SALE-{count:D6}";
            }
            
            context.Sales.Add(sale);
            
            // Update customer total purchases
            var customer = context.Customers.FirstOrDefault(c => c.Name == sale.CustomerName);
            if (customer != null)
            {
                customer.TotalPurchases += sale.Total;
                customer.TotalOrders++;
                customer.LastContactDate = DateTime.Now;
            }
            
            context.SaveChanges();
        }

        public static void UpdateSale(Sale sale)
        {
            using var context = new NordikContext();
            var existing = context.Sales.Include(s => s.Items).FirstOrDefault(s => s.SaleId == sale.SaleId);
            if (existing != null)
            {
                existing.Date = sale.Date;
                existing.CustomerName = sale.CustomerName;
                existing.PaymentStatus = sale.PaymentStatus;
                existing.PaymentMethod = sale.PaymentMethod;
                existing.Subtotal = sale.Subtotal;
                existing.Tax = sale.Tax;
                existing.Total = sale.Total;
                
                // Update items
                context.SaleItems.RemoveRange(existing.Items);
                existing.Items.Clear();
                foreach(var item in sale.Items)
                {
                    item.SaleId = sale.SaleId;
                    existing.Items.Add(item);
                }

                context.SaveChanges();
            }
        }

        public static void DeleteSale(string saleId)
        {
            using var context = new NordikContext();
            var sale = context.Sales.FirstOrDefault(s => s.SaleId == saleId);
            if (sale != null)
            {
                context.Sales.Remove(sale);
                context.SaveChanges();
            }
        }

        public static decimal GetTotalSalesForPeriod(DateTime startDate, DateTime endDate)
        {
            using var context = new NordikContext();
            return context.Sales
                .Where(s => s.Date >= startDate && s.Date <= endDate)
                .Sum(s => s.Total);
        }
    }
}
