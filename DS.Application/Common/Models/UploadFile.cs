namespace DS.Application.Common.Models
{
    /// <summary>Yuklangan fayl (controller IFormFile dan yasaydi)</summary>
    public record UploadFile(string FileName, string ContentType, long Length, Func<Stream> OpenReadStream);
}
