using Shop.Application.Dtos;
using Shop.Application.Interfaces;
using Shop.Application.Mappings;
using Shop.Domain.Enums;

namespace Shop.Application.Services;

public class OrderHistoryService : IOrderHistoryService
{
    private readonly IOrderRepository _orders;

    public OrderHistoryService(IOrderRepository orders) => _orders = orders;

    public async Task<List<CustomerOrderDto>> GetForCustomerAsync(int customerId, CancellationToken ct)
    {
        var orders = await _orders.GetOrderHistoryAsync(customerId, ct);

        return orders
            .Where(o => o.Status != OrderStatus.Cancelled)
            .OrderByDescending(o => o.PlacedOn)
            .Select(o => o.ToCustomerDto())
            .ToList();
    }
}
