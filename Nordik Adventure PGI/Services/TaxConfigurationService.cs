using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Data;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    public class TaxConfigurationService
    {
        public static List<TaxConfiguration> GetAllTaxConfigurations()
        {
            using (var context = new NordikContext())
            {
                return context.TaxConfigurations.ToList();
            }
        }

        public static void AddTaxConfiguration(TaxConfiguration tax)
        {
            using (var context = new NordikContext())
            {
                context.TaxConfigurations.Add(tax);
                context.SaveChanges();
            }
        }

        public static void UpdateTaxConfiguration(TaxConfiguration tax)
        {
            using (var context = new NordikContext())
            {
                context.TaxConfigurations.Update(tax);
                context.SaveChanges();
            }
        }

        public static void DeleteTaxConfiguration(int taxId)
        {
            using (var context = new NordikContext())
            {
                var tax = context.TaxConfigurations.Find(taxId);
                if (tax != null)
                {
                    context.TaxConfigurations.Remove(tax);
                    context.SaveChanges();
                }
            }
        }
    }
}
