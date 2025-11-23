using System.Collections.Generic;

namespace Nordik_Adventure_PGI.Models
{
    public class CustomerAnalytics
    {
        public List<Customer> TopCustomers { get; set; } = new List<Customer>();
        public decimal AverageOrderValue { get; set; }
        public double CustomerRetentionRate { get; set; }
    }
}
