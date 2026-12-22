using DS.Application.Common.Models;
using DS.Application.Operations.Admin.Orders;
using DS.Domain.Enums;
using MediatR;

namespace DS.Application.Operations.Admin.Purchases
{
    public class AdminPurchaseVm
    {
        public Guid Id { get; set; }
        public UserRefVm? User { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public bool ProductDeleted { get; set; }
        public string? ThumbnailUrl { get; set; }
        public PurchaseSource Source { get; set; }
        public Guid? OrderId { get; set; }
        public long? OrderNumber { get; set; }
        public UserRefVm? GrantedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class GetAdminPurchasesQuery : PageQuery, IRequest<PagedResult<AdminPurchaseVm>>
    {
        public Guid? UserId { get; set; }
        public Guid? ProductId { get; set; }
        public PurchaseSource? Source { get; set; }
        /// <summary>Xaridor (telefon / ism) yoki lekalo nomi</summary>
        public string? Search { get; set; }
    }

    /// <summary>Qo'lda ruxsat berish → Purchase (AdminGrant). Bor bo'lsa 409.</summary>
    public record GrantPurchaseCommand(Guid UserId, Guid ProductId) : IRequest<AdminPurchaseVm>;

    public class GrantPurchaseDto
    {
        public Guid UserId { get; set; }
        public Guid ProductId { get; set; }
    }

    /// <summary>Faqat AdminGrant xaridni bekor qilish mumkin (to'langan/tekin — yo'q)</summary>
    public record RevokePurchaseCommand(Guid Id) : IRequest<Unit>;
}
