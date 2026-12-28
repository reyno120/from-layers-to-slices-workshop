using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistence;

namespace Shop.Api.Endpoints.Orders.V1.Cancel.Post;

[ApiController]
[Route("api/v1/orders/{orderId:int}/cancel")]
public sealed class CancelOrderEndpoint : ControllerBase
{
    private readonly ShopDbContext _db;

    public CancelOrderEndpoint(ShopDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Handle(
        int orderId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] CancelOrderRequest? request,
        CancellationToken ct)
    {
        var order = await _db.Orders.SingleOrDefaultAsync(o => o.Id == orderId, ct);
        if (order is null)
        {
            return NotFound();
        }

        if (!order.TryCancel(DateTime.UtcNow, request?.Reason))
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Only pending orders can be cancelled.",
                detail: $"Order {order.Id} is {order.Status}.");
        }

        await _db.SaveChangesAsync(ct);

        return NoContent();
    }
}
