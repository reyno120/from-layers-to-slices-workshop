using Shop.Application.Dtos;
using Shop.Application.Interfaces;
using Shop.Application.Mappings;

namespace Shop.Application.Services;

public class SupportOrderService : ISupportOrderService
{
    private readonly ICustomerRepository _customers;
    private readonly IOrderRepository _orders;

    public SupportOrderService(ICustomerRepository customers, IOrderRepository orders)
    {
        _customers = customers;
        _orders = orders;
    }

    public async Task<SupportOrderLookupDto?> LookupAsync(int customerId, CancellationToken ct)
    {
        var customer = await _customers.GetByIdAsync(customerId, ct);
        if (customer is null)
        {
            return null;
        }

        var orders = await _orders.GetOrderHistoryAsync(customerId, ct);

        return new SupportOrderLookupDto(
            customer.Id,
            customer.Name,
            customer.Email,
            orders.OrderByDescending(o => o.PlacedOn).Select(o => o.ToDto()).ToList());
    }
}
