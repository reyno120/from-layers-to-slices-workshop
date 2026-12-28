using Shop.Application.Dtos;

namespace Shop.Application.Interfaces;

public interface IOrderHistoryService
{
    Task<List<CustomerOrderDto>> GetForCustomerAsync(int customerId, CancellationToken ct);
}
