# Hexagonal Architecture Workshop — TaskManager

A 2-hour hands-on workshop for .NET/C# developers, built around the
**Ports & Adapters (Hexagonal) Architecture** of Alistair Cockburn, as
taught and demonstrated by **Ian Cooper** (Paramore.Brighter, the
`Hexagonal Architectures` and `Clean Architecture` decks in his
[Presentations repo](https://github.com/iancooper/Presentations), and the
.NET Rocks interview *"Hexagonal Architectures in .NET"*).

The sample app is a small **Task Manager** — deliberately tiny so that
during 2 hours participants can *move code across boundaries* instead of
reading it.

## The hexagon in this repo

```
            driving adapters (in)                 driven adapters (out)
 ┌────────────────────────────┐          ┌────────────────────────────┐
 │  TaskManager.Api  (HTTP)   │          │ InMemoryTaskRepository     │
 │  TaskManager.Cli  (console)│          │  (swap for SQL later)      │
 │  TaskManager.Tests (xUnit) │          │                            │
 └─────────────┬──────────────┘          └─────────────▲──────────────┘
               │ calls                                  │ implements
               ▼                                        │
 ┌──────────────────────────────────────────────────────┴──────────────┐
 │                     TaskManager.Application                        │
 │   Ports:  ITaskManager (inbound),  ITaskRepository (outbound)      │
 │   Use cases: TaskManagerService — orchestration, no rules, no tech │
 └──────────────────────────────┬──────────────────────────────────────┘
                                │ references
                                ▼
 ┌─────────────────────────────────────────────────────────────────────┐
 │                        TaskManager.Domain                          │
 │   TaskItem + rules · TaskId · TaskStatus · no dependencies at all  │
 └─────────────────────────────────────────────────────────────────────┘
```

Dependency rules (enforced by the `.csproj` graph — check it in the workshop):

- `Domain` references **nothing**.
- `Application` references `Domain` only. Ports and use cases live here.
- `Infrastructure`, `Api`, `Cli`, `Tests` are adapters: they reference
  `Application` (to implement/consume the ports) and are wired together in a
  composition root (`Program.cs` in `Api` / `Cli`).

## Run it

```bash
dotnet build HexagonalWorkshop.slnx
dotnet test  tests/TaskManager.Tests

# HTTP adapter
dotnet run --project src/TaskManager.Api
# → OpenAPI UI at the printed /openapi URL; try POST /api/tasks

# Second adapter over the same ports — note there is no HTTP anywhere:
dotnet run --project src/TaskManager.Cli -- add "Buy milk"
dotnet run --project src/TaskManager.Cli -- list
```

> The CLI keeps its own in-memory store per process, so `add` and `list`
> in separate invocations won't share state — that is a deliberate
> conversation starter: *where does state belong?* (see Task 5b.)

## The tasks (see `TASKS.md`)

1. **Read the map** — trace one request through all four projects.
2. **Break a rule in the domain** — tests must still pass untouched.
3. **Add a use case** — `ReopenTask` end-to-end through the port.
4. **Swap an adapter** — file-backed repository; zero changes in Application.
5. **Add a second driving adapter** — a worker/console batch, or split the CLI store.

Each task states its acceptance test and a "stretch" variant.

## Credits / further reading

- Alistair Cockburn — *Hexagonal Architecture* (2005), the original article.
- Ian Cooper — [github.com/iancooper/Presentations](https://github.com/iancooper/Presentations): `Hexagonal Architectures.pptx`, `Architectural Styles.pptx`, `Clean Architecture*.pptx`.
- Ian Cooper — .NET Rocks! episode *"Hexagonal Architectures in .NET with Ian Cooper"* (NDC London).
- Paramore.Brighter — [github.com/BrighterCommand/Brighter](https://github.com/BrighterCommand/Brighter): a command dispatcher that implements the port layer for real applications (this workshop deliberately uses **no framework**, so every arrow is visible).
