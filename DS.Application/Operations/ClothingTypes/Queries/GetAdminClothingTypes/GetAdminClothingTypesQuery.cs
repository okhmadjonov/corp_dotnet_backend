using DS.Application.Operations.ClothingTypes.Common;
using MediatR;

namespace DS.Application.Operations.ClothingTypes.Queries.GetAdminClothingTypes
{
    public record GetAdminClothingTypesQuery(Guid? Id = null) : IRequest<List<AdminClothingTypeVm>>;
}
