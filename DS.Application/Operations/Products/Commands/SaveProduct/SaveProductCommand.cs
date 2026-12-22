using DS.Application.Operations.Products.Common;
using MediatR;

namespace DS.Application.Operations.Products.Commands.SaveProduct
{
    /// <summary>Lekalo yaratish (Id = null) yoki tahrirlash</summary>
    public class SaveProductCommand : IRequest<AdminProductVm>
    {
        public Guid? Id { get; set; }
        public string? Slug { get; set; }
        public Dictionary<string, string> Name { get; set; } = new();
        public Dictionary<string, string>? Description { get; set; }
        public decimal Price { get; set; }
        public string? SizeRange { get; set; }
        public Guid AgeCategoryId { get; set; }
        public Guid ClothingTypeId { get; set; }
        public List<Guid> SeasonIds { get; set; } = new();
        public bool IsActive { get; set; } = true;
    }
}
