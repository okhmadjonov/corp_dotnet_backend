using DS.Domain.Enums;
using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class Order : EmptyTable, IAuditable
    {
        public long Number { get; set; }                    // foydalanuvchiga ko'rinadigan raqam: 1001, 1002...
        public Guid UserId { get; set; }
        public User? User { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal TotalAmount { get; set; }

        public DateTime? PaidAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public Guid? ConfirmedById { get; set; }            // to'lovni tasdiqlagan admin
        public User? ConfirmedBy { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}