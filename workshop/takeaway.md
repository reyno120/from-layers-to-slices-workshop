# Where does this code go?

> Coupling isn’t bad. What matters is where you put it.

| Code | Where it goes | Why |
| --- | --- | --- |
| Business rules and invariants | Domain | A rule change **should** apply everywhere |
| Logging, auth, validation pipeline, error handling | Cross-cutting infrastructure | We want the same behavior everywhere. |
| Queries, request and response shapes | The slice | They change for feature-specific reasons |
| Code that merely looks alike | Duplicate it for now | It may diverge |

## Before you extract shared code

- If one copy changes, must the others change too, **for the same reason**?
  - **Yes:** it’s shared knowledge. Extract it.
  - **No:** it only looks alike. Leave it.

## Before you add to a slice

- A slice holds everything **one request** needs.
- Slices don’t call each other’s endpoints. Move the rule to the domain, or use events.
- An endpoint full of business decisions is a sign to move them into the domain.
- One slice can be a ten-line query while another uses a rich domain model.

## Adopting it

- Write new features as slices.
- Old features: migrate them when you next change them.
- Delete layer code only when nothing uses it.
