using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class AccountingPage : UserControl
    {
        public ObservableCollection<AccountingEntry> Entries { get; set; }

        public AccountingPage()
        {
            InitializeComponent();
            Entries = new ObservableCollection<AccountingEntry>();
            AccountingDataGrid.ItemsSource = Entries;
            
            LoadEntries();
            UpdateStatistics();
        }

        private void LoadEntries()
        {
            Entries.Clear();
            var entries = AccountingService.GetAllEntries().OrderBy(e => e.Date);
            
            decimal runningBalance = 0;
            foreach (var entry in entries)
            {
                // Recalculate running balance to ensure consistency
                runningBalance += entry.Debit - entry.Credit;
                entry.Balance = runningBalance;
                Entries.Add(entry);
            }
        }

        private void UpdateStatistics()
        {
            var thisMonth = Entries.Where(e => e.Date.Month == DateTime.Now.Month && e.Date.Year == DateTime.Now.Year);
            
            int transactionCount = thisMonth.Count();
            decimal totalDebits = thisMonth.Sum(e => e.Debit);
            decimal totalCredits = thisMonth.Sum(e => e.Credit);
            decimal currentBalance = Entries.LastOrDefault()?.Balance ?? 0;

            TransactionsCard.Value = transactionCount.ToString();
            DebitsCard.Value = $"{totalDebits:C}";
            CreditsCard.Value = $"{totalCredits:C}";
            BalanceCard.Value = $"{currentBalance:C}";
        }

        private void AddEntry_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddAccountingEntryWindow();
            if (dialog.ShowDialog() == true && dialog.DebitEntry != null && dialog.CreditEntry != null)
            {
                // Add both entries (Debit and Credit)
                AddEntry(dialog.DebitEntry);
                AddEntry(dialog.CreditEntry);
                
                MessageBox.Show(
                    "Écriture comptable ajoutée avec succès!",
                    "Succès",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        public void AddEntry(AccountingEntry entry)
        {
            decimal lastBalance = Entries.LastOrDefault()?.Balance ?? 0;
            entry.Balance = lastBalance + entry.Debit - entry.Credit;
            
            // Save to database
            AccountingService.AddEntry(entry);
            
            Entries.Add(entry);
            UpdateStatistics();
        }

        public void AddSaleEntry(Sale sale)
        {
            var entry = new AccountingEntry
            {
                EntryId = $"E-{DateTime.Now:yyyy}-{Entries.Count + 1:D3}",
                Date = sale.Date,
                Type = "Vente",
                Description = $"Vente - {sale.CustomerName}",
                Reference = sale.SaleId,
                Debit = sale.Total,
                Credit = 0,
                Category = "Revenus"
            };
            AddEntry(entry);
        }

        public void AddPurchaseEntry(PurchaseOrder purchase)
        {
            var entry = new AccountingEntry
            {
                EntryId = $"E-{DateTime.Now:yyyy}-{Entries.Count + 1:D3}",
                Date = purchase.OrderDate,
                Type = "Achat",
                Description = $"Achat fournisseur - {purchase.SupplierName}",
                Reference = purchase.OrderId,
                Debit = 0,
                Credit = purchase.Total,
                Category = "Achats"
            };
            AddEntry(entry);
        }

        public void AddExpenseEntry(Expense expense)
        {
            var entry = new AccountingEntry
            {
                EntryId = $"E-{DateTime.Now:yyyy}-{Entries.Count + 1:D3}",
                Date = expense.Date,
                Type = expense.Category,
                Description = expense.Description,
                Reference = expense.Reference,
                Debit = 0,
                Credit = expense.Amount,
                Category = expense.Category
            };
            AddEntry(entry);
        }
    }
}
