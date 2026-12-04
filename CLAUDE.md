# Shop

E-commerce platform. .NET 10, Clean Architecture per service, microservices.

## Service map
| Service  | Path                    | Owns                          |
|----------|-------------------------|-------------------------------|
| Orders   | src/Services/Orders     | Order lifecycle, cart checkout |
| Payments | src/Services/Payments   | Payment, refund               |
| Catalog  | src/Services/Catalog    | Products, pricing             |
| Shared   | src/BuildingBlocks      | Result, messaging, outbox     |

Services communicate ONLY through integration events. Never reference another service's project.

## Build & test (IMPORTANT)
- NEVER build or test the whole solution unless explicitly asked.
- Build only the affected project:
  `dotnet build <path-to-csproj> --no-restore -v q`
- Test only related tests:
  `dotnet test <test-csproj> --no-build --filter "FullyQualifiedName~<ClassName>"`

## Core rules
- Business logic lives in Domain. Never in Api or Infrastructure.
- Expected failures return Result<T>. Exceptions only for invariant violations.
- Every async method takes and forwards CancellationToken.
- Inject TimeProvider; never use DateTime.Now.
- New behavior requires a unit test.

## Working style
- For codebase-wide searches, use the Explore subagent.
- For changes touching more than one service, propose a plan first.
- Ask before adding a NuGet package or creating a migration.

<!-- Maintainers: keep this file under 100 lines. Service details go in each service's CLAUDE.md. -->