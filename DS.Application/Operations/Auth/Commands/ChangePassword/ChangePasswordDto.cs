namespace DS.Application.Operations.Auth.Commands.ChangePassword
{
    public class ChangePasswordDto
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;

        public ChangePasswordCommand ToCommand(Guid userId, string? currentRefreshToken) => new()
        {
            UserId = userId,
            CurrentPassword = CurrentPassword,
            NewPassword = NewPassword,
            CurrentRefreshToken = currentRefreshToken,
        };
    }
}
