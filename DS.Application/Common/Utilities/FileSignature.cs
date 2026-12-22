using DS.Domain.Enums;

namespace DS.Application.Common.Utilities
{
    /// <summary>Fayl turini kengaytmaga emas, ichidagi baytlarga qarab aniqlash</summary>
    public static class FileSignature
    {
        public record Kind(ProductFileType FileType, string ContentType, string Extension);

        public static readonly Kind Pdf = new(ProductFileType.Pdf, "application/pdf", ".pdf");
        public static readonly Kind Jpeg = new(ProductFileType.Image, "image/jpeg", ".jpg");
        public static readonly Kind Png = new(ProductFileType.Image, "image/png", ".png");
        public static readonly Kind Webp = new(ProductFileType.Image, "image/webp", ".webp");

        public static Kind? Detect(Stream stream)
        {
            var header = new byte[12];
            var read = 0;
            while (read < header.Length)
            {
                var n = stream.Read(header, read, header.Length - read);
                if (n == 0) break;
                read += n;
            }
            if (stream.CanSeek) stream.Seek(0, SeekOrigin.Begin);

            if (read >= 4 && header[0] == 0x25 && header[1] == 0x50 && header[2] == 0x44 && header[3] == 0x46) return Pdf;   // %PDF
            if (read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF) return Jpeg;
            if (read >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
                && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A) return Png;
            if (read >= 12 && header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F'
                && header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P') return Webp;
            return null;
        }
    }
}
