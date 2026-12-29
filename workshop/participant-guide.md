# Participant guide

Work through the workshop in this order, on your own or alongside a live session. Times are a guide.

## By the end you can

1. Explain the coupling and navigation costs of organizing by technical layer.
2. Build a feature as a self-contained slice in any application.
3. Decide what belongs in a slice, in the domain, or in shared infrastructure.
4. Recognize what code should be duplicated rather than shared to avoid coupling.
5. Refactor a layered application to slices one feature at a time.
6. Say when vertical slices are a poor fit.

Out of scope: complex domain modeling, advanced CQRS, materialized views and projections.

## Set up

Follow [Before the workshop](../README.md#before-the-workshop) and [Getting started](../README.md#getting-started). Run `dotnet` commands from inside a lab folder or one of its checkpoints.

If `dotnet test` complains about VSTest, you’re running it from outside `workshop/labs/`, where `global.json` selects the test runner. If your IDE’s test explorer doesn’t show the tests, update the IDE or use `dotnet test`.

## The path

| Step | Do this | Time |
| --- | --- | --- |
| 1 | [Start with a question](#start-with-a-question) | 10 min |
| 2 | Read [Layered and Clean Architecture refresher](modules/01-layered-architecture.md) | 15 min |
| 3 | Read [Where layers hurt](modules/02-where-layers-hurt.md) | 15 min |
| 4 | **[Lab 1: Make a change in a layered application](labs/lab-1-layered-app/README.md)** | 60 min |
| 5 | Read [Debrief and the repository anti-pattern](modules/03-repository-anti-pattern.md) (after Lab 1) | 10 min |
| 6 | Read [Vertical slices](modules/04-vertical-slices.md) | 25 min |
| 7 | Read [Where coupling belongs](modules/05-where-coupling-belongs.md) | 15 min |
| 8 | **[Lab 2: Refactor to vertical slices](labs/lab-2-vertical-slices/README.md)** | 90 min |
| 9 | Read [Benefits, trade-offs, and closing](modules/06-benefits-trade-offs-and-closing.md) | 15 min |
| 10 | Keep the [one-page takeaway](takeaway.md) | |

That’s about 4 hours of work. If you’re working alone, spread it over a few sittings; the end of each step is a good place to stop.

## Start with a question

> When you need to make a simple change to an endpoint or feature, has anyone had to do something like this?

Open the [Lab 1 starting code](labs/lab-1-layered-app/) and suppose you’ve been asked to **add a tracking number to the order history response**.

Don’t implement it. Starting at `OrdersController`, follow the change through the code and note every place you’d need to inspect or edit.

- Does this look familiar?
- Where would you look to find the full impact of the change?

Layered architecture solves real problems. The question for the rest of the workshop is what its navigation and coupling costs buy you, and where you might organize differently.
