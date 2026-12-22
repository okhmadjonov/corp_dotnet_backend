namespace DS.Application.Interfaces
{
    /// <summary>So'rov tili (Accept-Language): uz | uz-Cyrl | ru | en, topilmasa uz</summary>
    public interface ICurrentLanguage
    {
        string Code { get; }
    }
}
