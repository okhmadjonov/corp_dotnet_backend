using DS.Application.Common.Exceptions;
using DS.Application.Operations.Auth.Common;
using DS.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace DS.Application.Operations.Auth.Commands.UpdateProfile
{
    public class UpdateProfileHandler : IRequestHandler<UpdateProfileCommand, CurrentUserVm>
    {
        private readonly UserManager<User> _userManager;

        public UpdateProfileHandler(UserManager<User> userManager) => _userManager = userManager;

        public async Task<CurrentUserVm> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString())
                ?? throw new NotFoundException("Foydalanuvchi", request.UserId);

            user.FullName = request.FullName.Trim();
            user.PreferredLanguage = request.PreferredLanguage;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new BadRequestException(string.Join("; ", result.Errors.Select(e => e.Description)));

            return CurrentUserVm.From(user, await _userManager.GetRolesAsync(user));
        }
    }
}
