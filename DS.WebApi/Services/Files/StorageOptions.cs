namespace DS.WebApi.Services.Files
{
    /// <summary>
    /// Storage:PublicPath (standart: {ContentRoot}/static, /static orqali beriladi),
    /// Storage:PrivatePath (standart: {ContentRoot}/private_files, tashqariga berilmaydi).
    /// </summary>
    public class StorageOptions
    {
        public string PublicPath { get; }
        public string PrivatePath { get; }

        public StorageOptions(IConfiguration configuration, IHostEnvironment env)
        {
            PublicPath = Resolve(configuration["Storage:PublicPath"], env, "static");
            PrivatePath = Resolve(configuration["Storage:PrivatePath"], env, "private_files");
            Directory.CreateDirectory(PublicPath);
            Directory.CreateDirectory(PrivatePath);
        }

        private static string Resolve(string? configured, IHostEnvironment env, string fallback) =>
            Path.GetFullPath(string.IsNullOrWhiteSpace(configured)
                ? Path.Combine(env.ContentRootPath, fallback)
                : Path.Combine(env.ContentRootPath, configured));
    }
}
