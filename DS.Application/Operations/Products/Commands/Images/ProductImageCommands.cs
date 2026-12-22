using DS.Application.Common.Models;
using DS.Application.Operations.Products.Common;
using MediatR;

namespace DS.Application.Operations.Products.Commands.Images
{
    /// <summary>Rasm qo'shish (bir nechta). Har biri ≤ 10 MB, lekaloda jami ≤ 4 ta. Natija — barcha rasmlar.</summary>
    public record AddProductImagesCommand(Guid ProductId, List<UploadFile> Files) : IRequest<List<ProductImageVm>>;

    public record SetMainProductImageCommand(Guid ProductId, Guid ImageId) : IRequest<List<ProductImageVm>>;

    /// <summary>Barcha rasm id'lari kerakli tartibda</summary>
    public record ReorderProductImagesCommand(Guid ProductId, List<Guid> ImageIds) : IRequest<List<ProductImageVm>>;

    public record DeleteProductImageCommand(Guid ProductId, Guid ImageId) : IRequest<List<ProductImageVm>>;

    public class ReorderImagesDto
    {
        public List<Guid> ImageIds { get; set; } = new();
    }
}
