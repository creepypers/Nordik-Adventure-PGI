using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Nordik_Adventure_PGI.Data;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    public static class PurchaseOrderService
    {
        public static List<PurchaseOrder> GetAllPurchaseOrders()
        {
            using var context = new NordikContext();
            return context.PurchaseOrders
                .Include(po => po.Items)
                .ToList();
        }

        public static PurchaseOrder? GetPurchaseOrderById(int id)
        {
            using var context = new NordikContext();
            return context.PurchaseOrders
                .Include(po => po.Items)
                .FirstOrDefault(po => po.PurchaseOrderId == id);
        }

        public static void AddPurchaseOrder(PurchaseOrder order)
        {
            using var context = new NordikContext();
            order.PurchaseOrderId = 0;
            // Ensure items have ID 0
            foreach (var item in order.Items)
            {
                item.PurchaseOrderItemId = 0;
            }
            context.PurchaseOrders.Add(order);
            context.SaveChanges();
        }

        public static void UpdatePurchaseOrder(PurchaseOrder order)
        {
            using var context = new NordikContext();
            var existing = context.PurchaseOrders
                .Include(po => po.Items)
                .FirstOrDefault(po => po.PurchaseOrderId == order.PurchaseOrderId);

            if (existing != null)
            {
                bool wasConfirmed = existing.Status == "Confirmée" || existing.Status == "Livrée";
                bool isNowConfirmed = order.Status == "Confirmée" || order.Status == "Livrée";

                existing.Status = order.Status;
                existing.ExpectedDeliveryDate = order.ExpectedDeliveryDate;
                existing.ActualDeliveryDate = order.ActualDeliveryDate;
                existing.Notes = order.Notes;
                
                // Update other fields if necessary, but usually status is the main one changing after creation
                
                context.SaveChanges();

                // Create Accounting Entries if status changed to Confirmed/Delivered
                if (!wasConfirmed && isNowConfirmed)
                {
                    // Update Stock for each item
                    foreach (var item in existing.Items)
                    {
                        var product = context.Products.FirstOrDefault(p => p.ProductId == item.ProductId);
                        if (product != null)
                        {
                            product.StockQuantity += item.Quantity;
                            
                            // Update Last Supply Date
                            product.StockEntryDate = DateTime.Now;
                        }
                    }
                    context.SaveChanges();

                    // 1. Debit Inventory (Stock)
                    AccountingService.AddEntry(new AccountingEntry
                    {
                        Date = DateTime.Now,
                        Type = "Actif",
                        Category = "Stock",
                        Description = $"Achat Stock - Commande #{existing.OrderNumber}",
                        Debit = existing.Subtotal,
                        Credit = 0,
                        Account = "Stock",
                        Reference = existing.OrderNumber
                    });

                    // 2. Debit Taxes Receivable
                    if (existing.TPS + existing.TVQ > 0)
                    {
                        AccountingService.AddEntry(new AccountingEntry
                        {
                            Date = DateTime.Now,
                            Type = "Actif",
                            Category = "Taxes",
                            Description = $"Taxes sur Achat #{existing.OrderNumber}",
                            Debit = existing.TPS + existing.TVQ,
                            Credit = 0,
                            Account = "Taxes à recevoir",
                            Reference = existing.OrderNumber
                        });
                    }

                    // 3. Credit Accounts Payable (Fournisseurs)
                    AccountingService.AddEntry(new AccountingEntry
                    {
                        Date = DateTime.Now,
                        Type = "Passif",
                        Category = "Dettes",
                        Description = $"Dette Fournisseur - {existing.SupplierName}",
                        Debit = 0,
                        Credit = existing.Total,
                        Account = "Comptes Fournisseurs",
                        Reference = existing.OrderNumber
                    });
                }
            }
        }
    }
}
