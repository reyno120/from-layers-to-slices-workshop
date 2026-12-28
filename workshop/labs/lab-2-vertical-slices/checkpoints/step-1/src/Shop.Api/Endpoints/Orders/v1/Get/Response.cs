using Shop.Domain.Enums;

namespace Shop.Api.Endpoints.Orders.V1.Get;

public sealed record GetOrderHistoryResponse(int Id, DateTime PlacedOn, decimal Total, OrderStatus Status);
