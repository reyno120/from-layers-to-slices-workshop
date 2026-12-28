namespace Shop.Application.Dtos;

public record StatementDto(
    int CustomerId,
    string CustomerName,
    List<StatementLineDto> Lines,
    decimal TotalCharged,
    decimal TotalRefunded,
    decimal NetTotal);
