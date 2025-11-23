using System;
using System.Collections.Generic;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents a purchase order to a supplier
    /// </summary>
    public class PurchaseOrder
    {
        public int PurchaseOrderId { get; set; }
        public string OrderId { get; set; } = string.Empty; // Display ID
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string SupplierContact { get; set; } = string.Empty;
        public List<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
        public decimal Subtotal { get; set; }
        public decimal TPS { get; set; } // 5% tax
        public decimal TVQ { get; set; } // 9.975% tax
        public decimal Total { get; set; }
        public string Status { get; set; } = "En attente";
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public void CalculateTotals()
        {
            Subtotal = 0;
            foreach (var item in Items)
            {
                Subtotal += item.Total;
            }
            TPS = Math.Round(Subtotal * 0.05m, 2);
            TVQ = Math.Round(Subtotal * 0.09975m, 2);
            Total = Subtotal + TPS + TVQ;
        }
    }

    /// <summary>
    /// Represents a line item in a purchase order
    /// </summary>
    public class PurchaseOrderItem
    {
        public int PurchaseOrderItemId { get; set; }
        public int PurchaseOrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductSku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Total => Quantity * UnitCost;
    }
}
