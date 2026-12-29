# From Layers to Slices Workshop

A hands-on, one-day C# and .NET workshop about organizing applications by **feature** instead of by technical layer.

You’ll start with a layered application, make a change to it, and see what that change costs. Then you’ll refactor it into vertical slices and compare.

> Coupling isn’t bad. What matters is where you put it.

## Choose your path

| You are… | Start here |
| --- | --- |
| Attending a session, or learning on your own | [Participant guide](workshop/participant-guide.md) |
| Delivering the workshop | [Facilitator guide](workshop/facilitator-guide.md) (contains lab answers) |

## What you’ll learn

- How organizing by layer affects coupling and code navigation
- How to build a feature as a self-contained slice in ASP.NET Core
- What belongs in a slice, in the domain, or in shared infrastructure
- What code should and should not be shared
- How to move a layered application to slices one feature at a time
- When vertical slices are a poor fit

## Who it’s for

Developers who are comfortable with C#.

Familiarity with Clean Architecture and Domain-Driven Design will help you get more from the day, but neither is required. SOLID principles come up along the way and are also not required.

Complex domain modeling, advanced CQRS, materialized views and projections are out of scope.

## Agenda

1. Welcome and framing
2. [Module 1: Layered and Clean Architecture refresher](workshop/modules/01-layered-architecture.md)
3. [Module 2: Where layers hurt](workshop/modules/02-where-layers-hurt.md)
4. **[Lab 1:](workshop/labs/lab-1-layered-app/README.md)** Make a change in a layered application
5. [Module 3: Debrief and the repository pattern](workshop/modules/03-repository-anti-pattern.md)
6. [Module 4: Vertical slices and the REPR pattern](workshop/modules/04-vertical-slices.md)
7. [Module 5: Where coupling belongs](workshop/modules/05-where-coupling-belongs.md)
8. **[Lab 2:](workshop/labs/lab-2-vertical-slices/README.md)** Refactor to vertical slices
9. [Module 6: Benefits, trade-offs, and closing](workshop/modules/06-benefits-trade-offs-and-closing.md)

Take away: [Where does this code go?](workshop/takeaway.md)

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
git clone https://github.com/reyno120/from-layers-to-slices-workshop.git
```

Then, from the Lab 1 starting folder, run:

```bash
cd from-layers-to-slices-workshop/workshop/labs/lab-1-layered-app
dotnet build
dotnet test
```

You’re ready when the build succeeds and all 11 tests pass. If they don’t, contact your facilitator before the workshop day.

## How the labs work

- Work alone or in pairs.
- Run the tests before and after each change.
- If you fall behind, use the checkpoint for that step and keep going.
- Note how many files you touch and which tests fail. You’ll compare these between labs.

## Further reading

- Steve Smith (Ardalis), [“MVC Controllers are Dinosaurs: Embrace API Endpoints”](https://ardalis.com/mvc-controllers-are-dinosaurs-embrace-api-endpoints/)
- Jimmy Bogard, [“Vertical Slice Architecture”](https://www.jimmybogard.com/vertical-slice-architecture/)

## Facilitator

**Name:** Jacob Reynolds  
**Contact:** [LinkedIn](https://www.linkedin.com/in/jacob-reynolds-3179a217a) · [jacobmreynolds.com](https://www.jacobmreynolds.com)

## License

[MIT](LICENSE)
