# Module 4: Vertical slices

**Time:** 60 minutes

## The analogy

Think of the file system on your personal computer. Your files are most likely organized by project, not into one folder for PDFs and another for images. When you work on a project, everything you need is together.

Organizing your application by controllers, services, repositories, and so on is like organizing your file system by the file type. Imagine you're planning a trip. Your itinerary is buried in a large folder of documents, and your budget is buried in a large folder of Excel files.

Vertical slices are like putting everything for that trip in one folder, so you can find what you need quickly.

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

REPR (Request, Endpoint, Response) keeps each part of an operation together: the request, the endpoint and the response. This grouping makes it easier to read the endpint from start to finish in one place. Each endpoint lives inside its own class, inside its own file. An endpoint stands alone, so you can change one without opening another.

This workshop uses standard ASP.NET Core MVC controllers for the endpoint classes: **one controller class and one action per endpoint**.

- The **request** is the route and action inputs, or an explicit request record.
- The **endpoint** is the controller and its single action.
- The **response** is a record defined with the endpoint or next to it.

Steve Smith (Ardalis) has a great blog article on this subject which you can find here: [“MVC Controllers are Dinosaurs: Embrace API Endpoints”](https://ardalis.com/mvc-controllers-are-dinosaurs-embrace-api-endpoints/).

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

The record can also be declared in `Endpoint.cs` isntead. I always recommend using C# `record` types for request and response objects to help enforce immutability.

Look at what the Lab 1 ticket costs here with this feature grouping approach: one `Where` clause, in a file that only order history uses.

## Slices can differ inside

One slice may be a ten-line query. Another may load an entity and call a rich domain model. Each uses what its problem needs.

## A note on layout

The layout and naming below are my personal preference. They aren't a hard rule for vertical slices, but they're my go-to recommendation after years of experience and practice, and they're what I use in production apps I've written myself.

- `Endpoints/` rather than `Features/`.
- Grouped by resource and API version, then by route and HTTP action.
- Simple file names (`Endpoint.cs`, `Request.cs`, `Response.cs`) and descriptive class names (`GetOrderHistoryEndpoint`).

For example, the first two points give these paths:

```text
Features/Orders/GetOrderHistory/Endpoint.cs    # Features/ layout, not used here
Endpoints/Orders/v1/Get/Endpoint.cs            # resource, then version, then action
Endpoints/GetOrderEndpoint.cs                  # flat layout: no version or resource grouping
```

In `Endpoints/Orders/v1/Cancel/Post/Endpoint.cs`, the file name stays the same across features, and the class name says what it does:

```csharp
public sealed class CancelOrderEndpoint : ControllerBase
{
    // POST api/v1/orders/{id}/cancel
}
```

For Azure Functions, the facilitator uses `Features/` instead of `Endpoints/`. 

Ultimately, choose what helps your team find things quickly and efficiently. Avoid redundant names like "Controller" in every file name.

## Activity

Take the request from [Module 1](01-layered-architecture.md) and sketch it as a slice. Which pieces disappear? Which move into one file?

Next: [Module 5, where coupling belongs](05-where-coupling-belongs.md)
