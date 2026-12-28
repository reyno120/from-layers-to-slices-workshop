namespace Shop.Application.Dtos;

public record SupportOrderLookupDto(
    int CustomerId,
    string CustomerName,
    string CustomerEmail,
    List<OrderDto> Orders);
