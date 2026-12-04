---
paths:
  - "src/Services/**/*.Domain/**"
---

# Domain layer rules
- No NuGet packages and no references to other layers.
- Properties have private setters. State changes only through methods.
- Collections are exposed as IReadOnlyCollection.
- Invariant violations throw DomainException.
- Each aggregate has a private parameterless constructor for EF Core.
- Use Guid.CreateVersion7() for new ids.