using Shop.Domain.Enums;

namespace Shop.Api.Endpoints.Orders.V1.SupportLookup.Get;

public sealed record GetOrdersForSupportResponse(
    int CustomerId,
    string CustomerName,
    string CustomerEmail,
    List<SupportOrder> Orders);

public sealed record SupportOrder(
    int Id,
    DateTime PlacedOn,
    decimal Total,
    OrderStatus Status,
    string? CancellationReason);
