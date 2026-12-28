namespace Shop.Api.Tests;

public class OrderHistoryTests : ApiTest
{
    [Fact]
    public async Task Returns_the_customers_orders_newest_first()
    {
        var orders = await GetJsonAsync("/api/v1/customers/1/orders");

        Assert.Equal([1003, 1001], Ids(orders).Where(id => id is 1001 or 1003));
        Assert.DoesNotContain(2001, Ids(orders));
    }

    [Fact]
    public async Task Returns_the_expected_fields()
    {
        var orders = await GetJsonAsync("/api/v1/customers/1/orders");

        AssertFields(orders[0], "id", "placedOn", "total", "status");
    }

    [Fact]
    public async Task Returns_an_empty_list_for_a_customer_without_orders()
    {
        var orders = await GetJsonAsync("/api/v1/customers/3/orders");

        Assert.Empty(Ids(orders));
    }
}
