using System.Net;

namespace Shop.Api.Tests;

public class CancelOrderTests : ApiTest
{
    [Fact]
    public async Task Cancels_a_pending_order()
    {
        var response = await CancelAsync(1003);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var lookup = await GetJsonAsync("/api/v1/support/customers/1/orders");
        Assert.Equal("Cancelled", lookup.GetProperty("orders")[0].GetProperty("status").GetString());

        var history = await GetJsonAsync("/api/v1/customers/1/orders");
        Assert.DoesNotContain(1003, Ids(history));

        var statement = await GetJsonAsync("/api/v1/customers/1/statement");
        Assert.Equal(125.49m, statement.GetProperty("totalRefunded").GetDecimal());
    }

    [Theory]
    [InlineData(1001)] // shipped
    [InlineData(1002)] // already cancelled
    public async Task Rejects_an_order_that_is_not_pending(int orderId)
    {
        var response = await CancelAsync(orderId);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var statement = await GetJsonAsync("/api/v1/customers/1/statement");
        Assert.Equal(25.50m, statement.GetProperty("totalRefunded").GetDecimal());
    }

    [Fact]
    public async Task Returns_not_found_for_an_unknown_order()
    {
        var response = await CancelAsync(9999);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private Task<HttpResponseMessage> CancelAsync(int orderId) =>
        Client.PostAsync($"/api/v1/orders/{orderId}/cancel", null, TestContext.Current.CancellationToken);
}
