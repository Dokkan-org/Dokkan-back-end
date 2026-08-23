using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Common;
using Dokkan.Api.Contracts.Variants;

namespace Dokkan.Api.Services;

public interface IVariantService
{
    Task<Result<IEnumerable<VariantResponse>>> GetAllAsync(int productId, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<VariantResponse>>> GetAvailableAsync(int productId, CancellationToken cancellationToken = default);
    Task<Result<VariantResponse>> GetAsync(int productId, int variantId, CancellationToken cancellationToken = default);
    Task<Result<VariantResponse>> AddAsync(int productId, VariantRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(int productId, int variantId, VariantRequest request, CancellationToken cancellationToken = default);
    Task<Result> ToggleStatusAsync(int productId, int variantId, CancellationToken cancellationToken = default);
}
