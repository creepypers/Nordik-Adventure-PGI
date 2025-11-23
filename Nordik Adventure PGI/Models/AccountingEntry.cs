using System;
using System.ComponentModel.DataAnnotations;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents an accounting entry for double-entry bookkeeping
    /// </summary>
    public class AccountingEntry
    {
        [Key]
        public string EntryId { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public string Type { get; set; } = string.Empty; // Income, Expense, Asset, Liability
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Balance { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string Account { get; set; } = string.Empty;
        public bool IsReconciled { get; set; } = false;
    }
}
