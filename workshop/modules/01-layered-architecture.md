# Module 2: Layered and Clean Architecture refresher

**Time:** 30 minutes

## Traditional N-layer

```text
Presentation  →  Business logic  →  Data access  →  Database
```

Each layer depends on the one below it. The presentation layer handles HTTP or UI, the business layer holds the rules, and the data access layer talks to the database.

## Clean Architecture

Clean Architecture (and its relatives, Onion and Hexagonal) turns the dependencies around so that they **point inward**:

```text
        Api ──────────────┐
         │                ▼
         │          Infrastructure
         ▼                │
    Application  ◄────────┘
         │
         ▼
       Domain
```

`Domain` depends on nothing. `Application` defines the interfaces it needs, and `Infrastructure` implements them. Business rules no longer depend on the database.

(`Api` references `Infrastructure` only to register its services at startup.)

## What both set out to do

- **Separate concerns:** HTTP, business rules and storage change for different reasons.
- **Protect business rules:** keep them away from frameworks and databases.
- **Allow testing:** swap the outside world for test doubles.

These are good goals. Nothing in this workshop argues against them.

## Trace one request

The sample solution in [Lab 1](../labs/lab-1-layered-app/README.md) uses Clean Architecture. A request travels like this:

```text
Endpoint  →  Service  →  Repository interface  →  Repository  →  Database
 (Api)     (Application)      (Application)       (Infrastructure)
```

Along the way the data changes shape: a database row becomes an entity, and the entity becomes a DTO.

## The key distinction

Two separate decisions are easy to confuse:

| Question | Who answers it |
| --- | --- |
| Which way do dependencies point? | Clean Architecture |
| How is code **grouped**? | Layers, or vertical slices |

Clean Architecture governs **dependency direction**. Vertical slices govern **how code is grouped**. You can combine them: keep a `Domain` project that depends on nothing, and organize the application code by feature.

What this workshop questions is **organizing by technical layer**: all the controllers in one place, all the services in another, all the repositories in a third.

## Activity

Think about a codebase you work in.

1. What are its top-level folders or projects called?
2. Do those names tell a newcomer what the application **does**, or what it’s **built from**?

Next: [Module 3, where layers hurt](02-where-layers-hurt.md)
