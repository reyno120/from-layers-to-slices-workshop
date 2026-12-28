using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistence;

namespace Shop.Api.Endpoints.Orders.V1.SupportLookup.Get;

[ApiController]
[Route("api/v1/support/customers/{customerId:int}/orders")]
public sealed class GetOrdersForSupportEndpoint : ControllerBase
{
    private readonly ShopDbContext _db;

    public GetOrdersForSupportEndpoint(ShopDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<GetOrdersForSupportResponse>> Handle(int customerId, CancellationToken ct)
    {
        var customer = await _db.Customers.SingleOrDefaultAsync(c => c.Id == customerId, ct);
        if (customer is null)
        {
            return NotFound();
        }

        var orders = await _db.Orders
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.PlacedOn)
            .Select(o => new SupportOrder(o.Id, o.PlacedOn, o.Total, o.Status, o.CancellationReason))
            .ToListAsync(ct);

        return Ok(new GetOrdersForSupportResponse(customer.Id, customer.Name, customer.Email, orders));
    }
}
