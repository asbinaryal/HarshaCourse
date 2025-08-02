using System.ComponentModel.DataAnnotations;

namespace ModelValidationsExample.Models
{
    public class Order
    {

        public Guid OrderNo { get; set; }
        [Required(ErrorMessage = "OrderDate can't be blank")]
        public DateTime OrderDate { get; set; }
        [Required]
        public double InvoicePrice { get; set; }
        [Required]
        public List<Product> Products { get; set; } = new List<Product>();

    }
}

public class Product
{
    public int ProductCode { get; set; }
    [Required]
    public int  Quantity { get; set; }
    [Required]
    public double Price { get; set; }
}