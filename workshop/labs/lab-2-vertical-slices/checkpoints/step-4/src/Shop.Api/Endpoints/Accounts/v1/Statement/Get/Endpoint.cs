using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Enums;
using Shop.Infrastructure.Persistence;

namespace Shop.Api.Endpoints.Accounts.V1.Statement.Get;

[ApiController]
[Route("api/v1/customers/{customerId:int}/statement")]
public sealed class GetStatementEndpoint : ControllerBase
{
    private readonly ShopDbContext _db;

    public GetStatementEndpoint(ShopDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<GetStatementResponse>> Handle(int customerId, CancellationToken ct)
    {
        var customer = await _db.Customers.SingleOrDefaultAsync(c => c.Id == customerId, ct);
        if (customer is null)
        {
            return NotFound();
        }

        var orders = await _db.Orders
            .Where(o => o.CustomerId == customerId)
            .Select(o => new { o.Id, o.PlacedOn, o.Total, o.Status, o.CancelledOn })
            .ToListAsync(ct);

        var lines = new List<StatementLine>();

        foreach (var order in orders)
        {
            lines.Add(new StatementLine(order.Id, order.PlacedOn, "Charge", order.Total));

            if (order.Status == OrderStatus.Cancelled)
            {
                lines.Add(new StatementLine(
                    order.Id, order.CancelledOn ?? order.PlacedOn, "Refund", -order.Total));
            }
        }

        var charged = lines.Where(l => l.Type == "Charge").Sum(l => l.Amount);
        var refunded = -lines.Where(l => l.Type == "Refund").Sum(l => l.Amount);

        return Ok(new GetStatementResponse(
            customer.Id,
            customer.Name,
            lines.OrderBy(l => l.Date).ToList(),
            charged,
            refunded,
            charged - refunded));
    }
}
