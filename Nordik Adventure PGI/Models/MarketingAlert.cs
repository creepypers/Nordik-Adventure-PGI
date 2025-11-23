using System;

namespace Nordik_Adventure_PGI.Models
{
    public class MarketingAlert
    {
        public int AlertId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Severity { get; set; } = "Info"; // Info, Warning, Error
        public DateTime Date { get; set; } = DateTime.Now;
        public bool IsRead { get; set; }
    }
}
