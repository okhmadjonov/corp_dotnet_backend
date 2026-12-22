using DS.Application.Operations.Catalog.Common;
using MediatR;

namespace DS.Application.Operations.Cart
{
    public class CartVm
    {
        public List<ProductCardVm> Items { get; set; } = new();
        public int Count => Items.Count;
        public decimal Total => Items.Sum(i => i.Price);
    }

    /// <summary>Savatcha. Endi sotib olib bo'lmaydiganlari (yashirilgan, tekin bo'lib qolgan, olingan) ko'rsatilmaydi.</summary>
    public record GetCartQuery : IRequest<CartVm>;

    /// <summary>Faqat pullik va hali olinmagan lekalo. Takroriy qo'shish xato emas.</summary>
    public record AddToCartCommand(Guid ProductId) : IRequest<CartVm>;

    public record RemoveFromCartCommand(Guid ProductId) : IRequest<CartVm>;

    public record ClearCartCommand : IRequest<CartVm>;
}
