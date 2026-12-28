using Microsoft.AspNetCore.Mvc;
using Shop.Application.Dtos;
using Shop.Application.Interfaces;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/v1/customers/{customerId:int}/statement")]
public class AccountsController : ControllerBase
{
    private readonly IStatementService _statements;

    public AccountsController(IStatementService statements) => _statements = statements;

    [HttpGet]
    public async Task<ActionResult<StatementDto>> GetStatement(int customerId, CancellationToken ct)
    {
        var statement = await _statements.GetStatementAsync(customerId, ct);

        return statement is null ? NotFound() : Ok(statement);
    }
}
