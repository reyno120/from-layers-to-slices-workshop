# Module 3: Where layers hurt

**Time:** 20 minutes

Layered architecture organizes code by what it **is**: a controller, a service, a repository. Most work arrives organized by what it **does**: show order history, cancel an order. The friction comes from that mismatch.

## No feature boundary

Open the `Services` folder of a layered application. Which code belongs to which use case? Nothing says. The only way to find out is to follow the references.

## Reuse by default

A shared service, DTO or repository is easy to find and tempting to call. Each new caller quietly connects two features that may have nothing to do with each other. Nobody decides to couple them. It’s just the path of least resistance.

## Wide blast radius

Once features share code, a change in one layer can break endpoints nobody meant to touch. The compiler checks types, not intent, so the code can build cleanly and still be wrong.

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
