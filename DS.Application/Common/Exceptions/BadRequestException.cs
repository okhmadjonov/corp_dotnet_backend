namespace DS.Application.Common.Exceptions
{
    /// <summary>400: biznes qoidasi buzildi (validatsiyadan tashqari)</summary>
    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message)
        {
        }
    }
}
