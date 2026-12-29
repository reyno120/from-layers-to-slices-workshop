# Module 6: Benefits, trade-offs, and closing

**Time:** 45 minutes

## Benefits for delivery and teams

### Patterns that fit slices 

CQRS (Command Query Responsibility Segregation) is one example. It treats writes and reads differently. In a slice, each feature is already either a command or a query:

- **Queries**, like order history, read data and return a response directly.
- **Commands**, like `CancelOrder`, go through the domain so the business rules apply.

Vertical slice architecture lets each feature evolve and be optimized independently.

It's surprising many other patterns also fit well with vertical slices.

### Smaller backlog items

Most of us learn early on to build and test often, after small changes. When a test fails after ten lines, you know where to look. After a thousand, you don't. The same idea applies when you ship features: build, integrate and test often, in small batches.

Vertical slices make that easier because a change inside one slice has a smaller blast radius. You can ship a focused change without waiting on work in other features, and if something breaks, there's less to search through.

Slices don't remove the shared parts, though. A change to the domain or a migration still reaches other slices, and those changes need the same care as before.

### Parallel work, human or agent

Separate slices mean fewer collisions between people, or coding agents, working at the same time. Shared files can still conflict: the domain, migrations and startup registration.

## Close

Go back to the opening demo: adding a tracking number to the order history response. How would that change look if the feature were organized as a slice?

In the Lab 2 solution, you’d add the property to `GetOrderHistoryResponse` and to the projection in `GetOrderHistoryEndpoint`. Both files are in one folder, and support lookup doesn’t change.

**Name one feature in your own codebase that you would slice first.** Why that one?

## Further reading

- Steve Smith, [“MVC Controllers are Dinosaurs: Embrace API Endpoints”](https://ardalis.com/mvc-controllers-are-dinosaurs-embrace-api-endpoints/)
- Jimmy Bogard, [“Vertical Slice Architecture”](https://www.jimmybogard.com/vertical-slice-architecture/)
