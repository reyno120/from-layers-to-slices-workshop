using Shop.Application.Dtos;

namespace Shop.Application.Interfaces;

public interface IStatementService
{
    Task<StatementDto?> GetStatementAsync(int customerId, CancellationToken ct);
}
