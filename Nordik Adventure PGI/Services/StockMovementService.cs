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
