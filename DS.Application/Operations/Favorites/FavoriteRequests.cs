using DS.Application.Operations.Catalog.Common;
using MediatR;

namespace DS.Application.Operations.Favorites
{
    /// <summary>Sevimlilar (yangi qo'shilgani birinchi). Saytda ko'rinmay qolganlari chiqmaydi.</summary>
    public record GetFavoritesQuery : IRequest<List<ProductCardVm>>;

    /// <summary>Qo'shish (takroriy chaqiruv xato emas)</summary>
    public record AddFavoriteCommand(Guid ProductId) : IRequest<Unit>;

    public record RemoveFavoriteCommand(Guid ProductId) : IRequest<Unit>;
}
