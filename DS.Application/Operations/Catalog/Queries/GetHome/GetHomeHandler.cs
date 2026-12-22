using DS.Application.Operations.Catalog.Common;
using MediatR;

namespace DS.Application.Operations.Catalog.Queries.GetHome
{
    public class GetHomeHandler : IRequestHandler<GetHomeQuery, HomeVm>
    {
        private readonly ProductCards _cards;

        public GetHomeHandler(ProductCards cards) => _cards = cards;

        public async Task<HomeVm> Handle(GetHomeQuery request, CancellationToken cancellationToken)
        {
            var limit = Math.Clamp(request.Limit, 1, 24);
            var lookups = await _cards.LookupsAsync(cancellationToken);
            var visible = _cards.Visible();

            return new HomeVm
            {
                Newest = await _cards.BuildAsync(visible.OrderByDescending(p => p.CreatedAt).Take(limit), lookups, cancellationToken),
                Popular = await _cards.BuildAsync(visible.OrderByDescending(p => p.ViewsCount).ThenByDescending(p => p.CreatedAt).Take(limit), lookups, cancellationToken),
                Free = await _cards.BuildAsync(visible.Where(p => p.Price == 0).OrderByDescending(p => p.CreatedAt).Take(limit), lookups, cancellationToken),
            };
        }
    }
}
