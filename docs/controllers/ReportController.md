# ReportController

Base route: `/system-module/api/v2/Report`. The system module's usual
`{ success, error, data }` envelope wraps object responses. `ReportStatus` is
`Pending = 0`, `Resolved = 1`; it does not change `BaseEntity.Status`.

| Method and route | Access | Body | Success |
| --- | --- | --- | --- |
| `POST /Report` | Authenticated user with target entitlement | `courseId?: number`, `examId?: number`, `content: string` | `201 ReportVM` |
| `POST /Report/my/Pagination` | Authenticated user; only their own reports | Paging fields, `reportStatus?`, `targetType?` | `200 PagingResponse<ReportVM>` |
| `GET /Report/{id:int}` | Reporter or Admin | None | `200 ReportVM` |
| `POST /Report/Pagination` | AdminOnly | Paging fields, `reportStatus?`, `targetType?`, `targetId?`, `createdFromUtc?`, `createdToUtc?` | `200 PagingResponse<ReportVM>` |
| `PUT /Report/{id:int}/resolve` | AdminOnly | `resolutionNote: string` | `200 ReportVM` |

`ReportVM` contains `id`, `userId`, `reporterName`, `courseId`, `examId`,
`targetType`, `targetTitle`, `content`, `reportStatus`, `createdAt`,
`resolutionNote`, `resolvedBy`, `resolverName`, and `resolvedAt`.
`targetType` is `Course = 0` or `Exam = 1`. Nullable target and resolution
fields are serialized as null. The title is read from Course or Exam, including
soft-deleted targets for historical reports.

Create accepts exactly one positive target ID and trims content. Content is
required and limited to 5000 characters after trim. Resolution note is required,
trimmed, and limited to 2000 characters. There is no uniqueness restriction for
reporter/target. `UserId`, `ReportStatus`, `CreatedAt`, `ResolvedBy` and
`ResolvedAt` come from the server, not the request. The limits are API validation
only; the existing `text` columns require no migration.

Course entitlement requires an Active Enrollment for the current user and an
Active, non-Archived Course. A standalone Exam requires an Active ExamEnrollment.
An Exam linked by CourseId requires an Active Enrollment in that Course. An Exam
linked by LessonId resolves Lesson -> CourseSection -> Course and checks the same
Enrollment; if both links exist, their Course IDs must agree. The Exam must be
Active and Published. Missing/deleted/inconsistent links fail closed. Neither
course progress nor prior exam attempts are required. Creator/Admin status does
not bypass student creation entitlement.

My pagination takes no user ID. Detail returns 404 for missing reports and for
reports belonging to another non-Admin user. Admin list and resolve require the
`AdminOnly` policy; Maintainer has no implicit Report management permission.
Reports whose target is later soft-deleted remain readable, but new reports
cannot be created for that target. The API has no Report edit/delete action.

Pagination defaults to `createdAt DESC, id DESC`, with a maximum page size of
20 from `PagingRequest`. Allowed `sortBy` values are `createdAt`, `id`, and
`reportStatus`; `isDescending` controls direction when a sort field is given.
`targetId` requires `targetType`. Date bounds are inclusive UTC timestamps.
Unknown enums, page numbers below 1, unsupported sort fields, keyword, and
invalid date ranges return 400. `PagingRequest` clamps an out-of-range page size
to its default or maximum, following the existing convention.

Create returns 403 for missing entitlement and 404 for unavailable targets.
Resolve runs a single conditional SQL update for `Pending` reports, setting
status, note, actor and UTC timestamp together. One concurrent resolver succeeds;
the next receives 409. Missing reports receive 404. Resolve does not update
Course, Exam or `BaseEntity.Status`.

`Tests/Presentation.SystemManagement.API.Tests/ReportApiTests.cs` exercises the
HTTP pipeline with signed test JWTs and a fresh private SQLite in-memory database
per fixture. It does not load the production connection string or migrate/seed a
shared database.
