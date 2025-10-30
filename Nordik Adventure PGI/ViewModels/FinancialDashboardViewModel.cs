using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.ViewModels
{
    public class FinancialDashboardViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Sale> Sales { get; set; }
        public ObservableCollection<Invoice> Invoices { get; set; }
        public ObservableCollection<Payment> Payments { get; set; }
        public ObservableCollection<PurchaseOrder> PurchaseOrders { get; set; }
        public ObservableCollection<Expense> Expenses { get; set; }

        private decimal _totalSales;
        private decimal _totalExpenses;
        private decimal _netProfit;
        private decimal _pendingPayments;
        private int _unpaidInvoices;

        public FinancialDashboardViewModel()
        {
            Sales = new ObservableCollection<Sale>();
            Invoices = new ObservableCollection<Invoice>();
            Payments = new ObservableCollection<Payment>();
            PurchaseOrders = new ObservableCollection<PurchaseOrder>();
            Expenses = new ObservableCollection<Expense>();

            // Données de test
            LoadTestData();
            CalculateFinancialSummary();
        }

        public decimal TotalSales
        {
            get => _totalSales;
            set { _totalSales = value; OnPropertyChanged(nameof(TotalSales)); }
        }

        public decimal TotalExpenses
        {
            get => _totalExpenses;
            set { _totalExpenses = value; OnPropertyChanged(nameof(TotalExpenses)); }
        }

        public decimal NetProfit
        {
            get => _netProfit;
            set { _netProfit = value; OnPropertyChanged(nameof(NetProfit)); }
        }

        public decimal PendingPayments
        {
            get => _pendingPayments;
            set { _pendingPayments = value; OnPropertyChanged(nameof(PendingPayments)); }
        }

        public int UnpaidInvoices
        {
            get => _unpaidInvoices;
            set { _unpaidInvoices = value; OnPropertyChanged(nameof(UnpaidInvoices)); }
        }

        public string FormattedTotalSales => $"{TotalSales:C}";
        public string FormattedTotalExpenses => $"{TotalExpenses:C}";
        public string FormattedNetProfit => $"{NetProfit:C}";
        public string FormattedPendingPayments => $"{PendingPayments:C}";

        // Propriétés pour la page Factures
        public int PaidInvoicesCount => Invoices.Count(i => i.Status == "Payée");
        public int UnpaidInvoicesCount => Invoices.Count(i => i.Status == "Non payée");
        public string TotalInvoicesAmount => $"{Invoices.Sum(i => i.Sale?.Total ?? 0):C}";

        // Propriétés pour la page Paiements
        public int ReceivedPaymentsCount => Payments.Count(p => p.Status == "Reçu");
        public int PendingPaymentsCount => Payments.Count(p => p.Status == "En attente");
        public string TotalPaymentsAmount => $"{Payments.Sum(p => p.Amount):C}";

        // Propriétés pour la page Achats
        public int PendingOrdersCount => PurchaseOrders.Count(po => po.Status == "En attente");
        public int ConfirmedOrdersCount => PurchaseOrders.Count(po => po.Status == "Confirmée" || po.Status == "Reçu");
        public string TotalOrdersAmount => $"{PurchaseOrders.Sum(po => po.Total):C}";

        private void LoadTestData()
        {
            // Ventes de test
            var sale1 = new Sale
            {
                SaleId = "V-2025-001",
                Date = DateTime.Now.AddDays(-5),
                CustomerName = "Jean Tremblay",
                PaymentStatus = "Payé",
                PaymentMethod = "Carte de crédit"
            };
            sale1.Items = new System.Collections.Generic.List<SaleItem>
            {
                new SaleItem { ProductSku = "TENT-001", ProductName = "Tente 4 saisons", Quantity = 2, UnitPrice = 450.00m },
                new SaleItem { ProductSku = "BAG-001", ProductName = "Sac de couchage", Quantity = 2, UnitPrice = 120.00m }
            };
            sale1.CalculateTotals();
            Sales.Add(sale1);

            var sale2 = new Sale
            {
                SaleId = "V-2025-002",
                Date = DateTime.Now.AddDays(-3),
                CustomerName = "Marie Dubois",
                PaymentStatus = "En attente",
                PaymentMethod = "Virement"
            };
            sale2.Items = new System.Collections.Generic.List<SaleItem>
            {
                new SaleItem { ProductSku = "BOOT-001", ProductName = "Bottes de randonnée", Quantity = 1, UnitPrice = 180.00m }
            };
            sale2.CalculateTotals();
            Sales.Add(sale2);

            // Factures de test
            Invoices.Add(new Invoice
            {
                InvoiceNumber = "F-2025-001",
                InvoiceDate = DateTime.Now.AddDays(-5),
                DueDate = DateTime.Now.AddDays(25),
                CustomerName = "Jean Tremblay",
                Status = "Payée",
                Sale = sale1
            });

            Invoices.Add(new Invoice
            {
                InvoiceNumber = "F-2025-002",
                InvoiceDate = DateTime.Now.AddDays(-3),
                DueDate = DateTime.Now.AddDays(27),
                CustomerName = "Marie Dubois",
                Status = "Non payée",
                Sale = sale2
            });

            // Paiements de test
            Payments.Add(new Payment
            {
                PaymentId = "P-2025-001",
                PaymentDate = DateTime.Now.AddDays(-5),
                InvoiceNumber = "F-2025-001",
                CustomerName = "Jean Tremblay",
                Amount = sale1.Total,
                PaymentMethod = "Carte de crédit",
                Status = "Reçu"
            });

            // Achats de test
            var purchase1 = new PurchaseOrder
            {
                OrderId = "CA-2025-001",
                OrderDate = DateTime.Now.AddDays(-10),
                ExpectedDeliveryDate = DateTime.Now.AddDays(-3),
                SupplierName = "Équipements Nordik",
                SupplierContact = "info@equipements-nordik.ca",
                Status = "Reçu"
            };
            purchase1.Items = new System.Collections.Generic.List<PurchaseOrderItem>
            {
                new PurchaseOrderItem { ProductSku = "TENT-001", ProductName = "Tente 4 saisons", Quantity = 10, UnitCost = 250.00m },
                new PurchaseOrderItem { ProductSku = "BAG-001", ProductName = "Sac de couchage", Quantity = 15, UnitCost = 65.00m }
            };
            purchase1.CalculateTotals();
            PurchaseOrders.Add(purchase1);

            // Dépenses de test
            Expenses.Add(new Expense
            {
                ExpenseId = "D-2025-001",
                Date = DateTime.Now.AddDays(-5),
                Category = "Salaires",
                Description = "Salaire employé - Janvier 2025",
                Supplier = "Jean Dupont",
                Amount = 3500m,
                PaymentMethod = "Virement bancaire",
                Status = "Payée"
            });

            Expenses.Add(new Expense
            {
                ExpenseId = "D-2025-002",
                Date = DateTime.Now.AddDays(-3),
                Category = "Loyer",
                Description = "Loyer boutique - Janvier 2025",
                Supplier = "Immobilier Nordik",
                Amount = 1500m,
                PaymentMethod = "Prélèvement automatique",
                Status = "Payée"
            });
        }

        private void CalculateFinancialSummary()
        {
            TotalSales = Sales.Sum(s => s.Total);
            
            // Calcul des dépenses réelles (achats + dépenses opérationnelles)
            decimal purchaseCosts = PurchaseOrders.Where(p => p.Status == "Reçu").Sum(p => p.Total);
            decimal operatingExpenses = Expenses.Where(e => e.Status == "Payée").Sum(e => e.Amount);
            TotalExpenses = purchaseCosts + operatingExpenses;
            
            NetProfit = TotalSales - TotalExpenses;
            PendingPayments = Invoices.Where(i => i.Status == "Non payée").Sum(i => i.Sale?.Total ?? 0);
            UnpaidInvoices = Invoices.Count(i => i.Status == "Non payée");

            OnPropertyChanged(nameof(FormattedTotalSales));
            OnPropertyChanged(nameof(FormattedTotalExpenses));
            OnPropertyChanged(nameof(FormattedNetProfit));
            OnPropertyChanged(nameof(FormattedPendingPayments));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
