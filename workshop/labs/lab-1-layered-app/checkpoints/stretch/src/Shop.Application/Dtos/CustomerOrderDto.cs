namespace Shop.Application.Dtos;

public record CustomerOrderDto(int Id, DateTime PlacedOn, decimal Total);
