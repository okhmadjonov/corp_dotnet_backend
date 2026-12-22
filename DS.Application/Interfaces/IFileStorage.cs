namespace DS.Application.Interfaces
{
    /// <summary>
    /// Fayllar: public — mahsulot rasmlari (/static/... orqali ochiq), private — lekalo fayllari
    /// (faqat API orqali, xarid tekshirilgandan keyin).
    /// </summary>
    public interface IFileStorage
    {
        /// <summary>relativePath: "products/{id}/abc.webp"</summary>
        Task SavePublicAsync(string relativePath, byte[] content, CancellationToken ct);
        void DeletePublic(string? relativePath);
        /// <summary>"/static/products/{id}/abc.webp"</summary>
        string? PublicUrl(string? relativePath);

        Task SavePrivateAsync(string storedName, Stream content, CancellationToken ct);
        /// <summary>Topilmasa null</summary>
        Stream? OpenPrivate(string storedName);
        void DeletePrivate(string storedName);
    }
}
