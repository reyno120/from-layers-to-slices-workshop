using Shop.Application.Dtos;
using Shop.Domain.Entities;

namespace Shop.Application.Mappings;

public static class OrderMappings
{
    public static OrderDto ToDto(this Order order) =>
        new(order.Id, order.PlacedOn, order.Total, order.Status);

    public static CustomerOrderDto ToCustomerDto(this Order order) =>
        new(order.Id, order.PlacedOn, order.Total);
}
