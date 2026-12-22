using DS.Application.Operations.Products.Common;
using DS.Domain.Enums;
using MediatR;

namespace DS.Application.Operations.Purchases
{
    /// <summary>Mening lekalolarim (yuklab olish mumkin bo'lganlar)</summary>
    public class MyPurchaseVm
    {
        public Guid ProductId { get; set; }
        /// <summary>Lekalo saytda bo'lmasa null</summary>
        public string? Slug { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public PurchaseSource Source { get; set; }
        public Guid? OrderId { get; set; }
        public DateTime PurchasedAt { get; set; }
        public List<DownloadFileVm> Files { get; set; } = new();
    }

    public record DownloadFileVm(Guid Id, string OriginalName, ProductFileType FileType, long SizeBytes, string DownloadUrl);

    public record GetMyPurchasesQuery : IRequest<List<MyPurchaseVm>>;

    /// <summary>Tekin lekaloni olish → Purchase (Free). Takroriy chaqiruv mavjudini qaytaradi.</summary>
    public record ClaimFreeProductCommand(Guid ProductId) : IRequest<MyPurchaseVm>;

    /// <summary>Lekalo faylini yuklab olish — faqat xarid qilingan bo'lsa (lekalo keyin o'chirilgan bo'lsa ham)</summary>
    public record DownloadFileQuery(Guid FileId) : IRequest<FileDownloadVm>;
}
