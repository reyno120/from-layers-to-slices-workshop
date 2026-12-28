using Microsoft.AspNetCore.Mvc;
using Shop.Application.Dtos;
using Shop.Application.Interfaces;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/v1/customers/{customerId:int}/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderHistoryService _orderHistory;

    public OrdersController(IOrderHistoryService orderHistory) => _orderHistory = orderHistory;

    [HttpGet]
    public async Task<ActionResult<List<CustomerOrderDto>>> GetHistory(int customerId, CancellationToken ct) =>
        Ok(await _orderHistory.GetForCustomerAsync(customerId, ct));
}
