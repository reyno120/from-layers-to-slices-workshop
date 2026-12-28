using Shop.Domain.Enums;

namespace Shop.Application.Dtos;

public record OrderDto(int Id, DateTime PlacedOn, decimal Total, OrderStatus Status);
