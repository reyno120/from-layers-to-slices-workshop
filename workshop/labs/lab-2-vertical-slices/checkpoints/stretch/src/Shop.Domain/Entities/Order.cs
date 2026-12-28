using Shop.Domain.Enums;

namespace Shop.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedOn { get; set; }
    public decimal Total { get; set; }
    public OrderStatus Status { get; set; }
    public string? TrackingNumber { get; set; }
    public DateTime? CancelledOn { get; set; }
    public string? CancellationReason { get; set; }

    public bool TryCancel(DateTime cancelledOn, string? reason)
    {
        if (Status != OrderStatus.Pending)
        {
            return false;
        }

        Status = OrderStatus.Cancelled;
        CancelledOn = cancelledOn;
        CancellationReason = reason;
        return true;
    }
}
