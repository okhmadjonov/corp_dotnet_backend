namespace DS.Application.Common.Exceptions
{
    /// <summary>403: huquq yetarli emas yoki akkaunt bloklangan</summary>
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message) : base(message)
        {
        }
    }
}
