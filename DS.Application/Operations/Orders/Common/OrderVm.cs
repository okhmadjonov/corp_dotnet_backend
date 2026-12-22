using DS.Application.Interfaces;
using DS.Domain.Enums;
using DS.Domain.Models;

namespace DS.Application.Operations.Orders.Common
{
    public class OrderVm
    {
        public Guid Id { get; set; }
        public long Number { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        public int ItemsCount => Items.Count;
        public List<OrderItemVm> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime? CancelledAt { get; set; }

        public static OrderVm From(Order order, IReadOnlyDictionary<Guid, (string Slug, string? Thumb)> products, IFileStorage storage) => Fill(new OrderVm(), order, products, storage);

        protected static T Fill<T>(T vm, Order order, IReadOnlyDictionary<Guid, (string Slug, string? Thumb)> products, IFileStorage storage) where T : OrderVm
        {
            vm.Id = order.Id;
            vm.Number = order.Number;
            vm.Status = order.Status;
            vm.TotalAmount = order.TotalAmount;
            vm.CreatedAt = order.CreatedAt;
            vm.PaidAt = order.PaidAt;
            vm.CancelledAt = order.CancelledAt;
            vm.Items = order.Items.OrderBy(i => i.ProductName).Select(i =>
            {
                var found = products.TryGetValue(i.ProductId, out var p);
                return new OrderItemVm(i.ProductId, found ? p.Slug : null, i.ProductName, i.Price, found ? storage.PublicUrl(p.Thumb) : null);
            }).ToList();
            return vm;
        }
    }

    /// <summary>slug — lekalo hali saytda bo'lsa</summary>
    public record OrderItemVm(Guid ProductId, string? Slug, string ProductName, decimal Price, string? ThumbnailUrl);
}
