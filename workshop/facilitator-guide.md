# Facilitator guide

For in-person delivery. **This guide contains the lab answers.**

The written modules and labs are the source of truth. The [slides](slides/slides.md) support them and don’t replace them.

## Preparation checklist

- [ ] Send the [setup instructions](../README.md#before-the-workshop) in advance. Ask attendees to run `dotnet build` and `dotnet test` in `workshop/labs/lab-1-layered-app`. The first restore needs access to NuGet.
- [ ] Run both labs and every checkpoint on the machine you’ll present from.
- [ ] Rehearse the [opening demo](#opening-demo) and prepare its backup.
- [ ] Do a dry run of both labs with one person new to the idea.
- [ ] Print or share the [one-page takeaway](takeaway.md).
- [ ] Before the session, check `git status` is clean so your demo code is the original code.

## Schedule

5 hours 45 minutes of content, plus a 30-minute buffer. With lunch and two breaks, that fits an eight-hour day.

| Session | Length | Material |
| --- | --- | --- |
| Welcome and framing | 15 min | [Opening demo](#opening-demo) |
| Module 1: Layered and Clean Architecture refresher | 20 min | [Module](modules/01-layered-architecture.md) |
| Module 2: Where layers hurt | 15 min | [Module](modules/02-where-layers-hurt.md) |
| Break | 15 min | |
| **Lab 1** | 60 min | [Lab](labs/lab-1-layered-app/README.md) |
| Module 3: Debrief and the repository question | 30 min | [Module](modules/03-repository-anti-pattern.md) |
| Lunch | 60 min | |
| Module 4: Vertical slices | 45 min | [Module](modules/04-vertical-slices.md) |
| Module 5: Where coupling belongs | 25 min | [Module](modules/05-where-coupling-belongs.md) |
| Break | 15 min | |
| **Lab 2** | 90 min | [Lab](labs/lab-2-vertical-slices/README.md) |
| Module 6: Benefits and patterns that fit slices | 20 min | [Module](modules/06-benefits-trade-offs-and-closing.md#benefits-for-delivery-and-teams) |
| Module 6: Costs, adoption and close | 25 min | [Slides](slides/slides.md) (Costs and Adopting it), then [Module](modules/06-benefits-trade-offs-and-closing.md) |
| Buffer | 30 min | Questions, overruns, or extra discussion |
| End | | |

**If time runs short, cut the optional items first:** the Lab 1 stretch goal, the [note on folder layout](modules/04-vertical-slices.md#a-note-on-layout) and the Lab 2 stretch goal.

Have attendees hold off on Module 3 until they’ve finished Lab 1. It gives away the answer.

## Opening demo

**“Has anyone had to do something like this?”** Uses the [Lab 1 starting code](labs/lab-1-layered-app). The change: **add a tracking number to the order history response.** Don’t implement it.

### Set up (2 min)

Ask: “When you need to make a simple change to an endpoint or feature, has anyone had to do something like this?” Show the current response:

```bash
dotnet run --project src/Shop.Api
```

Send the order history request from `src/Shop.Api/Shop.Api.http`. There’s no tracking number.

### Navigate (7 min)

Open each file as you go. All paths are under `workshop/labs/lab-1-layered-app/src/`.

| # | Open | Say |
| --- | --- | --- |
| 1 | [`Shop.Api/Controllers/OrdersController.cs`](labs/lab-1-layered-app/src/Shop.Api/Controllers/OrdersController.cs) | It returns `OrderDto`. It asks a service. |
| 2 | [`Shop.Application/Dtos/OrderDto.cs`](labs/lab-1-layered-app/src/Shop.Application/Dtos/OrderDto.cs) | No tracking number. We’d edit this. |
| 3 | [`Shop.Application/Interfaces/IOrderHistoryService.cs`](labs/lab-1-layered-app/src/Shop.Application/Interfaces/IOrderHistoryService.cs) | “Go to definition” stops here. |
| 4 | [`Shop.Application/Services/OrderHistoryService.cs`](labs/lab-1-layered-app/src/Shop.Application/Services/OrderHistoryService.cs) | This calls a repository, then maps. |
| 5 | [`Shop.Application/Mappings/OrderMappings.cs`](labs/lab-1-layered-app/src/Shop.Application/Mappings/OrderMappings.cs) | The mapping. We’d edit this too. |
| 6 | [`Shop.Application/Interfaces/IOrderRepository.cs`](labs/lab-1-layered-app/src/Shop.Application/Interfaces/IOrderRepository.cs) | Another interface. |
| 7 | [`Shop.Infrastructure/Repositories/OrderRepository.cs`](labs/lab-1-layered-app/src/Shop.Infrastructure/Repositories/OrderRepository.cs) | The query loads the whole entity, so no change is needed. We had to check. |
| 8 | [`Shop.Domain/Entities/Order.cs`](labs/lab-1-layered-app/src/Shop.Domain/Entities/Order.cs) | `TrackingNumber` already exists, so there’s no schema change. |

**Don’t run “Find all references” on `GetOrderHistoryAsync`, and don’t open the other services.** It gives away Lab 1.

Note the hops out loud: eight files in four projects, to edit about two. Don’t imply that every file must change.

### Discuss (4 min)

- What looks familiar?
- Where would you look for the full impact of this change?

Invite a few examples from attendees’ own work.

### Frame (2 min)

“Layered architecture solves real problems. Today’s question is what its navigation and coupling costs buy us, and where we might organize differently.”

### Backup

If the live demo fails, walk through the table above with the slides. Also record the navigation during rehearsal, so you can play it.

## Module 1: Layered and Clean Architecture refresher

- Ask who works in N-layer, who works in Clean Architecture, and who isn’t sure.
- Land the key distinction: Clean Architecture governs **dependency direction**; vertical slices govern **how code is grouped**. They can be combined. The target today is organizing by technical layer, not Clean Architecture.

## Module 2: Where layers hurt

- Ask for a story about a change that broke something unrelated.
- Don’t mention repositories being shared in the sample app.

## Lab 1

**Suggested pacing (60 min):** setup 5, warm-up 10, ticket 5, explain failures 15, fix and count 20, buffer 5.

### The trap

`IOrderRepository.GetOrderHistoryAsync` is used by three services: order history, support lookup and the account statement. Its name makes editing it look like the obvious move. Nothing in the code warns about it, on purpose. Don’t hint.

### Warm-up answer

| Core files | Wiring and supporting files |
| --- | --- |
| `OrdersController.cs` | `Program.cs` |
| `IOrderHistoryService.cs` | `Shop.Application/DependencyInjection.cs` |
| `OrderHistoryService.cs` | `Shop.Infrastructure/DependencyInjection.cs` |
| `OrderDto.cs` | `OrderStatus.cs` |
| `OrderMappings.cs` | |
| `IOrderRepository.cs` | |
| `OrderRepository.cs` | |
| `ShopDbContext.cs` | |
| `Order.cs` | |

Totals will vary with what people count. In Lab 2 the slice itself is two files: `Endpoint.cs` and `Response.cs`.

### Expected move and failures

Filtering in the repository compiles and fixes order history ([`checkpoints/step-3`](labs/lab-1-layered-app/checkpoints/step-3)). Three tests fail:

| Test | What broke |
| --- | --- |
| `SupportOrderLookupTests.Shows_every_order_including_cancelled_ones` | Support can’t see cancelled orders |
| `AccountStatementTests.Includes_the_charge_and_refund_for_a_cancelled_order` | The refund line vanished |
| `AccountStatementTests.Totals_charges_and_refunds` | The totals are wrong |

The net total stays the same, because the charge and refund disappear together. Point that out: a check of the bottom line alone would have missed it.

### Fixes

- **Filter in `OrderHistoryService`** ([`checkpoints/step-5`](labs/lab-1-layered-app/checkpoints/step-5)).
- **Add a new repository method.** Accept it. It sets up the “method explosion” in Module 3.
- **Add a flag.** Accept it too. It sets up the “do-everything method”.

### Stretch goal

Removing `Status` from `OrderDto` takes it away from the support lookup as well. The reference solution ([`checkpoints/stretch`](labs/lab-1-layered-app/checkpoints/stretch)) gives customer history its own DTO.

## Module 3: Debrief and the repository question

- Who broke what? Who avoided it, and what did that cost?
- Be precise about scope: the anti-pattern is a general-purpose repository used as an application query layer. Repositories as a whole aren’t the problem, and a narrow aggregate repository can be useful on the write side.
- Discussion prompt: “Which of your repositories protects a boundary, and which only forwards calls?”

## Module 4: Vertical slices

**Live demo:** show a standard MVC controller with a single action as one vertical slice, using the order history endpoint in [`checkpoints/step-1`](labs/lab-2-vertical-slices/checkpoints/step-1). Point out that the request is the route input and the response is defined next to the endpoint. Walk through the finished code here; you’ll build it with the room in Lab 2, step 1.

The folder layout is your preference. Say so.

## Module 5: Where coupling belongs

Activity answers:

1. Approval threshold: **domain**. It’s a business rule.
2. Correlation ID: **cross-cutting infrastructure**.
3. CSV column list: **the slice**.
4. Two email validators: **usually duplicate for now**. If it’s really an invariant, such as “a customer must have an email”, it belongs in the domain.

## Lab 2

**Pacing (90 min):** together 15, pairs 30, ticket 10, write 25, compare 10.

- Keep the old and new styles running side by side. Delete layer code only when nothing uses it.
- Require one endpoint class and file per operation. **Don’t require your folder layout or names.** Judge the refactor on slice boundaries and behavior.
- Each step has a checkpoint. Move people on rather than letting them fall behind.

### Step 1, live

1. Create the endpoint and response, querying `ShopDbContext` directly.
2. Run the tests **before** deleting `OrdersController`. The order history tests fail with `500 Internal Server Error`, because two actions match the route. Running the app shows the `AmbiguousMatchException`.
3. Delete the controller, then the service, interface and registration.
4. Ask what had to stay: `OrderDto`, the mapping and the repository are still used by the other two features.

### Common problems

| Symptom | Cause |
| --- | --- |
| `500` from a moved endpoint (`AmbiguousMatchException`) | The old controller is still there |
| Field tests fail after the move | The response lost or renamed a property |
| Build errors after removing `Application` | A leftover `using`, `AddApplication()` or repository registration |
| Stretch: `no such column` when running the app | Delete `src/Shop.Api/shop.db`; the app doesn’t use migrations |

### Compare

In the reference solution, the ticket changes one file, `Orders/v1/Get/Endpoint.cs`, and breaks no tests. In Lab 1, the obvious change also touched one file and broke three tests. **The count of files changed isn’t the point.** The difference is what else depended on the file.

## Module 6: Benefits, trade-offs, and closing

- State the costs plainly. Don’t sell slices as free.
- Revisit the opening demo: adding the tracking number now means editing `Response.cs` and `Endpoint.cs` in one folder.
- Close by having each attendee name one feature they would slice first.
