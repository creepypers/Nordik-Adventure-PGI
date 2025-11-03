using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.ViewModels
{
    public class CRMDashboardViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Customer> _customers = new();
        private int _totalCustomers;
        private int _activeCustomers;
        private decimal _totalRevenue;
        private int _recentInteractions;
        private int _lowRatingCustomers;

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

        public int LowRatingCustomers
        {
            get => _lowRatingCustomers;
            set { _lowRatingCustomers = value; OnPropertyChanged(nameof(LowRatingCustomers)); }
        }

        public bool HasLowRatingCustomers => _lowRatingCustomers > 0;

        public void UpdateStatistics()
        {
            TotalCustomers = Customers.Count;
            ActiveCustomers = Customers.Count(c => c.TotalOrders > 0);
            TotalRevenue = Customers.Sum(c => c.TotalPurchases);
            RecentInteractions = Customers.Sum(c => c.Interactions.Count);
            LowRatingCustomers = Customers.Count(c => c.HasLowRating);
            OnPropertyChanged(nameof(HasLowRatingCustomers));
        }

        private void LoadSampleData()
        {
            // Utiliser les données du CustomerService au lieu de créer des données hardcodées
            var customersFromService = CustomerService.GetAllCustomers();
            
            foreach (var customer in customersFromService)
            {
                Customers.Add(customer);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
