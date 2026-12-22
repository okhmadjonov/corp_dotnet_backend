using DS.Application.Common.Models;
using DS.Application.Operations.Orders.Common;
using MediatR;

namespace DS.Application.Operations.Orders
{
    /// <summary>
    /// Savatchadan buyurtma (Pending). Savatcha tozalanadi. To'lov keyingi bosqichda (Payme/Click);
    /// hozircha admin to'lovni qo'lda tasdiqlaydi.
    /// </summary>
    public record CheckoutCommand : IRequest<OrderVm>;

    public class GetMyOrdersQuery : PageQuery, IRequest<PagedResult<OrderVm>>
    {
    }

    public record GetMyOrderQuery(Guid Id) : IRequest<OrderVm>;

    /// <summary>Faqat Pending buyurtmani bekor qilish mumkin</summary>
    public record CancelMyOrderCommand(Guid Id) : IRequest<OrderVm>;
}
