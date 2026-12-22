using DS.Application.Common.Models;
using DS.Application.Operations.Products.Common;
using MediatR;

namespace DS.Application.Operations.Products.Commands.Files
{
    /// <summary>Lekalo fayllarini yuklash (PDF, JPG, PNG, WEBP; har biri ≤ 50 MB; lekaloda ≤ 20 ta). Natija — barcha fayllar.</summary>
    public record AddProductFilesCommand(Guid ProductId, List<UploadFile> Files) : IRequest<List<ProductFileVm>>;

    public record DeleteProductFileCommand(Guid ProductId, Guid FileId) : IRequest<List<ProductFileVm>>;
}
