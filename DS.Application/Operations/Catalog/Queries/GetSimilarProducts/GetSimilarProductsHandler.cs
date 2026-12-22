using DS.Application.Common.Exceptions;
using DS.Application.Operations.Catalog.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Catalog.Queries.GetSimilarProducts
{
    public class GetSimilarProductsHandler : IRequestHandler<GetSimilarProductsQuery, List<ProductCardVm>>
    {
        private readonly ProductCards _cards;

        public GetSimilarProductsHandler(ProductCards cards) => _cards = cards;

        public async Task<List<ProductCardVm>> Handle(GetSimilarProductsQuery request, CancellationToken cancellationToken)
        {
            var slug = (request.Slug ?? string.Empty).Trim().ToLowerInvariant();
            var source = await _cards.Visible().Where(p => p.Slug == slug)
                .Select(p => new { p.Id, p.AgeCategoryId, p.ClothingTypeId })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException("Lekalo topilmadi");

            var limit = Math.Clamp(request.Limit, 1, 24);
            var query = _cards.Visible()
                .Where(p => p.Id != source.Id && (p.AgeCategoryId == source.AgeCategoryId || p.ClothingTypeId == source.ClothingTypeId))
                .OrderByDescending(p => p.AgeCategoryId == source.AgeCategoryId && p.ClothingTypeId == source.ClothingTypeId)
                .ThenByDescending(p => p.ViewsCount)
                .ThenByDescending(p => p.CreatedAt)
                .Take(limit);

            return await _cards.BuildAsync(query, await _cards.LookupsAsync(cancellationToken), cancellationToken);
        }
    }
}
