using System;
using System.ComponentModel.DataAnnotations;

namespace Nordik_Adventure_PGI.Models
{
    /// <summary>
    /// Represents a warehouse or storage location
    /// </summary>
    public class Warehouse
    {
        [Key]
        public int WarehouseId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LocationCode { get; set; } = string.Empty; // e.g., A1, B2
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
