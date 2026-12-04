---
paths:
  - "src/Services/**/*.Infrastructure/**"
---

# EF Core rules
- Read queries: AsNoTracking() and Select() into a DTO. Never load full entities to read.
- Never call a query inside a loop. Load in one query with Where(... Contains ...).
- Raw SQL only with parameters (FromSql with interpolation, never FromSqlRaw with concatenation).
- One IEntityTypeConfiguration<T> per entity, in Persistence/Configurations.
- Money: HasPrecision(18, 2).
- Repositories only for aggregate roots.
- Never edit an existing migration. Create a new one.