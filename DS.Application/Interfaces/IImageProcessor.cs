namespace DS.Application.Interfaces
{
    public record ProcessedImage(byte[] Full, byte[] Thumbnail);

    /// <summary>Rasmni WEBP ga o'giradi: katta (eng uzun tomoni ≤ 1600 px) va thumbnail (≤ 400 px)</summary>
    public interface IImageProcessor
    {
        /// <summary>Rasm o'qilmasa <see cref="Common.Exceptions.FileContentException"/></summary>
        ProcessedImage Process(Stream input);
    }
}
