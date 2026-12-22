using DS.Domain.Enums;
using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class Purchase : EmptyTable
    {
        public Guid UserId { get; set; }
        public User? User { get; set; }

        public Guid ProductId { get; set; }
        public Product? Product { get; set; }

        public PurchaseSource Source { get; set; }
        public Guid? OrderId { get; set; }          // Source = Order bo'lsa
        public Order? Order { get; set; }
        public Guid? GrantedById { get; set; }      // Source = AdminGrant bo'lsa
        public User? GrantedBy { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}