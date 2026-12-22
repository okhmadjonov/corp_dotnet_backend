using MediatR;

namespace DS.Application.Operations.AgeCategories.Commands.DeleteAgeCategory
{
    public record DeleteAgeCategoryCommand(Guid Id) : IRequest<Unit>;
}
