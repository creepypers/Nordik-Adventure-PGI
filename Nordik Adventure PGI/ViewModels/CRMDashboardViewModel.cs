using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.ViewModels
{
    public class CRMDashboardViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Customer> _customers = new();
        private int _totalCustomers;
        private int _activeCustomers;
        private decimal _totalRevenue;
        private int _recentInteractions;

        public CRMDashboardViewModel()
        {
            LoadSampleData();
        }

        public ObservableCollection<Customer> Customers
        {
            get => _customers;
            set
            {
                _customers = value;
                OnPropertyChanged(nameof(Customers));
                UpdateStatistics();
            }
        }

        public int TotalCustomers
        {
            get => _totalCustomers;
            set { _totalCustomers = value; OnPropertyChanged(nameof(TotalCustomers)); }
        }

        public int ActiveCustomers
        {
            get => _activeCustomers;
            set { _activeCustomers = value; OnPropertyChanged(nameof(ActiveCustomers)); }
        }

        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set { _totalRevenue = value; OnPropertyChanged(nameof(TotalRevenue)); }
        }

        public int RecentInteractions
        {
            get => _recentInteractions;
            set { _recentInteractions = value; OnPropertyChanged(nameof(RecentInteractions)); }
        }

        public void UpdateStatistics()
        {
            TotalCustomers = Customers.Count;
            ActiveCustomers = Customers.Count(c => c.TotalOrders > 0);
            TotalRevenue = Customers.Sum(c => c.TotalPurchases);
            RecentInteractions = Customers.Sum(c => c.Interactions.Count);
        }

        private void LoadSampleData()
        {
            var customer1 = new Customer
            {
                CustomerId = "CLI-001",
                Name = "Jean Tremblay",
                Company = "Aventures Nordiques Inc.",
                Email = "jean.tremblay@aventures.com",
                Phone = "(514) 555-0101",
                Address = "123 Rue Principale",
                City = "Montréal",
                Province = "Québec",
                PostalCode = "H1A 1A1",
                Country = "Canada",
                TotalPurchases = 15750.50m,
                TotalOrders = 12,
                CreatedDate = System.DateTime.Now.AddMonths(-6)
            };
            customer1.Interactions.Add(new CustomerInteraction
            {
                InteractionId = "INT-001",
                CustomerId = customer1.CustomerId,
                Date = System.DateTime.Now.AddDays(-2),
                Type = "Appel",
                Subject = "Demande de soumission",
                Description = "Client intéressé par des équipements de camping pour groupe",
                CreatedBy = "Marie Dubois"
            });

            var customer2 = new Customer
            {
                CustomerId = "CLI-002",
                Name = "Sophie Gagnon",
                Company = "Plein Air Québec",
                Email = "sophie@pleinairqc.com",
                Phone = "(418) 555-0202",
                Address = "456 Avenue des Érables",
                City = "Québec",
                Province = "Québec",
                PostalCode = "G1R 2B2",
                Country = "Canada",
                TotalPurchases = 8920.00m,
                TotalOrders = 7,
                CreatedDate = System.DateTime.Now.AddMonths(-3)
            };

            var customer3 = new Customer
            {
                CustomerId = "CLI-003",
                Name = "Marc Leblanc",
                Email = "marc.leblanc@email.com",
                Phone = "(450) 555-0303",
                Address = "789 Chemin du Lac",
                City = "Laval",
                Province = "Québec",
                PostalCode = "H7A 3C3",
                Country = "Canada",
                TotalPurchases = 3250.75m,
                TotalOrders = 3,
                CreatedDate = System.DateTime.Now.AddMonths(-1)
            };

            Customers.Add(customer1);
            Customers.Add(customer2);
            Customers.Add(customer3);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
