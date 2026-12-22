using DS.Application.Operations.Catalog.Common;
using MediatR;

namespace DS.Application.Operations.Catalog.Queries.GetHome
{
    /// <summary>Bosh sahifa bloklari: yangilar, mashhurlar, tekinlar</summary>
    public record GetHomeQuery(int Limit = 8) : IRequest<HomeVm>;
}
