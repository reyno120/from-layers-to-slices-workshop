# Lab 2: Refactor to vertical slices

**Time:** 90 minutes · **Work:** step 1 together, then in pairs

You’ll start from the **original** code, without your Lab 1 change. Move each feature into its own slice, then ship the same ticket and a new feature.

## Ground rules

- **One endpoint, one controller.** Each operation gets its own MVC controller class with a single action, in its own file.
- **Old and new run side by side.** Move one feature at a time, and run the tests after each move.
- **Delete layer code only when nothing uses it.**
- **Don’t change the HTTP contract** while refactoring. Same routes, same field names, same status codes.
- **No new libraries.** Stick with plain ASP.NET Core MVC controllers, and skip the mediator.

### A suggested layout

The reference solutions use this layout. It’s the facilitator’s preference, not a requirement. The slice boundaries and the behavior are what count.

```text
src/Shop.Api/Endpoints/
  Orders/
    v1/
      Get/
        Endpoint.cs       # GetOrderHistoryEndpoint
        Response.cs       # GetOrderHistoryResponse
      SupportLookup/
        Get/
          Endpoint.cs     # GetOrdersForSupportEndpoint
          Response.cs
      Cancel/
        Post/
          Endpoint.cs     # CancelOrderEndpoint
  Accounts/
    v1/
      Statement/
        Get/
          Endpoint.cs     # GetStatementEndpoint
          Response.cs
```

## Before you start

From this folder:

```bash
dotnet build
dotnet test
```

All 11 tests should pass.

## Step 1: Move order history into a slice (together, 15 minutes)

1. Create a controller for `GET /api/v1/customers/{customerId}/orders` in `Shop.Api`.
2. Inject `ShopDbContext` and query it directly. Project straight to a response record that belongs to this slice.
3. Delete `OrdersController`. While both controllers claim the same route, requests fail with `500 Internal Server Error` (`AmbiguousMatchException`).
4. Run the tests.
5. Delete what nothing else uses: the order history service, its interface and its registration.

Which classes did you have to keep, and why?

## Step 2: Move the other two features (pairs, 30 minutes)

Refactor the **support lookup** and the **account statement** the same way. Each slice owns its query and its response shape, even where they look like order history’s.

When nothing uses the `Application` project any more, remove it:

```bash
dotnet reference remove ../Shop.Application/Shop.Application.csproj --project src/Shop.Api/Shop.Api.csproj
dotnet reference remove ../Shop.Application/Shop.Application.csproj --project src/Shop.Infrastructure/Shop.Infrastructure.csproj
dotnet sln Shop.slnx remove src/Shop.Application/Shop.Application.csproj
```

Then delete the `src/Shop.Application` folder, the `Infrastructure/Repositories` folder, and the registrations that referred to them.

## Step 3: Same ticket again (10 minutes)

> **Customers shouldn’t see cancelled orders in their order history.**

1. Copy [`OrderHistoryTicketTests.cs`](checkpoints/step-3/tests/Shop.Api.Tests/OrderHistoryTicketTests.cs) into `tests/Shop.Api.Tests/` and watch it fail.
2. Make the change.
3. Run **all** the tests. Are the support lookup and statement untouched?

## Step 4: Add a write (25 minutes)

Build `CancelOrder`:

| Case | Response |
| --- | --- |
| `POST /api/v1/orders/{orderId}/cancel` on a pending order | `204 No Content` |
| The order doesn’t exist | `404 Not Found` |
| The order is shipped or already cancelled | `409 Conflict` |

- Record when the order was cancelled, in `CancelledOn`.
- **The rule about which orders can be cancelled belongs in the `Order` entity**, not in the endpoint.

Copy [`CancelOrderTests.cs`](checkpoints/step-4/tests/Shop.Api.Tests/CancelOrderTests.cs) into your test project and make it pass.

## Step 5: Compare (10 minutes)

| Measure | Lab 1 | Lab 2 |
| --- | --- | --- |
| Files you opened to understand the change | | |
| Files you changed for the ticket | | |
| Tests that broke | | |
| Features you had to retest | | |

Then list the files involved in the order history `GET` request again, and compare with your Lab 1 warm-up.

## Stretch goal (optional)

> **Record why an order was cancelled, and show the reason to support only.**

- The cancel request accepts an optional body: `{ "reason": "Ordered twice" }`. Cancelling without a body still works.
- The support lookup returns `cancellationReason`. Order history and the statement don’t.
- This deliberately changes the support contract, so update that test. [`CancellationReasonTests.cs`](checkpoints/stretch/tests/Shop.Api.Tests/CancellationReasonTests.cs) covers the new behavior.
- You’ve changed the database schema, and the app doesn’t use migrations. Delete `src/Shop.Api/shop.db` before running it again.

## Fallen behind?

Each checkpoint is a complete, buildable copy of the code **after** that step. Open the folder, run `dotnet test`, and carry on from there.

| Checkpoint | State | Tests |
| --- | --- | --- |
| [`checkpoints/step-1`](checkpoints/step-1) | Order history is a slice | 11 |
| [`checkpoints/step-2`](checkpoints/step-2) | All three features are slices; `Application` is gone | 11 |
| [`checkpoints/step-3`](checkpoints/step-3) | Ticket done | 12 |
| [`checkpoints/step-4`](checkpoints/step-4) | `CancelOrder` added | 16 |
| [`checkpoints/stretch`](checkpoints/stretch) | Cancellation reason | 17 |

Next: [Module 6, benefits, trade-offs, and closing](../../modules/06-benefits-trade-offs-and-closing.md)
