namespace DS.Application.Common.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string name, object key) : base($"{name} topilmadi ({key})")
        {
        }

        public NotFoundException(string message) : base(message)
        {
        }
    }
}
