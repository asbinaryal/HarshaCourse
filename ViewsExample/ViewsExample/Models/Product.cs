using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ViewsExample.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
    }
}
