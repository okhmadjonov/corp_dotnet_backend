using DS.Application.Common.Exceptions;
using DS.Application.Operations.Auth.Common;
using DS.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace DS.Application.Operations.Auth.Queries.GetMe
{
    public class GetMeHandler : IRequestHandler<GetMeQuery, CurrentUserVm>
    {
        private readonly UserManager<User> _userManager;

        public GetMeHandler(UserManager<User> userManager) => _userManager = userManager;

        public async Task<CurrentUserVm> Handle(GetMeQuery request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString())
                ?? throw new CredentialException("Sessiya tugagan. Qaytadan kiring");
            if (!user.IsActive)
                throw new ForbiddenException("Akkaunt bloklangan");

            return CurrentUserVm.From(user, await _userManager.GetRolesAsync(user));
        }
    }
}
