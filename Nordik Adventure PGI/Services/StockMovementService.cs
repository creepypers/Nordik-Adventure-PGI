using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;

namespace Nordik_Adventure_PGI.Services
{
    public static class StockMovementService
    {
        public static List<StockMovement> GetAllMovements()
        {
            using var context = new NordikContext();
            return context.StockMovements.ToList();
        }

        public static void AddMovement(StockMovement movement)
        {
            using var context = new NordikContext();
            
            // Update Product Stock
            var product = context.Products.FirstOrDefault(p => p.ProductId == movement.ProductId);
            if (product != null)
            {
                // Determine change direction based on Type if Quantity is absolute
                // Assuming Quantity is always positive in UI, and Type determines sign
                int change = movement.Quantity;
                if (movement.Type == "Out" || movement.Type == "Perte" || movement.Type == "Vol" || movement.Type == "Vente")
                {
                    change = -Math.Abs(movement.Quantity);
                }
                else if (movement.Type == "In" || movement.Type == "Retour" || movement.Type == "Achat")
                {
                    change = Math.Abs(movement.Quantity);
                }
                // For "Adjustment", we assume Quantity is the signed difference or we handle it specifically.
                // Let's assume Adjustment uses signed Quantity or follows In/Out logic if specified.
                // If Type is just "Adjustment", we might need more info. 
                // But for now, let's assume standard types.

                product.StockQuantity += change;
                
                // Update movement snapshots
                movement.StockBefore = product.StockQuantity - change;
                movement.StockAfter = product.StockQuantity;

                // Accounting for Adjustments (Loss/Gain/Theft)
                // Sales and Purchases are handled in their respective services
                if (movement.Type == "Perte" || movement.Type == "Vol" || movement.Type == "Ajustement")
                {
                    decimal cost = product.Cost;
                    decimal totalValue = Math.Abs(change) * cost;

                    if (change < 0) // Loss
                    {
                        AccountingService.AddEntry(new AccountingEntry
                        {
                            Date = movement.Date,
                            Type = "Charge",
                            Category = "Ajustement Stock",
                            Description = $"{movement.Type} - {product.Name}",
                            Debit = totalValue,
                            Credit = 0,
                            Account = "Pertes sur stocks",
                            Reference = $"MVT-{movement.Reference}"
                        });

                        AccountingService.AddEntry(new AccountingEntry
                        {
                            Date = movement.Date,
                            Type = "Actif",
                            Category = "Stock",
                            Description = $"Réduction Stock ({movement.Type}) - {product.Name}",
                            Debit = 0,
                            Credit = totalValue,
                            Account = "Stock de marchandises",
                            Reference = $"MVT-{movement.Reference}"
                        });
                    }
                    else if (change > 0) // Gain
                    {
                        AccountingService.AddEntry(new AccountingEntry
                        {
                            Date = movement.Date,
                            Type = "Actif",
                            Category = "Stock",
                            Description = $"Ajout Stock ({movement.Type}) - {product.Name}",
                            Debit = totalValue,
                            Credit = 0,
                            Account = "Stock de marchandises",
                            Reference = $"MVT-{movement.Reference}"
                        });

                        AccountingService.AddEntry(new AccountingEntry
                        {
                            Date = movement.Date,
                            Type = "Revenu",
                            Category = "Ajustement Stock",
                            Description = $"Gain Stock ({movement.Type}) - {product.Name}",
                            Debit = 0,
                            Credit = totalValue,
                            Account = "Gains sur stocks",
                            Reference = $"MVT-{movement.Reference}"
                        });
                    }
                }
            }

            movement.MovementId = 0;
            context.StockMovements.Add(movement);
            context.SaveChanges();
        }

        public static List<StockMovement> GetMovementsByProduct(int productId)
        {
            using var context = new NordikContext();
            return context.StockMovements.Where(m => m.ProductId == productId).ToList();
        }
    }
}
