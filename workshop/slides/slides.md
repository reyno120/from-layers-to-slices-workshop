---
marp: true
title: From Layers to Slices
paginate: true
---

<!-- _class: lead -->

# From Layers to Slices

Organizing applications by feature

> Coupling isn’t bad. What matters is where you put it.

---

## Has anyone had to do something like this?

> “Just add a tracking number to the order history response.”

<!-- Opening demo. Navigation path is in the facilitator guide. -->

---

## The path of one field

| | |
| --- | --- |
| Controller | `OrdersController` |
| DTO | `OrderDto` |
| Service interface and service | `IOrderHistoryService`, `OrderHistoryService` |
| Mapping | `OrderMappings` |
| Repository interface and repository | `IOrderRepository`, `OrderRepository` |
| Entity | `Order` |

<!-- Backup for the live demo. -->

---

## Today

- Where layers hurt
- **Lab 1:** make a change in a layered application
- Vertical slices and REPR
- Where coupling belongs
- **Lab 2:** refactor to slices
- Benefits, trade-offs and closing

---

## Layers and Clean Architecture

```text
N-layer:  Presentation → Business → Data access → Database

Clean:    Api → Application → Domain
                     ↑
               Infrastructure

          (dependencies point inward)
```

Separate concerns · Protect business rules · Allow testing

---

## Two different decisions

**Clean Architecture** governs dependency direction.

**Vertical slices** govern how code is grouped.

They can be combined.

---

## Where layers hurt

- No feature boundary
- Reuse by default
- Wide blast radius
- Scattered navigation
- Indirection without payoff

---

<!-- _class: lead -->

## Lab 1

> Customers shouldn’t see cancelled orders in their order history.

70 minutes

---

## Debrief

Who broke what?

Who avoided it, and what did that cost?

---

## The repository anti-pattern

A general-purpose repository used as an application query layer, centralizing unrelated reads behind shared methods.

**Not** “repositories are bad.”

---

## Two ways it grows

**Do-everything method:** flags and optional parameters (too many reasons to change)

**Method explosion:** `GetXWithY`, `GetXWithYAndZ`… (low cohesion, a wide interface)

---

## Which of your repositories protects a boundary, and which only forwards calls?

---

## High cohesion within a slice, low coupling between slices

A slice holds everything one request needs.

```text
Endpoints/Orders/v1/Get/
  Endpoint.cs    GetOrderHistoryEndpoint
  Response.cs    GetOrderHistoryResponse
```

---

## REPR

**Request** · **Endpoint** · **Response**

One operation, one MVC controller, one action.

No mediator required.

---

## Where does this code go?

| Code | Where |
| --- | --- |
| Business rules and invariants | Domain |
| Logging, auth, validation, errors | Cross-cutting |
| Queries, request and response shapes | The slice |
| Code that merely looks alike | Duplicate for now |

---

## DRY is about knowledge

Two identical DTOs can be fine.

Two copies of a refund rule are a bug waiting to happen.

---

<!-- _class: lead -->

## Lab 2

Refactor to slices. Ship the same ticket. Add `CancelOrder`.

90 minutes

---

## Payoffs

- CQRS: each slice is already a command or a query
- Smaller backlog items
- Parallel work, human or agent

---

## Costs

- Similar code may drift apart
- A shared rule can be missed
- Endpoints can swell into transaction scripts
- Consistency depends on team conventions
- Some apps gain little

---

## Adopting it

New features as slices. Migrate old ones when you next change them.

---

<!-- _class: lead -->

## Which feature would you slice first?
