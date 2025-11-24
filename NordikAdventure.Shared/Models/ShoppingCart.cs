using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nordik_Adventure_PGI.Models
{
    public class ShoppingCart
    {
        [Key]
        public string CartId { get; set; } = string.Empty;
        
        public int? CustomerId { get; set; }
        public virtual Customer? Customer { get; set; }
        
        public DateTime DateCreated { get; set; } = DateTime.Now;
        
        public virtual ICollection<ShoppingCartItem> Items { get; set; } = new List<ShoppingCartItem>();
    }
}
