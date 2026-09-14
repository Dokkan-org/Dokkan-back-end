using Dokkan.Api.Contracts.Common;

namespace Dokkan.Api.Contracts.Orders;

public record OrderFilters : RequestFilters
{
    public string? Status { get; init; }
    public DateTime? FromDate { get; init; }
    public DateTime? ToDate { get; init; }
}
