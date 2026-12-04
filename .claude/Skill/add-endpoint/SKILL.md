---
name: add-endpoint
description: Use when adding a new API endpoint, command, or query to any Shop service. Covers Application handler, validation, Minimal API mapping, and unit tests.
argument-hint: "[service] [feature description]"
---

# Add endpoint

Request: $ARGUMENTS

## 0. Before writing code
- Identify the service. If unclear, ask.
- Read the reference implementation:
  `src/Services/Orders/Shop.Orders.Application/Orders/CreateOrder/`
- In 2–3 sentences, tell the user which files you will create or change.

## 1. Domain (only if a new business rule is needed)
- Implement the rule as a method on the aggregate, not in the handler.

## 2. Application
Create a folder `<Feature>/` with:
- `<Feature>Command.cs` or `<Feature>Query.cs` — a record
- `<Feature>Validator.cs` — static, returns `Error?`
- `<Feature>Handler.cs` — primary constructor DI, returns `Result<T>`, takes `CancellationToken`
Register the handler in `DependencyInjection.cs`.

## 3. Api
- Add the endpoint to the existing `MapGroup` for the resource.
- Map `Result` failures to `TypedResults.Problem`.

## 4. Tests
- Success path.
- At least one validation failure.
- One test per new domain rule.

## 5. Verify
Build only the changed projects and run only the new tests. Do not report done until both pass.

## 6. Report
- Files created/changed
- Build and test result
- Any decision the user should know about, in one sentence