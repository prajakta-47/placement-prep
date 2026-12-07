# PlacementPrep implementation notes

## OOP examples in current application

- **Encapsulation:** `Helpers/AppUser.cs` keeps account data in one model; `Helpers/UserRepositoryDb.cs` owns validation and database access for account operations.
- **Abstraction:** `Models/DbHelper.cs` centralizes connection creation; repository methods expose application operations without leaking SQL to page handlers.
- **Inheritance:** Web Forms pages such as `Faculty/ApplicationDetails.aspx.cs` derive from `System.Web.UI.Page` and reuse its request, lifecycle, and control behavior.
- **Polymorphism:** Web Forms event handlers are registered against framework delegate types and invoked by the framework during postback processing.

## State management in use

- **Session:** `Helpers/AuthHelper.cs` stores the existing authenticated user and role; student dashboard/profile state is scoped to that session.
- **ViewState:** Web Forms controls preserve selected filters and page state across postbacks.
- **QueryString:** `Faculty/ApplicationDetails.aspx?id=...` identifies the application loaded by the page; handlers parse and validate it before repository access.
- **Cookies:** `Login.aspx.cs` and the existing auth helpers retain the project's current login cookie behavior.
- **Application/cache:** `Helpers/RateLimiter.cs` keeps process-local request buckets; this is suitable for a single worker only and is not a distributed limiter.

## Delegate and business event

`Helpers/ApplicationRepositoryDb.cs` declares and invokes `ApplicationStatusChanged` after the SQL update succeeds. `Faculty/ApplicationDetails.aspx.cs` subscribes during `Page_Load` and writes a status-change audit record through `AuditLogRepositoryDb`. The delegate is `EventHandler<ApplicationStatusChangedEventArgs>`; the event does not run when SQL reports that the application was not found.

## Repository

Configured Git remote: https://github.com/prajakta-47/placement-prep.git
