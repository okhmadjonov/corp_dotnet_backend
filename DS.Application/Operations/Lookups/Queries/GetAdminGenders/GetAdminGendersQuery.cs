using MediatR;

namespace DS.Application.Operations.Lookups.Queries.GetAdminGenders
{
    /// <summary>Admin: jinslar va fasllar 4 tilda (faqat o'qish — seed bilan yoziladi)</summary>
    public record GetAdminGendersQuery : IRequest<List<FixedLookupVm>>;

    public record GetAdminSeasonsQuery : IRequest<List<FixedLookupVm>>;

    public record FixedLookupVm(Guid Id, string Key, Dictionary<string, string> Name, int SortOrder);
}
