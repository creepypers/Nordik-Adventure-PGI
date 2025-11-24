using System;
using System.ComponentModel.DataAnnotations;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents a customer interaction for CRM tracking
    /// </summary>
    public class CustomerInteraction
    {
        [Key]
        public int InteractionId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public string Type { get; set; } = string.Empty; // Email, Phone, Meeting, etc.
        public string Subject { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string DocumentPath { get; set; } = string.Empty;
        public int? Rating { get; set; }
        public DateTime? FollowUpDate { get; set; }
        public string Status { get; set; } = "Complété";
        public string CreatedBy { get; set; } = string.Empty;
    }
}
