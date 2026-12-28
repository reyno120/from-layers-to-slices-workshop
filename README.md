# From Layers to Slices Workshop

A hands-on, one-day C# and .NET workshop about organizing applications by **feature** instead of by technical layer.

You’ll start with a layered application, make a change to it, and see what that change costs. Then you’ll refactor it into vertical slices and compare.

> Coupling isn’t bad. What matters is where you put it.

## What you’ll learn

- How organizing by layer affects coupling and code navigation
- How to build a feature as a self-contained slice in ASP.NET Core
- What belongs in a slice, in the domain, or in shared infrastructure
- How to move a layered application to slices one feature at a time
- When vertical slices are a poor fit

## Who it’s for

Developers who are comfortable with C#.

Familiarity with Clean Architecture and Domain-Driven Design will help you get more from the day, but neither is required. SOLID principles come up along the way and are also not required.

Complex domain modeling, advanced CQRS, materialized views and projections are out of scope.

## Agenda

1. Welcome and framing
2. Layered and Clean Architecture refresher
3. Where layers hurt
4. **Lab 1:** Make a change in a layered application
5. Debrief and the repository pattern
6. Vertical slices and the REPR pattern
7. Where coupling belongs
8. **Lab 2:** Refactor to vertical slices
9. CQRS and other payoffs
10. Trade-offs, adoption and wrap-up

## Before the workshop

Please set up your machine **before** you arrive.

You’ll need:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Git
- An IDE: Visual Studio, JetBrains Rider or VS Code with C# Dev Kit

The labs use SQLite, so you don’t need a database server.

## Getting started

Clone the repository:

```bash
git clone <repository-url>
```

Then, from the Lab 1 starting folder, run:

```bash
dotnet build
dotnet test
```

You’re ready when the build succeeds and all tests pass. If they don’t, contact your facilitator before the workshop day.

## How the labs work

- Work alone or in pairs.
- Run the tests before and after each change.
- If you fall behind, use the checkpoint for that step and keep going.
- Note how many files you touch and which tests fail. You’ll compare these between labs.

## Further reading

- Steve Smith (Ardalis), “MVC Controllers are Dinosaurs: Embrace API Endpoints”
- Jimmy Bogard’s writing on Vertical Slice Architecture

## Facilitator

**Name:** _your name_
**Contact:** _email or profile link_

## License

_Add a license before sharing the repository publicly._
