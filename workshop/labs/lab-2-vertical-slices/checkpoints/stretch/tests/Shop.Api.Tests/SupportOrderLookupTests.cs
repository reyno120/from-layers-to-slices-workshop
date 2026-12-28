using System.Net;

namespace Shop.Api.Tests;

public class SupportOrderLookupTests : ApiTest
{
    [Fact]
    public async Task Shows_every_order_including_cancelled_ones()
    {
        var lookup = await GetJsonAsync("/api/v1/support/customers/1/orders");
        var orders = lookup.GetProperty("orders");

        Assert.Equal([1003, 1002, 1001], Ids(orders));
        Assert.Equal("Cancelled", orders[1].GetProperty("status").GetString());
    }

    [Fact]
    public async Task Shows_who_the_customer_is()
    {
        var lookup = await GetJsonAsync("/api/v1/support/customers/1/orders");

        Assert.Equal("Avery Stone", lookup.GetProperty("customerName").GetString());
        Assert.Equal("avery@example.com", lookup.GetProperty("customerEmail").GetString());
    }

    [Fact]
    public async Task Returns_the_expected_fields()
    {
        var lookup = await GetJsonAsync("/api/v1/support/customers/1/orders");

        AssertFields(lookup, "customerId", "customerName", "customerEmail", "orders");
        AssertFields(
            lookup.GetProperty("orders")[0], "id", "placedOn", "total", "status", "cancellationReason");
    }

    [Fact]
    public async Task Returns_not_found_for_an_unknown_customer()
    {
        var response = await Client.GetAsync(
            "/api/v1/support/customers/999/orders", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
