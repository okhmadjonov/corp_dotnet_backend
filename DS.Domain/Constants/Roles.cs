namespace DS.Domain.Constants
{
    public static class Roles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Operator = "Operator";
        public const string Customer = "Customer";

        public const string Admins = SuperAdmin + "," + Operator;

        public static readonly string[] All = { SuperAdmin, Operator, Customer };
        public static readonly string[] AdminRoles = { SuperAdmin, Operator };

        /// <summary>Foydalanuvchining asosiy roli (bir nechta bo'lsa — eng kattasi)</summary>
        public static string Primary(IEnumerable<string> roles)
        {
            var set = roles.ToHashSet();
            return All.FirstOrDefault(set.Contains) ?? Customer;
        }
    }

    public static class Policies
    {
        public const string Admin = "Admin";           // SuperAdmin, Operator
        public const string SuperAdmin = "SuperAdmin";
    }
}
