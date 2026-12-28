using Shop.Domain.Entities;

namespace Shop.Application.Interfaces;

public interface IOrderRepository
{
    Task<List<Order>> GetOrderHistoryAsync(int customerId, CancellationToken ct);
}
