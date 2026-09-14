using Dokkan.Api.Contracts.Common;

namespace Dokkan.Api.Contracts.Reviews;

public record ReviewFilters : RequestFilters
{
    public int? MinRating { get; init; }
    public int? MaxRating { get; init; }
    public bool? VerifiedOnly { get; init; }
}
