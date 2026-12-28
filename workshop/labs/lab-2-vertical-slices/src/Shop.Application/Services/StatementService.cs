using Shop.Application.Dtos;
using Shop.Application.Interfaces;
using Shop.Domain.Enums;

namespace Shop.Application.Services;

public class StatementService : IStatementService
{
    private readonly ICustomerRepository _customers;
    private readonly IOrderRepository _orders;

    public StatementService(ICustomerRepository customers, IOrderRepository orders)
    {
        _customers = customers;
        _orders = orders;
    }

    public async Task<StatementDto?> GetStatementAsync(int customerId, CancellationToken ct)
    {
        var customer = await _customers.GetByIdAsync(customerId, ct);
        if (customer is null)
        {
            return null;
        }

        var orders = await _orders.GetOrderHistoryAsync(customerId, ct);
        var lines = new List<StatementLineDto>();

        foreach (var order in orders)
        {
            lines.Add(new StatementLineDto(order.Id, order.PlacedOn, "Charge", order.Total));

            if (order.Status == OrderStatus.Cancelled)
            {
                lines.Add(new StatementLineDto(
                    order.Id, order.CancelledOn ?? order.PlacedOn, "Refund", -order.Total));
            }
        }

        var charged = lines.Where(l => l.Type == "Charge").Sum(l => l.Amount);
        var refunded = -lines.Where(l => l.Type == "Refund").Sum(l => l.Amount);

        return new StatementDto(
            customer.Id,
            customer.Name,
            lines.OrderBy(l => l.Date).ToList(),
            charged,
            refunded,
            charged - refunded);
    }
}
