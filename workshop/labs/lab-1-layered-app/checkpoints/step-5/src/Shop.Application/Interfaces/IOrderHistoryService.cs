using Shop.Application.Dtos;

namespace Shop.Application.Interfaces;

public interface IOrderHistoryService
{
    Task<List<OrderDto>> GetForCustomerAsync(int customerId, CancellationToken ct);
}
