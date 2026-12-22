using DS.Application.Common.Exceptions;
using DS.Application.Interfaces;
using SkiaSharp;

namespace DS.WebApi.Services.Files
{
    /// <summary>SkiaSharp: EXIF burilishini to'g'rilaydi, WEBP ga o'giradi (katta 1600 px, thumbnail 400 px)</summary>
    public class SkiaImageProcessor : IImageProcessor
    {
        private const int FullMax = 1600;
        private const int ThumbMax = 400;
        private const long MaxPixels = 40_000_000;   // "dekompressiya bombasi"dan himoya

        public ProcessedImage Process(Stream input)
        {
            using var data = SKData.Create(input) ?? throw Bad();
            using var codec = SKCodec.Create(data) ?? throw Bad();
            if ((long)codec.Info.Width * codec.Info.Height > MaxPixels)
                throw new FileContentException("Rasm o'lchami juda katta");

            using var decoded = SKBitmap.Decode(codec) ?? throw Bad();
            using var oriented = Orient(decoded, codec.EncodedOrigin);

            return new ProcessedImage(Encode(oriented, FullMax, 82), Encode(oriented, ThumbMax, 75));
        }

        private static FileContentException Bad() => new("Rasmni o'qib bo'lmadi (JPG, PNG yoki WEBP yuklang)");

        private static byte[] Encode(SKBitmap source, int max, int quality)
        {
            var scale = Math.Min(1.0, (double)max / Math.Max(source.Width, source.Height));
            var width = Math.Max(1, (int)Math.Round(source.Width * scale));
            var height = Math.Max(1, (int)Math.Round(source.Height * scale));

            using var surface = SKSurface.Create(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));
            var canvas = surface.Canvas;
            canvas.Clear(SKColors.White);
            using var image = SKImage.FromBitmap(source);
            canvas.DrawImage(image, new SKRect(0, 0, width, height), new SKSamplingOptions(SKCubicResampler.Mitchell));
            canvas.Flush();

            using var snapshot = surface.Snapshot();
            using var encoded = snapshot.Encode(SKEncodedImageFormat.Webp, quality) ?? throw new FileContentException("Rasmni saqlab bo'lmadi");
            return encoded.ToArray();
        }

        private static SKBitmap Orient(SKBitmap bitmap, SKEncodedOrigin origin)
        {
            if (origin is SKEncodedOrigin.TopLeft or SKEncodedOrigin.Default)
                return bitmap.Copy();

            var swap = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
            var width = swap ? bitmap.Height : bitmap.Width;
            var height = swap ? bitmap.Width : bitmap.Height;
            var result = new SKBitmap(width, height, bitmap.ColorType, bitmap.AlphaType);

            float w = width, h = height;
            // x' = ScaleX*x + SkewX*y + TransX;  y' = SkewY*x + ScaleY*y + TransY
            var m = origin switch
            {
                SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, w, 0, 1, 0, 0, 0, 1),        // gorizontal aks
                SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, w, 0, -1, h, 0, 0, 1),    // 180°
                SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, h, 0, 0, 1),      // vertikal aks
                SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),          // transpose
                SKEncodedOrigin.RightTop => new SKMatrix(0, -1, w, 1, 0, 0, 0, 0, 1),        // 90° soat yo'nalishida
                SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, w, -1, 0, h, 0, 0, 1),    // transverse
                SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, h, 0, 0, 1),      // 270°
                _ => SKMatrix.Identity,
            };

            using var canvas = new SKCanvas(result);
            canvas.SetMatrix(m);
            using var src = SKImage.FromBitmap(bitmap);
            canvas.DrawImage(src, 0, 0, new SKSamplingOptions(SKFilterMode.Nearest));
            return result;
        }
    }
}
