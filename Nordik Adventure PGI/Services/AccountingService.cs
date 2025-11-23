using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;

namespace Nordik_Adventure_PGI.Services
{
    public static class AccountingService
    {
        public static List<AccountingEntry> GetAllEntries()
        {
            using var context = new NordikContext();
            return context.AccountingEntries.ToList();
        }

        public static void AddEntry(AccountingEntry entry)
        {
            using var context = new NordikContext();
            if (string.IsNullOrEmpty(entry.EntryId))
            {
                entry.EntryId = Guid.NewGuid().ToString();
            }
            context.AccountingEntries.Add(entry);
            context.SaveChanges();
        }

        public static List<AccountingEntry> GetEntriesByType(string type)
        {
            using var context = new NordikContext();
            return context.AccountingEntries.Where(e => e.Type == type).ToList();
        }

        public static List<AccountingEntry> GetEntriesByDateRange(DateTime startDate, DateTime endDate)
        {
            using var context = new NordikContext();
            return context.AccountingEntries.Where(e => e.Date >= startDate && e.Date <= endDate).ToList();
        }
    }
}
