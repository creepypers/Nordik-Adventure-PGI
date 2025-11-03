using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;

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
            
            LoadTestData();
            UpdateStatistics();
        }

        private void LoadTestData()
        {
            decimal balance = 0;

            // Solde initial
            var initialEntry = new AccountingEntry
            {
                EntryId = "E-2025-001",
                Date = DateTime.Now.AddMonths(-1),
                Type = "Solde initial",
                Description = "Solde d'ouverture",
                Reference = "INIT",
                Debit = 10000m,
                Credit = 0,
                Balance = 10000m,
                Category = "Capital"
            };
            balance = initialEntry.Balance;
            Entries.Add(initialEntry);

            // Vente
            var saleEntry = new AccountingEntry
            {
                EntryId = "E-2025-002",
                Date = DateTime.Now.AddDays(-5),
                Type = "Vente",
                Description = "Vente équipement camping - Jean Tremblay",
                Reference = "V-2025-001",
                Debit = 1311.44m,
                Credit = 0,
                Category = "Revenus"
            };
            balance += saleEntry.Debit;
            saleEntry.Balance = balance;
            Entries.Add(saleEntry);

            // Achat
            var purchaseEntry = new AccountingEntry
            {
                EntryId = "E-2025-003",
                Date = DateTime.Now.AddDays(-3),
                Type = "Achat",
                Description = "Commande fournisseur - Équipements Nordik",
                Reference = "CA-2025-001",
                Debit = 0,
                Credit = 2500m,
                Category = "Achats"
            };
            balance -= purchaseEntry.Credit;
            purchaseEntry.Balance = balance;
            Entries.Add(purchaseEntry);

            // Salaire
            var salaryEntry = new AccountingEntry
            {
                EntryId = "E-2025-004",
                Date = DateTime.Now.AddDays(-2),
                Type = "Salaire",
                Description = "Salaire employé - Janvier 2025",
                Reference = "SAL-2025-01",
                Debit = 0,
                Credit = 3500m,
                Category = "Salaires"
            };
            balance -= salaryEntry.Credit;
            salaryEntry.Balance = balance;
            Entries.Add(salaryEntry);

            // Loyer
            var rentEntry = new AccountingEntry
            {
                EntryId = "E-2025-005",
                Date = DateTime.Now.AddDays(-1),
                Type = "Loyer",
                Description = "Loyer boutique - Janvier 2025",
                Reference = "LOYER-01",
                Debit = 0,
                Credit = 1500m,
                Category = "Loyer"
            };
            balance -= rentEntry.Credit;
            rentEntry.Balance = balance;
            Entries.Add(rentEntry);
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
            var dialog = new AddExpenseWindow();
            if (dialog.ShowDialog() == true && dialog.CreatedExpense != null)
            {
                AddExpenseEntry(dialog.CreatedExpense);
                
                MessageBox.Show(
                    $"Écriture comptable ajoutée!\n\n" +
                    $"Type: {dialog.CreatedExpense.Category}\n" +
                    $"Montant: {dialog.CreatedExpense.Amount:C}",
                    "Succès",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        public void AddEntry(AccountingEntry entry)
        {
            decimal lastBalance = Entries.LastOrDefault()?.Balance ?? 0;
            entry.Balance = lastBalance + entry.Debit - entry.Credit;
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
