namespace DS.Application.Operations.Auth.Commands.UpdateProfile
{
    public class UpdateProfileDto
    {
        public string FullName { get; set; } = string.Empty;
        public string? PreferredLanguage { get; set; }

        public UpdateProfileCommand ToCommand(Guid userId) => new()
        {
            UserId = userId,
            FullName = FullName,
            PreferredLanguage = PreferredLanguage,
        };
    }
}
