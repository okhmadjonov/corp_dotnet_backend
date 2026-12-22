using DS.Application.Interfaces;

namespace DS.WebApi.Services.Files
{
    /// <summary>Disk'dagi papkalar. Yo'llar ildiz papkadan tashqariga chiqmasligi tekshiriladi.</summary>
    public class LocalFileStorage : IFileStorage
    {
        private readonly StorageOptions _options;
        private readonly ILogger<LocalFileStorage> _logger;

        public LocalFileStorage(StorageOptions options, ILogger<LocalFileStorage> logger)
        {
            _options = options;
            _logger = logger;
        }

        public async Task SavePublicAsync(string relativePath, byte[] content, CancellationToken ct)
        {
            var full = Safe(_options.PublicPath, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            await File.WriteAllBytesAsync(full, content, ct);
        }

        public void DeletePublic(string? relativePath)
        {
            if (!string.IsNullOrWhiteSpace(relativePath))
                TryDelete(Safe(_options.PublicPath, relativePath));
        }

        public string? PublicUrl(string? relativePath) =>
            string.IsNullOrWhiteSpace(relativePath) ? null : "/static/" + relativePath.Replace('\\', '/').TrimStart('/');

        public async Task SavePrivateAsync(string storedName, Stream content, CancellationToken ct)
        {
            var full = Safe(_options.PrivatePath, storedName);
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            await using var file = new FileStream(full, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
            await content.CopyToAsync(file, ct);
        }

        public Stream? OpenPrivate(string storedName)
        {
            var full = Safe(_options.PrivatePath, storedName);
            return File.Exists(full) ? new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true) : null;
        }

        public void DeletePrivate(string storedName) => TryDelete(Safe(_options.PrivatePath, storedName));

        private static string Safe(string root, string relative)
        {
            var full = Path.GetFullPath(Path.Combine(root, relative.Replace('\\', '/').TrimStart('/')));
            if (!full.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Noto'g'ri fayl yo'li");
            return full;
        }

        private void TryDelete(string full)
        {
            try
            {
                if (File.Exists(full)) File.Delete(full);
            }
            catch (IOException ex)
            {
                _logger.LogWarning(ex, "Faylni o'chirib bo'lmadi: {Path}", full);
            }
        }
    }
}
