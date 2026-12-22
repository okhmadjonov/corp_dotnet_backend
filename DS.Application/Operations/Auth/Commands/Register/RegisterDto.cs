namespace DS.Application.Operations.Auth.Commands.Register
{
    public class RegisterDto
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PreferredLanguage { get; set; }

        public RegisterCommand ToCommand(string? ip, string? userAgent) => new()
        {
            PhoneNumber = PhoneNumber,
            Password = Password,
            FullName = FullName,
            PreferredLanguage = PreferredLanguage,
            Ip = ip,
            UserAgent = userAgent,
        };
    }
}
