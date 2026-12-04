---
name: add-migration
description: Create an EF Core migration for a Shop service after a model change.
argument-hint: "[service] [MigrationName]"
disable-model-invocation: true
---

# Add migration

Request: $ARGUMENTS

1. Explain to the user exactly which tables and columns will change. Wait for confirmation.
2. Create the migration:
   ```
   dotnet ef migrations add <Name> --project src/Services/<Service>/Shop.<Service>.Infrastructure --startup-project src/Services/<Service>/Shop.<Service>.Api
   ```
3. Read the generated migration (not the ModelSnapshot).
4. Check:
   - Down() correctly reverses Up().
   - A new required column on an existing table has a default value.
   - No accidental DropColumn / DropTable.
5. Never run `dotnet ef database update`. Give the command to the user instead.