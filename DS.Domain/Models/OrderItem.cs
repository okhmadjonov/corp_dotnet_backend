using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class OrderItem : EmptyTable
    {
        public Guid OrderId { get; set; }
        public Order? Order { get; set; }

        public Guid ProductId { get; set; }
        public Product? Product { get; set; }

        public string ProductName { get; set; } = string.Empty;   // sotib olingan paytdagi nom
        public decimal Price { get; set; }                         // sotib olingan paytdagi narx
    }
}