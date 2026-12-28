using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Enums;
using Shop.Infrastructure.Persistence;

namespace Shop.Api.Endpoints.Orders.V1.Get;

[ApiController]
[Route("api/v1/customers/{customerId:int}/orders")]
public sealed class GetOrderHistoryEndpoint : ControllerBase
{
    private readonly ShopDbContext _db;

    public GetOrderHistoryEndpoint(ShopDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<GetOrderHistoryResponse>>> Handle(int customerId, CancellationToken ct)
    {
        var orders = await _db.Orders
            .Where(o => o.CustomerId == customerId && o.Status != OrderStatus.Cancelled)
            .OrderByDescending(o => o.PlacedOn)
            .Select(o => new GetOrderHistoryResponse(o.Id, o.PlacedOn, o.Total, o.Status))
            .ToListAsync(ct);

        return Ok(orders);
    }
}
