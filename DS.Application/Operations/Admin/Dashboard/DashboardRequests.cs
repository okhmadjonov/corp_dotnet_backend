using DS.Application.Operations.Admin.Orders;
using MediatR;

namespace DS.Application.Operations.Admin.Dashboard
{
    public class DashboardVm
    {
        public ProductStats Products { get; set; } = new();
        public UserStats Users { get; set; } = new();
        public OrderStats Orders { get; set; } = new();
        public PurchaseStats Purchases { get; set; } = new();
        /// <summary>Oxirgi 30 kun, har kun (UTC): to'langan buyurtmalar soni va summasi</summary>
        public List<DaySales> SalesByDay { get; set; } = new();
        /// <summary>Eng ko'p olingan 5 ta lekalo</summary>
        public List<TopProduct> TopProducts { get; set; } = new();
        public List<AdminOrderVm> RecentOrders { get; set; } = new();
    }

    public class ProductStats { public int Total { get; set; } public int Active { get; set; } public int Free { get; set; } public int WithoutFiles { get; set; } }
    public class UserStats { public int Customers { get; set; } public int NewLast30Days { get; set; } public int Blocked { get; set; } }
    public class OrderStats { public int Pending { get; set; } public int PaidLast30Days { get; set; } public decimal RevenueLast30Days { get; set; } public decimal RevenueTotal { get; set; } }
    public class PurchaseStats { public int Total { get; set; } public int Free { get; set; } public int Last30Days { get; set; } }
    public record DaySales(DateOnly Date, int Orders, decimal Revenue);
    public record TopProduct(Guid Id, string Slug, string Name, int PurchasesCount, int ViewsCount);

    public record GetDashboardQuery : IRequest<DashboardVm>;
}
