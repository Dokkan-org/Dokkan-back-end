using Dokkan.Api.Abstractions;
using Dokkan.Api.Contracts.Common;
using Dokkan.Api.Contracts.Orders;
using Dokkan.Api.Entities;

namespace Dokkan.Api.Services;

public interface IOrderService
{
    Task<Result<OrderResponse>> CreateFromCartAsync(string userId, CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task<Result<OrderResponse>> GetAsync(string userId, int id, CancellationToken cancellationToken = default);
    Task<Result<PaginatedList<OrderListResponse>>> GetUserOrdersAsync(string userId, OrderFilters filters, CancellationToken cancellationToken = default);
    Task<Result<PaginatedList<OrderListResponse>>> GetAllAsync(OrderFilters filters, CancellationToken cancellationToken = default);
    Task<Result> UpdateStatusAsync(int id, OrderStatus status, CancellationToken cancellationToken = default);
    Task<Result> CancelAsync(string userId, int id, CancellationToken cancellationToken = default);
    Task ExpireReservationsAsync();
}
