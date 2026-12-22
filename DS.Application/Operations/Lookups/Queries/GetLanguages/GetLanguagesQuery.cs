using MediatR;

namespace DS.Application.Operations.Lookups.Queries.GetLanguages
{
    public record GetLanguagesQuery : IRequest<List<LanguageVm>>;

    public record LanguageVm(string Code, string Name, bool IsDefault);
}
