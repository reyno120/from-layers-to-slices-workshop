namespace Shop.Api.Tests;

public class OrderHistoryTicketTests : ApiTest
{
    [Fact]
    public async Task Customers_do_not_see_cancelled_orders_in_their_history()
    {
        var orders = await GetJsonAsync("/api/v1/customers/1/orders");

        Assert.Equal([1003, 1001], Ids(orders));
    }
}
