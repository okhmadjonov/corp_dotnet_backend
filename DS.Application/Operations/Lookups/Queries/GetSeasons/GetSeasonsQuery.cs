using MediatR;

namespace DS.Application.Operations.Lookups.Queries.GetSeasons
{
    public record GetSeasonsQuery : IRequest<List<SeasonVm>>;

    public record SeasonVm(Guid Id, string Key, string Name);
}
