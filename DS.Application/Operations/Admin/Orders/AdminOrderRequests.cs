using DS.Application.Common.Models;
using DS.Application.Operations.Orders.Common;
using DS.Domain.Enums;
using MediatR;

namespace DS.Application.Operations.Admin.Orders
{
    public record UserRefVm(Guid Id, string? PhoneNumber, string FullName);

    public class AdminOrderVm : OrderVm
    {
        public UserRefVm? User { get; set; }
        public UserRefVm? ConfirmedBy { get; set; }
    }

    public class GetAdminOrdersQuery : PageQuery, IRequest<PagedResult<AdminOrderVm>>
    {
        public OrderStatus? Status { get; set; }
        /// <summary>Buyurtma raqami, telefon yoki ism</summary>
        public string? Search { get; set; }
        public Guid? UserId { get; set; }
        /// <summary>Sana oralig'i (UTC, yaratilgan vaqt)</summary>
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }

    public record OrderCountsVm(int All, int Pending, int Paid, int Cancelled, int Failed);

    public record GetOrderCountsQuery : IRequest<OrderCountsVm>;

    public record GetAdminOrderQuery(Guid Id) : IRequest<AdminOrderVm>;

    /// <summary>To'lovni qo'lda tasdiqlash (Pending → Paid). Har qator uchun Purchase (Order) yaratiladi.</summary>
    public record MarkOrderPaidCommand(Guid Id) : IRequest<AdminOrderVm>;

    /// <summary>Pending buyurtmani bekor qilish</summary>
    public record AdminCancelOrderCommand(Guid Id) : IRequest<AdminOrderVm>;
}
