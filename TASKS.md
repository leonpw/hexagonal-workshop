# Workshop tasks — Hexagonal Architecture in C#

Working order: do Task 1 first, together (10 min). Then pick 2–4 of the
coding tasks for your 2-hour slot; each is independent.

Every task below has **Goal**, **Do**, **Done when** (acceptance check),
and optional **Stretch**.

---

## Task 1 — Read the map (10 min, pair up, no code changes)

Trace one `POST /api/tasks` request through the solution. In your own words
answer, pointing at files:

1. Which project holds the *business rule* "a Done task can't be reassigned"?
2. Which project would you edit if we replaced the in-memory store with SQL Server?
3. Which project would you edit if we replaced the HTTP API with gRPC or a Blazor UI?
4. Where is the `ITaskRepository` implementation chosen? Why is *that* the only legal place?

**Done when:** each pair can name the four projects and say which dependency
arrows point which way without looking at the README.

---

## Task 2 — Rules stay in the domain (15 min)

The tests in `tests/TaskManager.Tests` exercise **only** the inbound port
(`ITaskManager`) — no mocks, no HTTP host.

**Do:** change a domain rule, e.g. allow a `Done` task to be re-assigned, or
make `Complete()` legal straight from `Todo`. Watch which tests go red.

**Then:** fix the *implementation* (not the tests) until green again.

**Done when:** you can state why the test suite survived your refactor, and
why a suite that asserts on `TaskItem.Start()` directly (instead of the port)
would have been more brittle — Cockburn/Cooper: *your test is another adapter*.

**Stretch:** write one new test through the port that pins the rule you
changed, then mutate a boundary (`!=` → `==` in `Start()`) and confirm the
suite catches it.

---

## Task 3 — Add a use case end-to-end (25 min)

**Do:** implement `ReopenTask(TaskId id)`: a `Done` task goes back to
`InProgress` (and can then be completed again).

Steps, in hexagon order:

1. `Domain`: add the rule (`Reopen()` on `TaskItem`, and whatever status transition it implies).
2. `Application/Ports`: extend `ITaskManager` with the new use case.
3. `Application`: implement it in `TaskManagerService`.
4. Adapters: expose it via `POST /api/tasks/{id}/reopen` in `TaskManager.Api` **and** a `reopen` command in `TaskManager.Cli`.
5. `Tests`: one port-level test for the happy path and one for the rule violation (reopening a `Todo` task).

**Done when:** `dotnet test` is green, the API endpoint works, and **the CLI
needed no HTTP knowledge**. Count the files you touched — if you edited
`Domain` from an adapter, you broke the arrow.

**Stretch:** the reopen rule needs a reason string ("why reopened?"). Where
does validation belong: domain, use case, or adapter? Defend your choice.

---

## Task 4 — Swap an outbound adapter (25 min)

**Do:** add `FileTaskRepository` (JSON on disk) in `TaskManager.Infrastructure`
implementing `ITaskRepository`, and a `--use-file` switch in the CLI
composition root.

Hard constraints:

- **Zero** edits in `TaskManager.Application` and `TaskManager.Domain`.
- The API keeps working with the in-memory store (composition root decides).

**Done when:** `dotnet test` green; `dotnet run --project src/TaskManager.Cli -- ...`
persists tasks between invocations; `git diff` shows no Application/Domain changes.

**Stretch:** make the repository port richer — add `Remove(TaskId)` and a
`ListAssignedTo(string person)` query — and see how the port shape leaks
into adapters when you get it wrong. (Cooper: ports tend to grow CQRS-shaped.)

---

## Task 5 — A second driving adapter (25 min)

**Do (pick one):**

a) Add `TaskManager.Worker`: a console app that reads lines from stdin
   (`add`, `start`, …) and drives the same `ITaskManager` port. No new
   application code allowed.

b) Fix the CLI state problem: today each `dotnet run … Cli` invocation starts
   a fresh in-memory store, so `add` and `list` don't meet. Make the CLI
   persist via `FileTaskRepository` *without* changing the port.

**Done when:** both the API and your new adapter run against the same
use cases; adding a *third* adapter costs you one file plus DI wiring,
nothing else.

**Stretch:** run the worker and the API side by side against the same file
repository. What breaks? (Concurrency — a great bridge to why ports are also
transaction boundaries, per the .NET Rocks interview.)

---

## Facilitator notes (2-hour running order)

| Time | Activity |
|------|----------|
| 0:00–0:15 | Talk: layers → coupling → ports & adapters; why "hexagonal" is really about *replaceability*. Show the diagram in README, open the solution, `dotnet test`. |
| 0:15–0:25 | Task 1 together. |
| 0:25–0:45 | Task 2 (rules + tests-as-adapters). |
| 0:45–1:25 | Task 3 or 4 in pairs (choose per audience: 3 = inbound growth, 4 = outbound swap). |
| 1:25–1:50 | Task 5 or a live "swap ASP.NET for gRPC in 10 minutes" demo. |
| 1:50–2:00 | Retro: which arrows did people accidentally cross? Where would Brighter's command dispatcher fit (ports → handlers → middleware)? |

Discussion prompts:

- Why is `ITaskManager` named after the *business*, not `ITaskCrudService`?
- Ian Cooper prefers "ports & adapters" over "hexagonal" — why does the name matter?
- Where do retries/timeouts/circuit-breakers live when the port is called from two adapters? (Answer sketch: a middleware pipeline around the handler — that is exactly what Paramore.Brighter provides.)
- Kent Beck's point via Cooper: test behaviour at the port, not implementation details, so refactoring doesn't break 20 tests.
