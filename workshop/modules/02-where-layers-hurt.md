# Module 2: Where layers hurt

**Time:** 15 minutes

Layered architecture organizes code by what it **is**: a controller, a service, a repository. Most work arrives organized by what it **does**: show order history, cancel an order. The friction comes from that mismatch.

## No feature boundary

Open the `Services` folder of a layered application. Which code belongs to which use case? Nothing says. The only way to find out is to follow the references.

## Reuse by default

A shared service, DTO or repository is easy to find and tempting to call. Each new caller quietly connects two features that may have nothing to do with each other. Nobody decides to couple them. It’s just the path of least resistance.

## Wide blast radius

Once features share code, a change in one layer can break endpoints nobody meant to touch. The compiler checks types, not intent, so the code can build cleanly and still be wrong.

Here's a typical layered application with three features: orders, customers and products. Nothing in the structure stops `OrderLogic` from calling `CustomerRepository`, so a change to `CustomerRepository` or `CustomerLogic` can break order features.

Often within software teams and applications this reuse isn't just allowed, it's encouraged, leading to a tangled mess like shown below.

```mermaid
flowchart TB
    subgraph row1["Presentation"]
        UI1["UI"]
        UI2["UI"]
        UI3["UI"]
        UI4["UI"]
    end
    subgraph row2["Application Logic"]
        OL["OrderLogic"]
        CL["CustomerLogic"]
        PL["ProductLogic"]
    end
    subgraph row3["Data Access"]
        OR["OrderRepository"]
        CR["CustomerRepository"]
        PR["ProductRepository"]
    end
    UI1 --- OL & CL & PL
    UI2 --- OL & CL & PL
    UI3 --- OL & CL & PL
    UI4 --- OL & CL & PL
    OL --- OR & CR & PR
    CL --- OR & CR & PR
    PL --- OR & CR & PR
```

If you need to make a small change to one of these components for a new feature request, can you be confident you didn't break something else? Automated tests can help catch this, but relying on them alone treats the symptom. The root problem is that the features are coupled.

## Reuse is dangerous

Reuse looks like good engineering. After all, the DRY principle (Do not Repeat Yourself) is one of the first things we learn as developers. Shared code means less duplication and one place to fix a bug. But every shared piece adds a link between features, and links are how a change spreads. Each caller takes on a dependency it may not know about, and nobody tracks who depends on what.

DRY is about knowledge, not about every line that looks alike. A core business rule should live in one place, such as an entity in a `Domain` project, so a change to it reaches every feature that depends on it. That's the point. Feature-specific code is different. How an endpoint fetches its data or orchestrates its steps should belong to that feature and change on its own schedule, so sharing it couples features that have no reason to change together. Cross-cutting concerns such as logging are a fair case for shared code. In general, coupling features is a bigger problem than duplicating code.

## Scattered navigation

A simple `GET` can span a controller, a service interface, a service, a DTO, a mapping, a repository interface, a repository and an entity, often across several projects. “Go to definition” stops at the interface, so you need a second jump to find what actually runs.

## Indirection without payoff

Interfaces are useful when they protect a boundary, allow testing or have several implementations. An interface with one implementation and none of those needs is only an extra hop.

## Activity

Pick a feature you changed recently.

1. How many files did you open?
2. How many did you change?
3. How did you know you hadn’t broken something else?

Next: [Lab 1](../labs/lab-1-layered-app/README.md)
