# AI RAG schema — model and migration

SystemManagement owns the five PostgreSQL AI tables through `ApplicationDbContext`.
Migrations: `20261019113526_AddAiRagSchema` and `20261026041828_AddAiChatHistory`; predecessor:
`20261010092709_AddApplicationUserDescription`.

## Data model

- `AiCourseIndex` / `ai.course_indexes`: composite `(course_id,generation_id)` key, source fingerprint,
  embedding model/digest/dimension and normalization/chunking/prefix versions. At most one active
  generation per course; active requires `ready`.
- `AiChunk` / `ai.chunks`: UUID key, composite generation FK, typed source identity, source titles,
  content/hash and required `vector(768)`. Unique course/generation/type/source/chunk position.
- `AiReindexJob` / `ai.reindex_jobs`: UUID key, composite generation FK, constrained status/counters,
  UTC timestamps and sanitized error code. At most one queued/running job per course.
- `AiChatSession` / `ai.chat_sessions`: one durable session for each `(user_id, course_id)` pair.
- `AiChatHistory` / `ai.chat_history`: question/answer pairs, answer basis and citation metadata.
  AIModule keeps at most five rows per session and removes the oldest row after a successful append.

Statuses are stored as lowercase strings, source types as snake_case. UUIDs are assigned by callers.
All times are UTC. Callers explicitly update `updated_at` when an index changes. These operational
entities do not inherit the business BaseEntity. Index/job entities contain no learner/chat data.
Generation deletion cascades only to its AI chunks/jobs. Source IDs deliberately have no business
FK; the ingestion/freshness layer owns source validation and removal.

EF Core 8 uses `Pgvector.EntityFrameworkCore` 0.2.2 and `UseVector()`. PostgreSQL is authoritative;
SQLite/InMemory business tests ignore the five PostgreSQL-only entities. Other modules do not need
copies of these models. Python will use the same schema directly.

## Scaffold and scripts

Run from SystemManagementModule. The existing global dotnet-ef 10.0.9 successfully delegates to
this project's EF Design 8.0.14; no additional tool installation was necessary.

```bash
dotnet ef migrations has-pending-model-changes --project Presentation.Context --startup-project Presentation.SystemManagement.API --context ApplicationDbContext
dotnet ef migrations script AddApplicationUserDescription AddAiChatHistory --idempotent --project Presentation.Context --startup-project Presentation.SystemManagement.API --context ApplicationDbContext --output docs/ai-rag-up.sql
dotnet ef migrations script AddAiChatHistory AddApplicationUserDescription --project Presentation.Context --startup-project Presentation.SystemManagement.API --context ApplicationDbContext --output docs/ai-rag-down.sql
```

The design-time factory reads `ConnectionStrings:DbConnection` directly from
`Presentation.SystemManagement.API/appsettings.json`, without starting API seeders/jobs.
Run EF commands from SystemManagementModule or Presentation.SystemManagement.API; no environment
variable export is required. Design-time commands read only the base appsettings.json, without
environment-specific files or environment-variable overrides. Missing files or an empty connection
string produce an explicit error. APIs/Python do not apply migrations at startup.

After reviewing pending migrations and taking a backup, apply the RAG migration from
SystemManagementModule:

```bash
dotnet ef database update 20261026041828_AddAiChatHistory --project Presentation.Context --startup-project Presentation.SystemManagement.API --context ApplicationDbContext
```

This command applies all pending migrations through the specified target. Check the current history
first; targeting an older migration on a newer database would roll back later migrations.

## Deployment boundary

Model, migration and generated scripts are prepared and tested. They have NOT been applied to the
shared EDUMY DB. Review migration history and pending migrations on the intended database, take a
backup and then run the reviewed SQL with the migration owner. The runtime AI user cannot migrate.
The extension must be available on the server. Up creates vector only if missing. Down drops only
these five tables and the migration-history entry; it preserves vector and the empty ai schema.
Rolling back drops AI index/job data, which must be rebuilt later.

After schema deployment, run `ai-runtime-role.sql` explicitly as the migration owner. It grants
SELECT on the four source tables and CRUD on exactly five AI tables, with no schema CREATE,
TRUNCATE or ownership. It refuses excessive existing privileges rather than changing PUBLIC grants.
Use `psql`'s interactive `\password edumy_ai_runtime` to provision the password separately; never put
passwords in migration/SQL/CLI history. The script is independent of migration history.

## Verification performed

- Baseline: 104 service tests + 94 API tests passed; no pending model changes.
- With AI: 139 service tests passed; the API project builds successfully.
- PostgreSQL 16.15 / pgvector 0.8.7 isolated fixture: full baseline migrations, new idempotent SQL,
  vector roundtrip, composite FK, status/dimension/unique constraints, runtime role and forbidden
  operations, real Python DB readiness, rollback preserving vector, then reapply.
- No live EDUMY data/configuration was modified. Fixture reports live in AIModule/artifacts/phase2.

Migration presence is not RAG quality acceptance. The phase-1 model-output gate and end-to-end
CourseManagement/web integration are tracked separately.
