namespace Dokkan.Api.Contracts.Shipping;

public record TaxConfigRequest(
    string Name,
    decimal Rate);
