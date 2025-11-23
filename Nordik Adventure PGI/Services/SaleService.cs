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

            // Create Accounting Entries
            // 1. Debit Accounts Receivable (Clients)
            AccountingService.AddEntry(new AccountingEntry
            {
                Date = sale.Date,
                Type = "Revenu",
                Category = "Ventes",
                Description = $"Vente #{sale.SaleId} - {sale.CustomerName}",
                Debit = sale.Total,
                Credit = 0,
                Account = "Comptes Clients",
                Reference = sale.SaleId
            });

            // 2. Credit Sales Revenue
            AccountingService.AddEntry(new AccountingEntry
            {
                Date = sale.Date,
                Type = "Revenu",
                Category = "Ventes",
                Description = $"Revenu Vente #{sale.SaleId}",
                Debit = 0,
                Credit = sale.Subtotal,
                Account = "Ventes de marchandises",
                Reference = sale.SaleId
            });

            // 3. Credit Taxes Payable
            if (sale.Tax > 0)
            {
                AccountingService.AddEntry(new AccountingEntry
                {
                    Date = sale.Date,
                    Type = "Passif",
                    Category = "Taxes",
                    Description = $"Taxes sur Vente #{sale.SaleId}",
                    Debit = 0,
                    Credit = sale.Tax,
                    Account = "Taxes à payer",
                    Reference = sale.SaleId
                });
            }

            // 4. COGS (Cost of Goods Sold) and Inventory Reduction
            foreach (var item in sale.Items)
            {
                var product = context.Products.FirstOrDefault(p => p.ProductId == item.ProductId);
                if (product != null)
                {
                    // Update Stock
                    product.StockQuantity -= item.Quantity;

                    // Accounting
                    decimal totalCost = product.Cost * item.Quantity;

                    // Debit COGS
                    AccountingService.AddEntry(new AccountingEntry
                    {
                        Date = sale.Date,
                        Type = "Charge",
                        Category = "Ventes",
                        Description = $"Coût des marchandises - {product.Name}",
                        Debit = totalCost,
                        Credit = 0,
                        Account = "Coût des marchandises vendues",
                        Reference = sale.SaleId
                    });

                    // Credit Inventory
                    AccountingService.AddEntry(new AccountingEntry
                    {
                        Date = sale.Date,
                        Type = "Actif",
                        Category = "Stock",
                        Description = $"Sortie Stock Vente - {product.Name}",
                        Debit = 0,
                        Credit = totalCost,
                        Account = "Stock de marchandises",
                        Reference = sale.SaleId
                    });
                }
            }
            context.SaveChanges();

            // 5. Immediate Payment (if applicable)
            if (sale.PaymentStatus == "Payé")
            {
                // Debit Bank
                AccountingService.AddEntry(new AccountingEntry
                {
                    Date = sale.Date,
                    Type = "Actif",
                    Category = "Liquidités",
                    Description = $"Paiement Vente #{sale.SaleId}",
                    Debit = sale.Total,
                    Credit = 0,
                    Account = "Banque",
                    Reference = sale.SaleId
                });

                // Credit Accounts Receivable (to clear the debt created in step 1)
                AccountingService.AddEntry(new AccountingEntry
                {
                    Date = sale.Date,
                    Type = "Actif",
                    Category = "Créances",
                    Description = $"Règlement Vente #{sale.SaleId}",
                    Debit = 0,
                    Credit = sale.Total,
                    Account = "Comptes Clients",
                    Reference = sale.SaleId
                });
            }

            // 4. COGS (Cost of Goods Sold) and Inventory Reduction
            foreach (var item in sale.Items)
            {
                var product = context.Products.FirstOrDefault(p => p.ProductId == item.ProductId);
                if (product != null)
                {
                    // Update Stock
                    product.StockQuantity -= item.Quantity;

                    // Accounting
                    decimal totalCost = product.Cost * item.Quantity;

                    // Debit COGS
                    AccountingService.AddEntry(new AccountingEntry
                    {
                        Date = sale.Date,
                        Type = "Charge",
                        Category = "Ventes",
                        Description = $"Coût des marchandises - {product.Name}",
                        Debit = totalCost,
                        Credit = 0,
                        Account = "Coût des marchandises vendues",
                        Reference = sale.SaleId
                    });

                    // Credit Inventory
                    AccountingService.AddEntry(new AccountingEntry
                    {
                        Date = sale.Date,
                        Type = "Actif",
                        Category = "Stock",
                        Description = $"Sortie Stock Vente - {product.Name}",
                        Debit = 0,
                        Credit = totalCost,
                        Account = "Stock de marchandises",
                        Reference = sale.SaleId
                    });
                }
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
