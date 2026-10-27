# VoucherController

Base route: `/system-module/api/v2/Voucher`.

## GET `voucher-available`

Requires an authenticated session under the application's global authorization rules.
The user is taken from `ClaimTypes.NameIdentifier`, never from a request parameter.
A missing or blank user identifier returns `401` as before.

Returns an array of `VoucherAvailableVM` inside the standard
`{ success, error, data }` envelope. No eligible grants returns `data: []`.

## GET `{voucherId:int}`

Explicitly requires authentication (`[Authorize]`). Anonymous requests return `401`.

- **Admin/Maintainer:** may read any voucher whose status is not `Deleted`,
  preserving the management contract regardless of grants or validity dates.
- **Other authenticated users:** must have a nonblank `NameIdentifier` and an
  eligible grant for exactly that user and `voucherId`.
- Missing identifiers, missing grants, ineligible grants, missing vouchers and
  deleted vouchers all return the same localized `404` response for ordinary users.
  The request does not disclose whether an inaccessible voucher exists.

Successful detail responses still contain `VoucherVM` inside the standard envelope.
The path ID is `Voucher.Id` / `UserVoucher.VoucherId`, not a campaign identifier.
Query parameters such as `userId` cannot override the authenticated identity.

## Shared availability predicate

Both reads use `VoucherController.GetAvailableGrants` for ordinary-user visibility:

- Grant belongs to the authenticated user and the target voucher.
- Grant is unused, not revoked, and has no expiry or expires strictly after now.
- Voucher is `Active`, starts no later than now (or has no start), and ends strictly
  after now (or has no end).
- No `Reserved` usage for the same user/voucher has a null reservation deadline or
  a deadline strictly after now. Expired/released reservations and reservations
  belonging to other users do not block the grant.

One UTC timestamp is captured per action. The predicate remains an EF query;
availability is not checked by loading one voucher or usage record per grant.
The list eagerly loads vouchers, and detail projects its voucher in the same SQL read.
Existing quota/subtotal validation during checkout is unchanged; visibility is not
a promise that a voucher applies to every order.

All other voucher actions retain `AdminOrMaintainer` authorization.

## Isolated verification

`Tests/Presentation.SystemManagement.API.Tests/VoucherAuthorizationTests.cs` exercises
the HTTP pipeline with signed test JWTs, the response filter, real services and
repositories, and a fresh SQLite `:memory:` database per test. It does not start
the production `Program`, load application connection strings, run bootstrap
seeders, or connect to a shared database. SQL command counts guard against N+1.

```powershell
dotnet test Tests/Presentation.SystemManagement.API.Tests/Presentation.SystemManagement.API.Tests.csproj --configuration Release --filter FullyQualifiedName~VoucherAuthorizationTests
dotnet build Presentation.SystemManagement.API/Presentation.SystemManagement.API.csproj --configuration Release
```
