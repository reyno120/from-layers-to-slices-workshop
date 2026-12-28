using System.Net;
using System.Net.Http.Json;

namespace Shop.Api.Tests;

public class CancellationReasonTests : ApiTest
{
    [Fact]
    public async Task Support_sees_why_an_order_was_cancelled()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/v1/orders/1003/cancel",
            new { reason = "Ordered twice" },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var lookup = await GetJsonAsync("/api/v1/support/customers/1/orders");
        Assert.Equal("Ordered twice", lookup.GetProperty("orders")[0].GetProperty("cancellationReason").GetString());
    }
}
