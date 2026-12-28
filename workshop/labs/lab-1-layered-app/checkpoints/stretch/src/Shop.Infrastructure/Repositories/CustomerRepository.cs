using Microsoft.EntityFrameworkCore;
using Shop.Application.Interfaces;
using Shop.Domain.Entities;
using Shop.Infrastructure.Persistence;

namespace Shop.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly ShopDbContext _db;

    public CustomerRepository(ShopDbContext db) => _db = db;

    public Task<Customer?> GetByIdAsync(int customerId, CancellationToken ct) =>
        _db.Customers.SingleOrDefaultAsync(c => c.Id == customerId, ct);
}
