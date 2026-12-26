# Rule: clean code

Always follow clean code best practices when writing or changing code here:

- Use names that say what something is or does. No abbreviations like `ps` or `_mdc` in new code, and no misleading names like `userExists` for a mapped entity.
- Keep each method short and doing one thing, at one level of abstraction.
- Keep to the layer boundaries described in CLAUDE.md. Controllers handle HTTP, services hold business rules, repositories handle data access. Depend on interfaces and get them through DI, never with `new`.
- Don't duplicate logic. Pull shared code into one place.
- Handle errors explicitly and consistently. Don't throw where the caller expects `null`, and return the right HTTP status.
- Don't leave dead code, unused `using`s, commented-out code or empty stub actions in code you touch.
- Write comments only for *why*, not for *what*. Keep the reviewers' comments until their question is answered.
- Use async all the way down and keep formatting consistent.

Apply this to the code you write or modify. Don't refactor unrelated code unless asked, because each homework change is reviewed as a PR.
