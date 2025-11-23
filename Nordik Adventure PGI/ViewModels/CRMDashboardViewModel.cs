using System;
using System.Collections.ObjectModel;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Services;

namespace Nordik_Adventure_PGI.ViewModels
{
    /// <summary>
    /// ViewModel for the CRM Dashboard
    /// </summary>
    public class CRMDashboardViewModel : ViewModelBase
    {
        private ObservableCollection<Customer> _customers;
        private int _totalCustomers;
        private int _activeCustomers;
        private int _newCustomersThisMonth;
        private decimal _totalRevenue;

        public CRMDashboardViewModel()
        {
            _customers = new ObservableCollection<Customer>();
            LoadCustomers();
            UpdateStatistics();
        }

        public ObservableCollection<Customer> Customers
        {
            get => _customers;
            set => SetProperty(ref _customers, value);
        }

        public int TotalCustomers
        {
            get => _totalCustomers;
            set => SetProperty(ref _totalCustomers, value);
        }

        public int ActiveCustomers
        {
            get => _activeCustomers;
            set => SetProperty(ref _activeCustomers, value);
        }

        public int NewCustomersThisMonth
        {
            get => _newCustomersThisMonth;
            set => SetProperty(ref _newCustomersThisMonth, value);
        }

        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set => SetProperty(ref _totalRevenue, value);
        }

        /// <summary>
        /// Loads customers from the service
        /// </summary>
        public void LoadCustomers()
        {
            Customers.Clear();
            var customers = CustomerService.GetAllCustomers();
            foreach (var customer in customers)
            {
                Customers.Add(customer);
            }
        }

        /// <summary>
        /// Updates dashboard statistics
        /// </summary>
        public void UpdateStatistics()
        {
            TotalCustomers = Customers.Count;
            ActiveCustomers = Customers.Count(c => 
                string.Equals(c.Status, "Active", StringComparison.OrdinalIgnoreCase) || 
                string.Equals(c.Status, "Actif", StringComparison.OrdinalIgnoreCase));
            
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;
            NewCustomersThisMonth = Customers.Count(c => 
                c.CreatedDate.Month == currentMonth && 
                c.CreatedDate.Year == currentYear);
            
            TotalRevenue = Customers.Sum(c => c.TotalPurchases);
        }

        /// <summary>
        /// Filters customers based on search criteria
        /// </summary>
        /// <param name="searchText">Search text</param>
        /// <returns>Filtered customers</returns>
        public ObservableCollection<Customer> FilterCustomers(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return Customers;

            var filtered = Customers.Where(c =>
                c.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                c.Company.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                c.Email.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                c.City.Contains(searchText, StringComparison.OrdinalIgnoreCase)
            );

            return new ObservableCollection<Customer>(filtered);
        }
    }
}
