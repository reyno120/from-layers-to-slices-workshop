# Module 7: Where coupling belongs

**Time:** 30 minutes

> Coupling isn’t bad. What matters is where you put it.

Slices don’t remove coupling. They ask you to choose it on purpose.

## Where does this code go?

| Code | Where it goes | Why |
| --- | --- | --- |
| Business rules and invariants | Domain | A rule change **should** apply everywhere |
| Logging, auth, validation pipeline, error handling | Cross-cutting infrastructure | Consistency is the goal |
| Queries, request and response shapes | The slice | They change for feature-specific reasons |
| Code that merely looks alike | Duplicate it for now | It may diverge |

A printable version is in the [one-page takeaway](../takeaway.md).

## DRY is about knowledge, not text

DRY is about duplicated **knowledge**, not similar-looking text.

- Two identical response records can be fine. History and support lookup may look the same today and differ tomorrow.
- Two copies of a refund rule are a bug waiting to happen.

Ask: **if one copy changes, must the other change too, for the same reason?** If yes, extract it. If no, leave them apart.

## A rule in the domain

In [Lab 2](../labs/lab-2-vertical-slices/README.md), shipped orders can’t be cancelled. Any feature that cancels an order must obey that, so it belongs on the entity:

```csharp
public bool TryCancel(DateTime cancelledOn)
{
    if (Status != OrderStatus.Pending)
    {
        return false;
    }

    Status = OrderStatus.Cancelled;
    CancelledOn = cancelledOn;
    return true;
}
```

The endpoint decides how to report the outcome over HTTP (`409 Conflict`). The entity decides what is allowed.

The refund calculation currently lives in the statement slice, because only the statement needs it. The day a second feature needs to know what gets refunded, move that rule into the domain.

## Slices don’t call each other

A slice shouldn’t call another slice’s handler. That rebuilds the shared-service problem in a new shape. Instead:

- move the shared rule into the domain, or
- communicate through events.

## Activity

Where would you put each of these?

1. “Orders over $500 need approval before shipping.”
2. A correlation ID added to every log entry.
3. The column list for a CSV export of a customer’s orders.
4. Two validators that both require a non-empty email.

Next: [Lab 2](../labs/lab-2-vertical-slices/README.md)
