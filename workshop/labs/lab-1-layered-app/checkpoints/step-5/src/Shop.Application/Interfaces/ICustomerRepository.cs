using Shop.Domain.Entities;

namespace Shop.Application.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int customerId, CancellationToken ct);
}
