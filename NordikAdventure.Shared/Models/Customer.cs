using System;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents a customer in the CRM system
    /// </summary>
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? LastContactDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public decimal TotalPurchases { get; set; }
        public int TotalOrders { get; set; }
        public int Rating { get; set; } = 3; // 1-5 star rating
        public string? PasswordHash { get; set; }
        public virtual ICollection<CustomerInteraction> Interactions { get; set; } = new List<CustomerInteraction>();
    }
}
