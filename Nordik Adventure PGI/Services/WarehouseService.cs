using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Data;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    public static class WarehouseService
    {
        public static List<Warehouse> GetAllWarehouses()
        {
            using var context = new NordikContext();
            return context.Warehouses.ToList();
        }

        public static List<Warehouse> GetActiveWarehouses()
        {
            using var context = new NordikContext();
            return context.Warehouses.Where(w => w.IsActive).ToList();
        }

        public static Warehouse? GetDefaultWarehouse()
        {
            using var context = new NordikContext();
            return context.Warehouses.FirstOrDefault();
        }
        
        public static void EnsureDefaultWarehouseExists()
        {
            using var context = new NordikContext();
            if (!context.Warehouses.Any())
            {
                context.Warehouses.Add(new Warehouse
                {
                    Name = "Entrepôt Principal",
                    LocationCode = "MAIN",
                    Description = "Entrepôt par défaut",
                    IsActive = true
                });
                context.SaveChanges();
            }
        }
    }
}
