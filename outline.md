# Vertical Slice Architecture Workshop: Outline

Draft 2 · December 2026

## Workshop at a glance

**Core message:** Coupling isn’t bad. What matters is where you put it.

**Audience:** Developers working with C# and .NET. The workshop is intended for a small group; familiarity with Clean Architecture and DDD helps but isn’t required.

**Out of scope:** complex domain modeling, advanced CQRS, materialized views and projections.

**By the end, attendees can:**

1. Explain the coupling and navigation costs of organizing by technical layer.
2. Build a feature as a self-contained slice in ASP.NET Core.
3. Decide what belongs in a slice, in the domain, or in shared infrastructure.
4. Refactor a layered application to slices one feature at a time.
5. Say when vertical slices are a poor fit.

| Module | Time |
| --- | --- |
| 1. Welcome and framing | 15 min |
| 2. Layered and Clean Architecture refresher | 30 min |
| 3. Where layers hurt | 20 min |
| 4. Lab 1: One change, several broken features | 70 min |
| 5. Debrief and the repository question | 30 min |
| 6. Vertical slices | 60 min |
| 7. Where coupling belongs | 30 min |
| 8. Lab 2: Refactor to slices | 90 min |
| 9. CQRS and other payoffs | 20 min |
| 10. Trade-offs, adoption and wrap-up | 25 min |

That is 6.5 hours of content, or about an eight-hour day with lunch and two breaks. If time runs short, cut the items marked optional first.

## Proposed repository structure

Use the README as the entry point, with a participant path for asynchronous learners and a facilitator path for in-person delivery. Keep the written workshop content as the source of truth; slides are optional supporting material.

```text
README.md
workshop/
  participant-guide.md
  facilitator-guide.md
  modules/
    01-layered-architecture.md
    02-where-layers-hurt.md
    03-repository-anti-pattern.md
    04-vertical-slices.md
    05-where-coupling-belongs.md
    06-cqrs-and-trade-offs.md
  labs/
    lab-1-layered-app/
      README.md
      src/
      tests/
      checkpoints/
    lab-2-vertical-slices/
      README.md
      src/
      tests/
      checkpoints/
  slides/
```

- **README.md:** workshop overview, prerequisites, setup, and links to the in-person and asynchronous paths.
- **participant-guide.md and modules/:** the self-paced reading sequence, activities, and links into the labs.
- **facilitator-guide.md:** in-person timing, prompts, opening demo, delivery notes, and preparation checklist.
- **labs/:** each lab keeps its instructions, application source, tests, and recovery checkpoints together. The two labs can use separate `src/` and `tests/` directories so their starting code and test suites are easy to find.
- **slides/:** optional presentation materials; they should support rather than duplicate the written curriculum.

## 1. Welcome and framing (15 min)

**Opening demo: “Has anyone had to do something like this?”**

- **Set up (2 min):** Ask: “When you need to make a simple change to an endpoint or feature, has anyone had to do something like this?” Introduce a small, concrete change in a layered codebase, such as adding a field to an endpoint response.
- **Navigate (7 min):** Starting at the endpoint, follow the change through the actual code: response DTO, service and interface, repository and interface, query or entity, and any mapping along the way. Open the relevant files and projects as you go; don’t implement the change. Note the hops and places you’d need to inspect or edit, without implying every file must change.
- **Discuss (4 min):** Ask what looks familiar and where attendees would look for the full impact of the change. Invite a few examples from their own experience.
- **Frame (2 min):** Layered architecture solves real problems. Today’s question is what its navigation and coupling costs buy us, and where we might organize differently.

**Facilitator prep:** Build a layered demo codebase as part of the workshop materials, potentially using the Lab 1 starting code. Include an endpoint where the proposed change makes for a meaningful walkthrough. Rehearse the navigation and prepare a backup in case the live demo fails.

## 2. Layered and Clean Architecture refresher (30 min)

- Traditional N-layer: presentation → business logic → data access.
- Clean Architecture: dependencies point inward, and infrastructure implements interfaces defined by inner layers.
- What both set out to do: separate concerns, protect business rules, allow testing.
- Trace one request through the sample solution: endpoint → service → repository interface → repository → database.
- Make the key distinction: Clean Architecture governs **dependency direction**, while vertical slices govern **how code is grouped**. They can be combined. The target of this workshop is organizing by technical layer.

## 3. Where layers hurt (20 min)

- **No feature boundary.** Nothing says which code belongs to which use case.
- **Reuse by default.** Shared services, DTOs and repositories quietly connect unrelated features.
- **Wide blast radius.** A change in one layer can break endpoints nobody meant to touch.
- **Scattered navigation.** A simple GET spans many files, and “go to definition” stops at an interface.
- **Indirection without payoff.** An interface with one implementation and no testing or boundary need is only an extra hop.

## 4. Lab 1: One change, several broken features (70 min)

**Sample domain:** a small online store. It is familiar enough that nobody spends time learning it.

**Three features that share one repository method:**

- Customer order history
- Support agent order lookup
- Customer account statement, including refunds for cancelled orders

```csharp
public Task<List<Order>> GetOrderHistoryAsync(int customerId, CancellationToken ct) =>
    _db.Orders.Where(o => o.CustomerId == customerId).ToListAsync(ct);
```

**Give the code a believable history.** The method was written for customer order history. Support lookup and the account statement reused it later. Its name makes editing it look like the obvious move. Spread the callers across services, and don’t leave comments that give the trap away.

**Ticket:** “Customers shouldn’t see cancelled orders in their order history.”

**Expected move:** add a status filter to the repository method. The code compiles and order history works. Support can no longer see cancelled orders, and refunds vanish from the statement.

**Steps:**

1. Check the setup: build, run and pass the tests.
2. Warm up (10 min): list every file involved in the order history GET request.
3. Implement the ticket.
4. Run the tests again and explain each failure.
5. Fix it, then count the files touched and features retested.

**Facilitator notes:**

- Ship integration tests that exercise the HTTP endpoints. They make the breakage visible and survive the refactor in Lab 2.
- Some attendees will add a new method or a flag instead. Welcome this: it sets up Module 5.
- Stretch goal (optional): change a shared `OrderDto` for one screen and see who else is affected.

## 5. Debrief and the repository anti-pattern (30 min)

**Debrief:** Who broke what? Who avoided it, and what did that cost?

**Define the scope:** In this workshop, the repository anti-pattern is using a general-purpose repository as an application query layer, centralizing unrelated read use cases behind shared methods. This is not a claim that repositories as a whole are an anti-pattern.

**Two ways repositories tend to grow:**

- **The do-everything method:** flags and optional parameters serve many callers. It takes on many reasons to change (SRP), and each new case means editing it (OCP).
- **The method explosion:** `GetXWithY`, `GetXWithYAndZ`, `GetXWithZButNotY`. The class loses cohesion, and its fat interface strains ISP.

**Suggested position:** avoid general-purpose query repositories. EF Core’s `DbContext` and `DbSet` already provide unit of work and repository behavior.

**The DDD distinction:** a narrow repository that loads and saves an aggregate can be useful on the write side. That aggregate-focused repository is different from the general-purpose query repository described above; reads can query the database directly from the slice.

Discussion prompt: “Which of your repositories protects a boundary, and which only forwards calls?”

## 6. Vertical slices (60 min)

**The analogy:** people usually organize files by project, not into one folder for PDFs and another for images.

**The principle:** high cohesion within a slice, low coupling between slices. A slice holds everything one request needs.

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
          Endpoint.cs       # GetOrdersForSupportEndpoint
      Cancel/
        Post/
          Endpoint.cs       # CancelOrderEndpoint
  Accounts/
    v1/
      Statement/
        Get/
          Endpoint.cs       # GetStatementEndpoint
Domain/
Infrastructure/
```

**REPR (Request, Endpoint, Response):** organize each operation as its own endpoint class and file, rather than grouping unrelated actions in large controllers. Use standard ASP.NET Core MVC controllers for the endpoint classes: one controller class and one action per endpoint. Assign Steve Smith’s article [“MVC Controllers are Dinosaurs: Embrace API Endpoints”](https://ardalis.com/mvc-controllers-are-dinosaurs-embrace-api-endpoints/) as further reading.

**Presenter’s preferred organization (optional):** In ASP.NET Core Web API projects, prefer `Endpoints/` over `Features/`, group by resource and API version, then by route and HTTP action, and use simple file names such as `Endpoint.cs`, `Request.cs`, and `Response.cs` within each operation directory. Use descriptive class names such as `GetOrderHistoryEndpoint`, `GetOrderHistoryRequest`, and `GetOrderHistoryResponse`. Any request or response DTOs should be immutable record types. They may live in separate `Request.cs` and `Response.cs` files or alongside the endpoint class in `Endpoint.cs`; omit an explicit type when the route/action inputs or response do not need one. This is a personal convention to share, not a required workshop structure. For Azure Functions, the presenter uses `Features/`.

**Live demo:** show a standard MVC controller with a single action as one vertical slice. The request is represented by the route/action inputs, and the response shape is defined with the endpoint or a nearby response type.

**Endpoint.cs:**

```csharp
[ApiController]
[Route("customers/{customerId:int}/orders")]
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
            .Select(o => new GetOrderHistoryResponse(o.Id, o.PlacedOn, o.Total))
            .ToListAsync(ct);

        return Ok(orders);
    }
}
```

**Response.cs:**

```csharp
public sealed record GetOrderHistoryResponse(int Id, DateTime PlacedOn, decimal Total);
```

The response record could instead be declared in `Endpoint.cs`. Use the same immutable-record convention for an explicit request type.

**Workshop implementation:** use standard ASP.NET Core MVC controllers, not Minimal APIs or FastEndpoints. No mediator library is required to apply vertical slices or the REPR pattern.

**Make clear:** slices can differ inside. One may be a ten-line query, another may use a rich domain model.

## 7. Where coupling belongs (30 min)

| Code | Where it goes | Why |
| --- | --- | --- |
| Business rules and invariants | Domain | A rule change **should** apply everywhere |
| Logging, auth, validation pipeline, error handling | Cross-cutting infrastructure | Consistency is the goal |
| Queries, request and response shapes | The slice | They change for feature-specific reasons |
| Code that merely looks alike | Duplicate it for now | It may diverge |

- DRY is about duplicated **knowledge**, not similar-looking text. Two identical DTOs can be fine; two copies of a refund rule are a bug waiting to happen.
- Extract shared code when the copies change together for the same reason.
- Slices shouldn’t call each other’s handlers. Move the shared rule to the domain, or communicate through events.

## 8. Lab 2: Refactor to slices (90 min)

Start from the original code, without the Lab 1 change.

1. **Together (15 min):** move order history into a slice, live, using REPR with one single-action MVC controller class per endpoint and one file per class.
2. **Pairs (30 min):** refactor the support lookup and account statement the same way.
3. **Same ticket again (10 min):** hide cancelled orders from customer history. Run all tests and confirm the other features are untouched.
4. **Add a write (25 min):** build `CancelOrder`. Shipped orders can’t be cancelled, and that rule belongs in the `Order` entity.
5. **Compare (10 min):** files touched and tests broken, against Lab 1.

**Stretch goal (optional):** record a cancellation reason and show it to support only.

**Facilitator notes:** keep the old and new styles running side by side, delete layer code only when nothing uses it, and provide a checkpoint after each step. Require one endpoint class/file per operation for the REPR exercise, but do not require the presenter’s preferred folder layout or naming conventions; evaluate the refactor on slice boundaries and behavior.

## 9. CQRS and other payoffs (20 min)

- **CQRS:** each slice is already a command or a query. Reads can project straight to a response while writes such as CancelOrder go through the domain. No second database is needed.
- **Smaller backlog items:** a change that stays in one slice is easier to build, test and integrate in small batches.
- **Parallel work, human or agent:** separate slices mean fewer collisions. Shared files such as the domain, migrations and startup registration can still conflict.

## 10. Trade-offs, adoption and wrap-up (25 min)

**Costs to state plainly:**

- Similar code may drift apart.
- A shared rule can be missed if it never reaches the domain.
- Handlers can swell into transaction scripts.
- Consistency depends on team conventions.
- Small CRUD apps or stable, heavily shared logic may gain little.

**Adopting it at work:** write new features as slices, then migrate old ones when you next change them. Consider architecture tests to stop slices referencing each other.

**Close:** revisit the opening demo: how would that change look if the feature were organized as a slice? Each attendee names one feature they would slice first.

## Preparation checklist

- [ ] Lab starting code and a checkpoint for each step
- [ ] Build the layered opening demo codebase and prepare its endpoint, navigation path and backup
- [ ] Integration tests for all three features and for `CancelOrder`
- [ ] Setup instructions sent in advance (SDK, IDE, database); SQLite keeps setup light
- [ ] A dry run of both labs with one person new to the idea
- [ ] One-page takeaway: the “where does this code go?” table

## Open decisions

- Do you want a shorter half-day version too?
