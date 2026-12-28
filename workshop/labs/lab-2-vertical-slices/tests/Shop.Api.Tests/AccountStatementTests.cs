using System.Net;
using System.Text.Json;

namespace Shop.Api.Tests;

public class AccountStatementTests : ApiTest
{
    [Fact]
    public async Task Includes_the_charge_and_refund_for_a_cancelled_order()
    {
        var statement = await GetJsonAsync("/api/v1/customers/1/statement");

        var lines = statement.GetProperty("lines").EnumerateArray()
            .Where(l => l.GetProperty("orderId").GetInt32() == 1002)
            .Select(Describe)
            .ToArray();

        Assert.Equal(["Charge 25.50", "Refund -25.50"], lines);
    }

    [Fact]
    public async Task Totals_charges_and_refunds()
    {
        var statement = await GetJsonAsync("/api/v1/customers/1/statement");

        Assert.Equal(165.49m, statement.GetProperty("totalCharged").GetDecimal());
        Assert.Equal(25.50m, statement.GetProperty("totalRefunded").GetDecimal());
        Assert.Equal(139.99m, statement.GetProperty("netTotal").GetDecimal());
    }

    [Fact]
    public async Task Returns_the_expected_fields()
    {
        var statement = await GetJsonAsync("/api/v1/customers/1/statement");

        AssertFields(
            statement, "customerId", "customerName", "lines", "totalCharged", "totalRefunded", "netTotal");
        AssertFields(statement.GetProperty("lines")[0], "orderId", "date", "type", "amount");
    }

    [Fact]
    public async Task Returns_not_found_for_an_unknown_customer()
    {
        var response = await Client.GetAsync(
            "/api/v1/customers/999/statement", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static string Describe(JsonElement line) =>
        $"{line.GetProperty("type").GetString()} {line.GetProperty("amount").GetDecimal():0.00}";
}
