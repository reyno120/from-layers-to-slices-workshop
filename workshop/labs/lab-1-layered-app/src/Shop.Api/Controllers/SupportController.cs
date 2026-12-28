using Microsoft.AspNetCore.Mvc;
using Shop.Application.Dtos;
using Shop.Application.Interfaces;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/v1/support/customers/{customerId:int}/orders")]
public class SupportController : ControllerBase
{
    private readonly ISupportOrderService _supportOrders;

    public SupportController(ISupportOrderService supportOrders) => _supportOrders = supportOrders;

    [HttpGet]
    public async Task<ActionResult<SupportOrderLookupDto>> LookupOrders(int customerId, CancellationToken ct)
    {
        var lookup = await _supportOrders.LookupAsync(customerId, ct);

        return lookup is null ? NotFound() : Ok(lookup);
    }
}
