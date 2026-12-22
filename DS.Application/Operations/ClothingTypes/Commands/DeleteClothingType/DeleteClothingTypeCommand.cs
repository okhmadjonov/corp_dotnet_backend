using MediatR;

namespace DS.Application.Operations.ClothingTypes.Commands.DeleteClothingType
{
    public record DeleteClothingTypeCommand(Guid Id) : IRequest<Unit>;
}
