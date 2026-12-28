using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

namespace Shop.Api.Tests;

// Tests use only the HTTP API and the seeded data, so they keep working when the code moves around.
public abstract class ApiTest : IDisposable
{
    private readonly SqliteConnection _keepAlive;
    private readonly WebApplicationFactory<Program> _factory;

    protected ApiTest()
    {
        var connectionString = $"Data Source=shop-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";

        _keepAlive = new SqliteConnection(connectionString);
        _keepAlive.Open();

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseSetting("ConnectionStrings:Shop", connectionString)
            .ConfigureLogging(logging => logging.ClearProviders()));

        Client = _factory.CreateClient();
    }

    protected HttpClient Client { get; }

    protected async Task<JsonElement> GetJsonAsync(string url)
    {
        var response = await Client.GetAsync(url, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        using var document = JsonDocument.Parse(body);
        return document.RootElement.Clone();
    }

    protected static int[] Ids(JsonElement orders) =>
        orders.EnumerateArray().Select(o => o.GetProperty("id").GetInt32()).ToArray();

    protected static void AssertFields(JsonElement element, params string[] expected) =>
        Assert.Equal(expected.Order(), element.EnumerateObject().Select(p => p.Name).Order());

    public void Dispose()
    {
        _factory.Dispose();
        _keepAlive.Dispose();
        GC.SuppressFinalize(this);
    }
}
