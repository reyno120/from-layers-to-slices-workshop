# Module 6: Vertical slices

**Time:** 60 minutes

## The analogy

People usually organize their files by project, not into one folder for PDFs and another for images. When you work on a project, everything you need is together.

## The principle

**High cohesion within a slice, low coupling between slices.** A slice holds everything one request needs.

```text
Layers                         Slices

Controllers  ▢ ▢ ▢             ┃ Order    ┃ Support  ┃ Statement ┃
Services     ▢ ▢ ▢             ┃ history  ┃ lookup   ┃           ┃
Repositories ▢ ▢ ▢             ┃          ┃          ┃           ┃
                               ┃ endpoint ┃ endpoint ┃ endpoint  ┃
A feature cuts across          ┃ query    ┃ query    ┃ query     ┃
every row.                     ┃ response ┃ response ┃ response  ┃
```

## What it looks like

```text
Endpoints/
  Orders/
    v1/
      Get/
        Endpoint.cs       # GetOrderHistoryEndpoint
        Request.cs        # optional: GetOrderHistoryRequest
        Response.cs       # optional: GetOrderHistoryResponse
      SupportLookup/
        Get/
          Endpoint.cs     # GetOrdersForSupportEndpoint
      Cancel/
        Post/
          Endpoint.cs     # CancelOrderEndpoint
  Accounts/
    v1/
      Statement/
        Get/
          Endpoint.cs     # GetStatementEndpoint
Domain/
Infrastructure/
```

In the lab solution, `Endpoints/` lives in the `Api` project, and `Domain` and `Infrastructure` remain separate projects.

## REPR: Request, Endpoint, Response

Organize each operation as its own endpoint class and file, instead of grouping unrelated actions in large controllers.

This workshop uses standard ASP.NET Core MVC controllers for the endpoint classes: **one controller class and one action per endpoint**.

- The **request** is the route and action inputs, or an explicit request record.
- The **endpoint** is the controller and its single action.
- The **response** is a record defined with the endpoint or next to it.

Further reading: Steve Smith, [“MVC Controllers are Dinosaurs: Embrace API Endpoints”](https://ardalis.com/mvc-controllers-are-dinosaurs-embrace-api-endpoints/).

## A slice in full

**`Endpoint.cs`**

```csharp
[ApiController]
[Route("api/v1/customers/{customerId:int}/orders")]
public sealed class GetOrderHistoryEndpoint : ControllerBase
{
    private readonly ShopDbContext _db;

    public GetOrderHistoryEndpoint(ShopDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<GetOrderHistoryResponse>>> Handle(
        int customerId, CancellationToken ct)
    {
        var orders = await _db.Orders
            .Where(o => o.CustomerId == customerId
                     && o.Status != OrderStatus.Cancelled)
            .OrderByDescending(o => o.PlacedOn)
            .Select(o => new GetOrderHistoryResponse(o.Id, o.PlacedOn, o.Total, o.Status))
            .ToListAsync(ct);

        return Ok(orders);
    }
}
```

**`Response.cs`**

```csharp
public sealed record GetOrderHistoryResponse(int Id, DateTime PlacedOn, decimal Total, OrderStatus Status);
```

The record could instead be declared in `Endpoint.cs`. Use immutable records for explicit request and response types, and leave a type out when the route inputs or response don’t need one.

Look at what the Lab 1 ticket costs here: one `Where` clause, in a file that only order history uses.

## Slices can differ inside

One slice may be a ten-line query. Another may load an entity and call a rich domain model. Each uses what its problem needs.

No mediator library is required to apply vertical slices or REPR.

## A note on layout

The folder layout above is the facilitator’s preference for ASP.NET Core Web API projects, not a rule:

- `Endpoints/` rather than `Features/`.
- Grouped by resource and API version, then by route and HTTP action.
- Simple file names (`Endpoint.cs`, `Request.cs`, `Response.cs`) and descriptive class names (`GetOrderHistoryEndpoint`).

For Azure Functions, the facilitator uses `Features/`. Choose what helps your team find things.

## Activity

Take the request from [Module 2](01-layered-architecture.md) and sketch it as a slice. Which pieces disappear? Which move into one file?

Next: [Module 7, where coupling belongs](05-where-coupling-belongs.md)
