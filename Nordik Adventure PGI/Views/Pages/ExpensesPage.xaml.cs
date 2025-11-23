using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.Views.Pages
{
    public partial class ExpensesPage : UserControl
    {
        public ObservableCollection<Expense> Expenses { get; set; }
        private ObservableCollection<Expense> AllExpenses { get; set; }

        public ExpensesPage()
        {
            InitializeComponent();
            Expenses = new ObservableCollection<Expense>();
            AllExpenses = new ObservableCollection<Expense>();
            ExpensesDataGrid.ItemsSource = Expenses;
            
            LoadExpenses();
            UpdateStatistics();
        }

        private void LoadExpenses()
        {
            Expenses.Clear();
            AllExpenses.Clear();
            
            var expenses = ExpenseService.GetAllExpenses().OrderByDescending(e => e.Date);

            foreach (var expense in expenses)
            {
                Expenses.Add(expense);
                AllExpenses.Add(expense);
            }
        }

        private void UpdateStatistics()
        {
            var thisMonth = Expenses.Where(e => e.Date.Month == DateTime.Now.Month && e.Date.Year == DateTime.Now.Year);
            
            decimal totalMonth = thisMonth.Sum(e => e.Amount);
            decimal pending = Expenses.Where(e => e.Status == "En attente").Sum(e => e.Amount);
            int count = Expenses.Count;
            
            // Calcul moyenne sur 3 mois (simulé)
            decimal average = totalMonth; // Simplification pour l'exemple

            TotalMonthCard.Value = $"{totalMonth:C}";
            AverageCard.Value = $"{average:C}";
            PendingCard.Value = $"{pending:C}";
            CountCard.Value = count.ToString();
        }

        private void AddExpense_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddExpenseWindow();
            if (dialog.ShowDialog() == true && dialog.CreatedExpense != null)
            {
                Expenses.Add(dialog.CreatedExpense);
                AllExpenses.Add(dialog.CreatedExpense);
                UpdateStatistics();
                
                MessageBox.Show(
                    $"Dépense enregistrée avec succès!\n\n" +
                    $"Catégorie: {dialog.CreatedExpense.Category}\n" +
                    $"Montant: {dialog.CreatedExpense.Amount:C}\n" +
                    $"Fournisseur: {dialog.CreatedExpense.Supplier}",
                    "Succès",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchTextBox.Text.ToLower();
            
            if (string.IsNullOrWhiteSpace(searchText))
            {
                Expenses.Clear();
                foreach (var expense in AllExpenses)
                    Expenses.Add(expense);
            }
            else
            {
                var filtered = AllExpenses.Where(exp =>
                    exp.Description.ToLower().Contains(searchText) ||
                    exp.Category.ToLower().Contains(searchText) ||
                    exp.Supplier.ToLower().Contains(searchText) ||
                    exp.ExpenseId.ToLower().Contains(searchText)
                ).ToList();

                Expenses.Clear();
                foreach (var expense in filtered)
                    Expenses.Add(expense);
            }
        }
    }
}
