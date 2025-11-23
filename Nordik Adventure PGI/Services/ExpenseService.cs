using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;

namespace Nordik_Adventure_PGI.Services
{
    /// <summary>
    /// Service for managing expenses
    /// </summary>
    public static class ExpenseService
    {
        public static List<Expense> GetAllExpenses()
        {
            using var context = new NordikContext();
            return context.Expenses.ToList();
        }

        public static Expense? GetExpenseById(string expenseId)
        {
            using var context = new NordikContext();
            return context.Expenses.FirstOrDefault(e => e.ExpenseId == expenseId);
        }

        public static List<Expense> GetExpensesByCategory(string category)
        {
            using var context = new NordikContext();
            return context.Expenses.Where(e => e.Category == category).ToList();
        }

        public static List<Expense> GetExpensesByDateRange(DateTime startDate, DateTime endDate)
        {
            using var context = new NordikContext();
            return context.Expenses.Where(e => e.Date >= startDate && e.Date <= endDate).ToList();
        }

        public static void AddExpense(Expense expense)
        {
            using var context = new NordikContext();
            // Ensure ID is generated if empty
            if (string.IsNullOrEmpty(expense.ExpenseId))
            {
                expense.ExpenseId = $"EXP-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4)}";
            }
            context.Expenses.Add(expense);
            context.SaveChanges();
        }

        public static void UpdateExpense(Expense expense)
        {
            using var context = new NordikContext();
            var existing = context.Expenses.FirstOrDefault(e => e.ExpenseId == expense.ExpenseId);
            if (existing != null)
            {
                existing.Date = expense.Date;
                existing.Category = expense.Category;
                existing.Description = expense.Description;
                existing.Amount = expense.Amount;
                existing.PaymentMethod = expense.PaymentMethod;
                existing.Vendor = expense.Vendor;
                existing.Status = expense.Status;
                existing.Notes = expense.Notes;
                existing.ReceiptNumber = expense.ReceiptNumber;
                existing.IsRecurring = expense.IsRecurring;
                
                context.SaveChanges();
            }
        }

        public static void DeleteExpense(string expenseId)
        {
            using var context = new NordikContext();
            var expense = context.Expenses.FirstOrDefault(e => e.ExpenseId == expenseId);
            if (expense != null)
            {
                context.Expenses.Remove(expense);
                context.SaveChanges();
            }
        }

        public static decimal GetTotalExpensesForPeriod(DateTime startDate, DateTime endDate)
        {
            using var context = new NordikContext();
            return context.Expenses
                .Where(e => e.Date >= startDate && e.Date <= endDate)
                .Sum(e => e.Amount);
        }
    }
}
