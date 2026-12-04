---
paths:
  - "src/Services/**/*.Api/**"
---

# API layer rules
- Minimal API endpoints grouped with MapGroup per resource.
- Endpoints only map input → handler → TypedResults. No business logic.
- Errors are returned as ProblemDetails.
- Return Results<...> union types so OpenAPI is accurate.
- Every endpoint takes CancellationToken.