using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service for managing suppliers
    /// </summary>
    public static class SupplierService
    {
        public static List<Supplier> GetAllSuppliers()
        {
            using var context = new NordikContext();
            return context.Suppliers.ToList();
        }

        public static Supplier? GetSupplierById(int supplierId)
        {
            using var context = new NordikContext();
            return context.Suppliers.FirstOrDefault(s => s.SupplierId == supplierId);
        }

        public static Supplier? GetSupplierByName(string name)
        {
            using var context = new NordikContext();
            return context.Suppliers.FirstOrDefault(s => s.Name == name);
        }

        public static List<Supplier> GetActiveSuppliers()
        {
            using var context = new NordikContext();
            return context.Suppliers.Where(s => s.IsActive).ToList();
        }

        public static void AddSupplier(Supplier supplier)
        {
            using var context = new NordikContext();
            supplier.SupplierId = 0;
            supplier.CreatedDate = DateTime.Now;
            context.Suppliers.Add(supplier);
            context.SaveChanges();
        }

        public static void UpdateSupplier(Supplier supplier)
        {
            using var context = new NordikContext();
            var existing = context.Suppliers.FirstOrDefault(s => s.SupplierId == supplier.SupplierId);
            if (existing != null)
            {
                existing.Name = supplier.Name;
                existing.ContactPerson = supplier.ContactPerson;
                existing.Email = supplier.Email;
                existing.Phone = supplier.Phone;
                existing.Address = supplier.Address;
                existing.City = supplier.City;
                existing.Country = supplier.Country;
                existing.PaymentTerms = supplier.PaymentTerms;
                existing.IsActive = supplier.IsActive;
                
                context.SaveChanges();
            }
        }

        public static void DeleteSupplier(int supplierId)
        {
            using var context = new NordikContext();
            var supplier = context.Suppliers.FirstOrDefault(s => s.SupplierId == supplierId);
            if (supplier != null)
            {
                context.Suppliers.Remove(supplier);
                context.SaveChanges();
            }
        }
    }
}
