using System;
using System.ComponentModel.DataAnnotations;

namespace Nordik_Adventure_PGI.Models
{
    public class ShoppingCartItem
    {
        [Key]
        public int ItemId { get; set; }
        
        public string CartId { get; set; } = string.Empty;
        public virtual ShoppingCart? ShoppingCart { get; set; }
        
        public int ProductId { get; set; }
        public virtual Product? Product { get; set; }
        
        public int Quantity { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.Now;
    }
}
