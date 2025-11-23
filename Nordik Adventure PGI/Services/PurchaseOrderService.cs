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
                existing.Status = order.Status;
                existing.ExpectedDeliveryDate = order.ExpectedDeliveryDate;
                existing.ActualDeliveryDate = order.ActualDeliveryDate;
                existing.Notes = order.Notes;
                
                // Update other fields if necessary, but usually status is the main one changing after creation
                
                context.SaveChanges();
            }
        }
    }
}
