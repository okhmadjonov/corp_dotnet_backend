using DS.Application.Common.Exceptions;
using DS.Application.Common.Utilities;
using DS.Application.Interfaces;
using DS.Application.Operations.Products.Common;
using DS.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Products.Commands.Files
{
    public class ProductFileHandlers :
        IRequestHandler<AddProductFilesCommand, List<ProductFileVm>>,
        IRequestHandler<DeleteProductFileCommand, List<ProductFileVm>>
    {
        public const int MaxFiles = 20;
        public const long MaxFileBytes = 50L * 1024 * 1024;

        private readonly IDSDbContext _db;
        private readonly IFileStorage _storage;

        public ProductFileHandlers(IDSDbContext db, IFileStorage storage)
        {
            _db = db;
            _storage = storage;
        }

        public async Task<List<ProductFileVm>> Handle(AddProductFilesCommand request, CancellationToken cancellationToken)
        {
            var product = await LoadAsync(request.ProductId, cancellationToken);
            if (request.Files.Count == 0) throw new BadRequestException("Fayl tanlanmagan");
            if (product.Files.Count + request.Files.Count > MaxFiles)
                throw new BadRequestException($"Bitta lekaloga ko'pi bilan {MaxFiles} ta fayl (hozir {product.Files.Count} ta)");

            var written = new List<string>();
            try
            {
                var sort = product.Files.Count == 0 ? 0 : product.Files.Max(f => f.SortOrder);
                foreach (var upload in request.Files)
                {
                    if (upload.Length == 0) throw new FileContentException($"\"{upload.FileName}\" bo'sh");
                    if (upload.Length > MaxFileBytes) throw new FileContentException($"\"{upload.FileName}\" 50 MB dan katta");

                    await using var stream = upload.OpenReadStream();
                    var kind = FileSignature.Detect(stream)
                        ?? throw new FileContentException($"\"{upload.FileName}\": faqat PDF, JPG, PNG yoki WEBP");

                    var storedName = $"{product.Id:N}/{Guid.NewGuid():N}{kind.Extension}";
                    await _storage.SavePrivateAsync(storedName, stream, cancellationToken);
                    written.Add(storedName);

                    var file = new ProductFile
                    {
                        ProductId = product.Id,
                        StoredName = storedName,
                        OriginalName = CleanName(upload.FileName, kind.Extension),
                        FileType = kind.FileType,
                        ContentType = kind.ContentType,
                        SizeBytes = upload.Length,
                        SortOrder = ++sort,
                        CreatedAt = DateTime.UtcNow,
                    };
                    product.Files.Add(file);
                    _db.ProductFiles.Add(file);
                }

                await _db.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                foreach (var name in written) _storage.DeletePrivate(name);
                throw;
            }

            return product.Files.ToFileVms();
        }

        public async Task<List<ProductFileVm>> Handle(DeleteProductFileCommand request, CancellationToken cancellationToken)
        {
            var product = await LoadAsync(request.ProductId, cancellationToken);
            var target = product.Files.FirstOrDefault(f => f.Id == request.FileId) ?? throw new NotFoundException("Fayl", request.FileId);

            product.Files.Remove(target);
            _db.ProductFiles.Remove(target);
            await _db.SaveChangesAsync(cancellationToken);
            _storage.DeletePrivate(target.StoredName);
            return product.Files.ToFileVms();
        }

        /// <summary>Yo'l qismlari va boshqaruv belgilarisiz; kengaytma haqiqiy turga moslanadi</summary>
        private static string CleanName(string? fileName, string extension)
        {
            var name = Path.GetFileNameWithoutExtension(Path.GetFileName((fileName ?? string.Empty).Replace('\\', '/')));
            name = new string(name.Where(c => !char.IsControl(c) && c != '"' && c != '/' ).ToArray()).Trim();
            if (name.Length == 0) name = "lekalo";
            if (name.Length > 200) name = name[..200];
            return name + extension;
        }

        private async Task<Product> LoadAsync(Guid productId, CancellationToken ct) =>
            await _db.Products.Include(p => p.Files).FirstOrDefaultAsync(p => p.Id == productId, ct)
            ?? throw new NotFoundException("Lekalo", productId);
    }
}
