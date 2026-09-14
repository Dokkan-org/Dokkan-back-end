namespace Dokkan.Api.Contracts.Shipping;

public record TaxConfigResponse(
    int Id,
    string Name,
    decimal Rate,
    bool IsActive);
