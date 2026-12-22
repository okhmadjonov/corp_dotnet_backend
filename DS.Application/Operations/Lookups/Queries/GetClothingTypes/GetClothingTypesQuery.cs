using MediatR;

namespace DS.Application.Operations.Lookups.Queries.GetClothingTypes
{
    public record GetClothingTypesQuery : IRequest<List<ClothingTypeVm>>;

    public record ClothingTypeVm(Guid Id, string Slug, string Name);
}
