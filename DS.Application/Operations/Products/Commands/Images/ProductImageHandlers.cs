using DS.Application.Common.Exceptions;
using DS.Application.Common.Utilities;
using DS.Application.Interfaces;
using DS.Application.Operations.Products.Common;
using DS.Domain.Enums;
using DS.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Products.Commands.Images
{
    public class ProductImageHandlers :
        IRequestHandler<AddProductImagesCommand, List<ProductImageVm>>,
        IRequestHandler<SetMainProductImageCommand, List<ProductImageVm>>,
        IRequestHandler<ReorderProductImagesCommand, List<ProductImageVm>>,
        IRequestHandler<DeleteProductImageCommand, List<ProductImageVm>>
    {
        public const int MaxImages = 4;
        public const long MaxImageBytes = 10 * 1024 * 1024;

        private readonly IDSDbContext _db;
        private readonly IFileStorage _storage;
        private readonly IImageProcessor _images;

        public ProductImageHandlers(IDSDbContext db, IFileStorage storage, IImageProcessor images)
        {
            _db = db;
            _storage = storage;
            _images = images;
        }

        public async Task<List<ProductImageVm>> Handle(AddProductImagesCommand request, CancellationToken cancellationToken)
        {
            var product = await LoadAsync(request.ProductId, cancellationToken);
            if (request.Files.Count == 0) throw new BadRequestException("Rasm tanlanmagan");
            if (product.Images.Count + request.Files.Count > MaxImages)
                throw new BadRequestException($"Bitta lekaloga ko'pi bilan {MaxImages} ta rasm (hozir {product.Images.Count} ta)");

            var written = new List<string>();
            try
            {
                var sort = product.Images.Count == 0 ? 0 : product.Images.Max(i => i.SortOrder);
                foreach (var file in request.Files)
                {
                    if (file.Length == 0) throw new FileContentException($"\"{file.FileName}\" bo'sh");
                    if (file.Length > MaxImageBytes) throw new FileContentException($"\"{file.FileName}\" 10 MB dan katta");

                    await using var stream = file.OpenReadStream();
                    var kind = FileSignature.Detect(stream);
                    if (kind?.FileType != ProductFileType.Image)
                        throw new FileContentException($"\"{file.FileName}\" rasm emas (JPG, PNG yoki WEBP yuklang)");

                    var processed = _images.Process(stream);
                    var name = Guid.NewGuid().ToString("N");
                    var path = $"products/{product.Id:N}/{name}.webp";
                    var thumb = $"products/{product.Id:N}/{name}_thumb.webp";

                    await _storage.SavePublicAsync(path, processed.Full, cancellationToken);
                    written.Add(path);
                    await _storage.SavePublicAsync(thumb, processed.Thumbnail, cancellationToken);
                    written.Add(thumb);

                    var image = new ProductImage
                    {
                        ProductId = product.Id,
                        Path = path,
                        ThumbnailPath = thumb,
                        SortOrder = ++sort,
                        IsMain = product.Images.Count == 0,
                        CreatedAt = DateTime.UtcNow,
                    };
                    product.Images.Add(image);
                    _db.ProductImages.Add(image);
                }

                await _db.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                foreach (var path in written) _storage.DeletePublic(path);
                throw;
            }

            return product.Images.ToImageVms(_storage);
        }

        public async Task<List<ProductImageVm>> Handle(SetMainProductImageCommand request, CancellationToken cancellationToken)
        {
            var product = await LoadAsync(request.ProductId, cancellationToken);
            var target = product.Images.FirstOrDefault(i => i.Id == request.ImageId) ?? throw new NotFoundException("Rasm", request.ImageId);
            foreach (var image in product.Images) image.IsMain = image == target;
            await _db.SaveChangesAsync(cancellationToken);
            return product.Images.ToImageVms(_storage);
        }

        public async Task<List<ProductImageVm>> Handle(ReorderProductImagesCommand request, CancellationToken cancellationToken)
        {
            var product = await LoadAsync(request.ProductId, cancellationToken);
            var ids = request.ImageIds ?? new();
            if (ids.Count != product.Images.Count || ids.Distinct().Count() != ids.Count || product.Images.Any(i => !ids.Contains(i.Id)))
                throw new BadRequestException("Lekaloning barcha rasmlari id'larini yuboring");

            for (var i = 0; i < ids.Count; i++)
                product.Images.First(x => x.Id == ids[i]).SortOrder = i + 1;
            await _db.SaveChangesAsync(cancellationToken);
            return product.Images.ToImageVms(_storage);
        }

        public async Task<List<ProductImageVm>> Handle(DeleteProductImageCommand request, CancellationToken cancellationToken)
        {
            var product = await LoadAsync(request.ProductId, cancellationToken);
            var target = product.Images.FirstOrDefault(i => i.Id == request.ImageId) ?? throw new NotFoundException("Rasm", request.ImageId);

            product.Images.Remove(target);
            _db.ProductImages.Remove(target);
            if (target.IsMain && product.Images.Count > 0)
                product.Images.OrderBy(i => i.SortOrder).ThenBy(i => i.CreatedAt).First().IsMain = true;

            await _db.SaveChangesAsync(cancellationToken);
            _storage.DeletePublic(target.Path);
            _storage.DeletePublic(target.ThumbnailPath);
            return product.Images.ToImageVms(_storage);
        }

        private async Task<Product> LoadAsync(Guid productId, CancellationToken ct) =>
            await _db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == productId, ct)
            ?? throw new NotFoundException("Lekalo", productId);
    }
}
