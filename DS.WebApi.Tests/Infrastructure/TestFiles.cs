using System.Net.Http.Headers;
using System.Text;
using SkiaSharp;

namespace DS.WebApi.Tests.Infrastructure
{
    public static class TestFiles
    {
        public static byte[] Png(int width = 64, int height = 48)
        {
            using var bitmap = new SKBitmap(width, height);
            using (var canvas = new SKCanvas(bitmap)) canvas.Clear(new SKColor(120, 20, 40));
            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }

        public static byte[] Pdf() => Encoding.ASCII.GetBytes("%PDF-1.4\n1 0 obj << >> endobj\ntrailer << >>\n%%EOF\n");

        public static byte[] Text() => Encoding.UTF8.GetBytes("bu rasm ham, pdf ham emas");

        public static MultipartFormDataContent Form(params (string FileName, byte[] Content, string ContentType)[] files)
        {
            var form = new MultipartFormDataContent();
            foreach (var (name, content, type) in files)
            {
                var part = new ByteArrayContent(content);
                part.Headers.ContentType = new MediaTypeHeaderValue(type);
                form.Add(part, "files", name);
            }
            return form;
        }
    }
}
