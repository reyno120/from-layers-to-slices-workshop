namespace Shop.Application.Dtos;

public record StatementLineDto(int OrderId, DateTime Date, string Type, decimal Amount);
