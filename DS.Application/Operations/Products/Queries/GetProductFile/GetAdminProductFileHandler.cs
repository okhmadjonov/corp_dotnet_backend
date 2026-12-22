using DS.Application.Common.Exceptions;
using DS.Application.Interfaces;
using DS.Application.Operations.Products.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Products.Queries.GetProductFile
{
    public class GetAdminProductFileHandler : IRequestHandler<GetAdminProductFileQuery, FileDownloadVm>
    {
        private readonly IDSDbContext _db;
        private readonly IFileStorage _storage;

        public GetAdminProductFileHandler(IDSDbContext db, IFileStorage storage)
        {
            _db = db;
            _storage = storage;
        }

        public async Task<FileDownloadVm> Handle(GetAdminProductFileQuery request, CancellationToken cancellationToken)
        {
            var file = await _db.ProductFiles.AsNoTracking().IgnoreQueryFilters()
                .FirstOrDefaultAsync(f => f.Id == request.FileId && f.ProductId == request.ProductId, cancellationToken)
                ?? throw new NotFoundException("Fayl", request.FileId);

            var stream = _storage.OpenPrivate(file.StoredName) ?? throw new NotFoundException("Fayl diskda topilmadi");
            return new FileDownloadVm(stream, file.ContentType, file.OriginalName);
        }
    }
}
