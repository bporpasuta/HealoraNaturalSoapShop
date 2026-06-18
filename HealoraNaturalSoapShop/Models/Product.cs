using System.ComponentModel.DataAnnotations;

namespace HealoraNaturalSoapShop.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int StockQty { get; set; }

        public string? ImagePath { get; set; }

        public bool IsActive { get; set; }
    }
}
