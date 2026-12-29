# Lab 1: Make a change in a layered application

**Time:** 60 minutes · **Work:** alone or in pairs

You’ve joined the team behind a small online store. A ticket just landed on your desk. Implement it, then find out what it cost.

## The application

A Clean Architecture Web API with a SQLite database:

```text
src/
  Shop.Api/             Controllers
  Shop.Application/     Services, interfaces, DTOs, mappings
  Shop.Domain/          Entities
  Shop.Infrastructure/  EF Core, repositories, seed data
tests/
  Shop.Api.Tests/       Integration tests against the HTTP API
```

It has three features:

| Feature | Who uses it | Request |
| --- | --- | --- |
| Order history | Customers | `GET /api/v1/customers/{customerId}/orders` |
| Order lookup | Support agents | `GET /api/v1/support/customers/{customerId}/orders` |
| Account statement | Customers | `GET /api/v1/customers/{customerId}/statement` |

The database is created and seeded when the app starts. Customer `1` has one order in each status: pending, shipped and cancelled.

## Step 1: Check your setup

From this folder:

```bash
dotnet build
dotnet test
```

All 11 tests should pass.

To try the API, run it and send the requests in [`src/Shop.Api/Shop.Api.http`](src/Shop.Api/Shop.Api.http):

```bash
dotnet run --project src/Shop.Api
```

It listens on `http://localhost:5080`.

## Step 2: Warm up (10 minutes)

Start at the order history controller and **list every file involved** in the order history `GET` request, from the HTTP call to the database and back. Include anything you’d have to open to understand it.

Keep the list. You’ll use it again in Lab 2.

## Step 3: Implement the ticket

> **Customers shouldn’t see cancelled orders in their order history.**

Make the change the way you’d make it at work. Check that order history now behaves as the ticket asks.

## Step 4: Run the tests again

```bash
dotnet test
```

For each failing test, explain:

- Which feature is it protecting?
- Why did your change affect it?
- Would you have noticed without the test?

If nothing failed, explain what you did to keep the other features safe, and what it cost.

## Step 5: Fix it

Get the ticket working **and** all the tests passing. Then record:

| Measure | Lab 1 |
| --- | --- |
| Files you opened to understand the change | |
| Files you changed | |
| Tests that failed along the way | |
| Features you had to retest | |

You’ll compare these with Lab 2.

## Stretch goal (optional)

> **The customer order history screen no longer needs `status`. Remove it from `OrderDto`.**

Make the change, run the tests and see who else is affected. Then find a way to give customers what they asked for without breaking anyone. The order history field test should be the only one you need to update.

## Fallen behind?

Each checkpoint is a complete, buildable copy of the code. Open the folder and run `dotnet test` there.

| Checkpoint | State |
| --- | --- |
| [`checkpoints/step-3`](checkpoints/step-3) | A first implementation of the ticket. **Some tests fail on purpose.** |
| [`checkpoints/step-5`](checkpoints/step-5) | Ticket done, all tests pass |
| [`checkpoints/stretch`](checkpoints/stretch) | One solution to the stretch goal |

Next: [Module 3, the repository anti-pattern](../../modules/03-repository-anti-pattern.md)
