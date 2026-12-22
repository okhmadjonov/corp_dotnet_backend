using DS.Application.Operations.Products.Common;
using MediatR;

namespace DS.Application.Operations.Products.Queries.GetProductFile
{
    /// <summary>Admin: lekalo faylini ko'rish/yuklab olish (o'chirilgan lekalo ham)</summary>
    public record GetAdminProductFileQuery(Guid ProductId, Guid FileId) : IRequest<FileDownloadVm>;
}
