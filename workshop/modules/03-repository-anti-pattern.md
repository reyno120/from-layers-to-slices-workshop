# Module 3: Debrief and the repository anti-pattern

**Time:** 10 minutes

> Do [Lab 1](../labs/lab-1-layered-app/README.md) before reading this. It gives away the answer.

## Debrief

Who broke what? Who avoided it, and what did that cost?

All three features in Lab 1 go through one method:

```csharp
public Task<List<Order>> GetOrderHistoryAsync(int customerId, CancellationToken ct) =>
    _db.Orders.Where(o => o.CustomerId == customerId).ToListAsync(ct);
```

The name says order history, but three features depend on it: customer order history, support lookup and the account statement. That name makes editing it look like the obvious move for the ticket.

Add a status filter there and the code compiles, and order history works. But:

- Support agents can no longer see cancelled orders.
- Cancelled orders, and their refunds, vanish from the account statement.

Nothing was wrong with the filter. It was in the wrong place, and nothing in the code said so.

## What “repository anti-pattern” means here

In this workshop, the **repository anti-pattern** is using a general-purpose repository as an application query layer, which centralizes unrelated read use cases behind shared methods.

## Two ways these repositories grow

### The do-everything method

```csharp
Task<List<Order>> GetOrdersAsync(
    int customerId,
    bool includeCancelled = false,
    bool includeItems = false,
    DateTime? since = null,
    CancellationToken ct = default);
```

Flags and optional parameters serve many callers. The method takes on many reasons to change, and each new case means editing it.

### The method explosion

```csharp
GetOrderHistoryAsync
GetOrderHistoryWithoutCancelledAsync
GetOrderHistoryWithItemsAsync
GetOrderHistoryWithItemsSinceAsync
GetOrderHistoryForStatementAsync
```

The class loses cohesion, and every consumer depends on a wide interface it mostly doesn’t use.

If you fixed Lab 1 with a new method or a flag, you took the first step down one of these paths. It was a reasonable step. The question is where the tenth one leaves you.

## Suggested position

**Avoid general-purpose query repositories.** EF Core’s `DbContext` and `DbSet` already provide unit of work and repository behavior. Each read can query the database directly and ask for exactly what it needs.

The strongest counterargument is the write side. A repository that loads and saves one aggregate protects an invariant, and that's a fair use. The trouble starts when the same repository also answers read questions for the whole application.

## Discuss

> Which of your repositories protects a boundary, and which only forwards calls?

Next: [Module 4, vertical slices](04-vertical-slices.md)
