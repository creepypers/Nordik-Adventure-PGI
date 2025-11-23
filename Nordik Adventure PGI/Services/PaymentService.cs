using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service for managing payments
    /// </summary>
    public static class PaymentService
    {
        public static List<Payment> GetAllPayments()
        {
            using var context = new NordikContext();
            return context.Payments.ToList();
        }

        public static Payment? GetPaymentById(int paymentId)
        {
            using var context = new NordikContext();
            return context.Payments.FirstOrDefault(p => p.PaymentId == paymentId);
        }

        public static void AddPayment(Payment payment)
        {
            using var context = new NordikContext();
            payment.PaymentId = 0;
            context.Payments.Add(payment);
            context.SaveChanges();
        }

        public static void UpdatePayment(Payment payment)
        {
            using var context = new NordikContext();
            var existing = context.Payments.FirstOrDefault(p => p.PaymentId == payment.PaymentId);
            if (existing != null)
            {
                existing.Date = payment.Date;
                existing.Amount = payment.Amount;
                existing.PaymentMethod = payment.PaymentMethod;
                existing.Reference = payment.Reference;
                existing.CustomerName = payment.CustomerName;
                existing.InvoiceNumber = payment.InvoiceNumber;
                existing.Status = payment.Status;
                existing.Notes = payment.Notes;
                existing.TransactionId = payment.TransactionId;
                
                context.SaveChanges();
            }
        }

        public static void DeletePayment(int paymentId)
        {
            using var context = new NordikContext();
            var payment = context.Payments.FirstOrDefault(p => p.PaymentId == paymentId);
            if (payment != null)
            {
                context.Payments.Remove(payment);
                context.SaveChanges();
            }
        }
    }
}
