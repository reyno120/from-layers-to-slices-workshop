using Shop.Application.Dtos;

namespace Shop.Application.Interfaces;

public interface ISupportOrderService
{
    Task<SupportOrderLookupDto?> LookupAsync(int customerId, CancellationToken ct);
}
