# Rule: REST API principles

Always follow REST principles when writing or changing endpoints:

- URLs name resources with plural nouns (`api/orders/5`, `api/orders/5/items`), never verbs. The HTTP method states the action.
- Use the right method for each action. `GET` reads and has no side effects. `POST` creates. `PUT` replaces. `PATCH` partially updates. `DELETE` removes. `GET`, `PUT` and `DELETE` must be idempotent.
- Return the right status code:
  - `200 OK` with a body.
  - `201 Created` with a `Location` header, via `CreatedAtAction`.
  - `204 No Content` for a successful `PUT` or `DELETE` with no body.
  - `400 Bad Request` for invalid input.
  - `401` or `403` for authentication or permission failures.
  - `404 Not Found` for a missing resource.
  - `409 Conflict` for duplicates.
  - `500` only for unexpected errors.
- Return `ActionResult<T>` or `IActionResult`, never raw strings or `void`. Don't return 200 with an error inside the body.
- Requests and responses use DTOs, never EF entities. Never return sensitive fields such as passwords.
- The API is stateless: each request carries everything it needs.
- Keep the API consistent: the same naming, casing, error response shape and route style across controllers. For an id in the route, use `{id}`, and in a `PUT` the route id is the one that counts.
- Avoid action-style endpoints. If one is truly needed (for example login), make it a `POST` on a clearly named sub-resource.

Like the clean code rule, apply this to endpoints you add or modify. Point out existing violations instead of rewriting them unasked.
