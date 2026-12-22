using DS.Application.Operations.Auth.Common;
using MediatR;

namespace DS.Application.Operations.Auth.Queries.GetMe
{
    public record GetMeQuery(Guid UserId) : IRequest<CurrentUserVm>;
}
