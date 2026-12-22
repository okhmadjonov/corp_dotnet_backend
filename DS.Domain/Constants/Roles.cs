namespace DS.Domain.Constants
{
    public static class Roles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Operator = "Operator";
        public const string Customer = "Customer";

        public const string Admins = SuperAdmin + "," + Operator;
    }
}