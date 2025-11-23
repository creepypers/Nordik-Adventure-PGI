using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;
using Microsoft.EntityFrameworkCore;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service for managing invoices
    /// </summary>
    public static class InvoiceService
    {
        public static List<Invoice> GetAllInvoices()
        {
            using var context = new NordikContext();
            return context.Invoices.Include(i => i.Sale).ToList();
        }

        public static Invoice? GetInvoiceById(int invoiceId)
        {
            using var context = new NordikContext();
            return context.Invoices.Include(i => i.Sale).FirstOrDefault(i => i.InvoiceId == invoiceId);
        }

        public static Invoice? GetInvoiceByNumber(string invoiceNumber)
        {
            using var context = new NordikContext();
            return context.Invoices.Include(i => i.Sale).FirstOrDefault(i => i.InvoiceNumber == invoiceNumber);
        }

        public static List<Invoice> GetInvoicesByCustomer(string customerName)
        {
            using var context = new NordikContext();
            return context.Invoices.Include(i => i.Sale).Where(i => i.CustomerName == customerName).ToList();
        }

        public static List<Invoice> GetOverdueInvoices()
        {
            using var context = new NordikContext();
            var today = DateTime.Now;
            return context.Invoices.Include(i => i.Sale)
                .Where(i => i.DueDate < today && i.Status != "Payé")
                .ToList();
        }

        public static Invoice CreateInvoiceFromSale(Sale sale)
        {
            using var context = new NordikContext();
            var count = context.Invoices.Count() + 1;
            var invoice = new Invoice
            {
                InvoiceId = 0,
                InvoiceNumber = $"INV-{DateTime.Now:yyyyMMdd}-{count:D4}",
                InvoiceDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(30),
                CustomerName = sale.CustomerName,
                SaleId = sale.SaleId,
                Status = sale.PaymentStatus == "Payé" ? "Payé" : "En attente",
                CreatedDate = DateTime.Now
            };

            context.Invoices.Add(invoice);
            context.SaveChanges();
            return invoice;
        }

        public static void CreateInvoice(Invoice invoice)
        {
            AddInvoice(invoice);
        }

        public static void AddInvoice(Invoice invoice)
        {
            using var context = new NordikContext();
            invoice.InvoiceId = 0;
            if (string.IsNullOrEmpty(invoice.InvoiceNumber))
            {
                var count = context.Invoices.Count() + 1;
                invoice.InvoiceNumber = $"INV-{DateTime.Now:yyyyMMdd}-{count:D4}";
            }
            invoice.CreatedDate = DateTime.Now;
            
            if (invoice.Sale != null && string.IsNullOrEmpty(invoice.SaleId))
            {
                invoice.SaleId = invoice.Sale.SaleId;
                context.Entry(invoice.Sale).State = EntityState.Unchanged;
            }

            context.Invoices.Add(invoice);
            context.SaveChanges();
        }

        public static void UpdateInvoice(Invoice invoice)
        {
            using var context = new NordikContext();
            var existing = context.Invoices.FirstOrDefault(i => i.InvoiceId == invoice.InvoiceId);
            if (existing != null)
            {
                existing.InvoiceNumber = invoice.InvoiceNumber;
                existing.InvoiceDate = invoice.InvoiceDate;
                existing.DueDate = invoice.DueDate;
                existing.CustomerName = invoice.CustomerName;
                existing.Status = invoice.Status;
                existing.SaleId = invoice.SaleId;
                
                context.SaveChanges();
            }
        }

        public static void DeleteInvoice(int invoiceId)
        {
            using var context = new NordikContext();
            var invoice = context.Invoices.FirstOrDefault(i => i.InvoiceId == invoiceId);
            if (invoice != null)
            {
                context.Invoices.Remove(invoice);
                context.SaveChanges();
            }
        }

        public static void MarkAsPaid(int invoiceId)
        {
            using var context = new NordikContext();
            var invoice = context.Invoices.FirstOrDefault(i => i.InvoiceId == invoiceId);
            if (invoice != null)
            {
                invoice.Status = "Payé";
                context.SaveChanges();
            }
        }
    }
}
