using System.Windows.Media;

namespace Nordik_Adventure_PGI.ViewModels
{
    public class CategoryStockViewModel
    {
        public string CategoryName { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public decimal TotalValue { get; set; }
        public Brush CategoryColor { get; set; }
        public double Percentage { get; set; }
    }
}
