using DS.Application.Operations.Products.Common;
using MediatR;

namespace DS.Application.Operations.Products.Queries.GetAdminProduct
{
    public record GetAdminProductQuery(Guid Id) : IRequest<AdminProductVm>;
}
