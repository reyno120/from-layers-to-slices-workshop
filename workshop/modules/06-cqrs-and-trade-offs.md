# Modules 9 and 10: CQRS, trade-offs and adoption

**Time:** 45 minutes

## CQRS and other payoffs

### CQRS comes almost free

Command Query Responsibility Segregation means treating writes and reads differently. Each slice is already a command or a query:

- **Queries**, like order history, project straight to a response.
- **Commands**, like `CancelOrder`, go through the domain so the rules apply.

No second database is needed.

### Smaller backlog items

A change that stays inside one slice is easier to build, test and integrate in small batches.

### Parallel work, human or agent

Separate slices mean fewer collisions between people, or coding agents, working at the same time. Shared files can still conflict: the domain, migrations and startup registration.

## Costs

State these plainly:

- **Similar code may drift apart.** Duplication is a choice you need to keep revisiting.
- **A shared rule can be missed** if it never reaches the domain.
- **Handlers can swell into transaction scripts.** When a handler fills up with business decisions, move them into the domain.
- **Consistency depends on team conventions.** The structure won’t enforce them for you.
- **Some applications gain little.** Small CRUD apps, or systems with stable, heavily shared logic, may be fine as they are.

## Adopting it at work

1. Write **new** features as slices.
2. Migrate old features **when you next change them**.
3. Keep the old and new styles side by side. Delete layer code only when nothing uses it.
4. Consider architecture tests, with a library such as NetArchTest or ArchUnitNET, to stop slices referencing each other.

## Close

Go back to the opening demo: adding a tracking number to the order history response. How would that change look if the feature were organized as a slice?

In the Lab 2 solution, you’d add the property to `GetOrderHistoryResponse` and to the projection in `GetOrderHistoryEndpoint`. Both files are in one folder, and support lookup doesn’t change.

**Name one feature in your own codebase that you would slice first.** Why that one?

## Further reading

- Steve Smith, [“MVC Controllers are Dinosaurs: Embrace API Endpoints”](https://ardalis.com/mvc-controllers-are-dinosaurs-embrace-api-endpoints/)
- Jimmy Bogard, [“Vertical Slice Architecture”](https://www.jimmybogard.com/vertical-slice-architecture/)
