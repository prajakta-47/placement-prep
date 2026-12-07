# Local and hosted configuration

Configure sensitive values in the hosting environment, never in source control:

- `NVIDIA_API_KEY` supplies the server-side NVIDIA key. The application no longer falls back to an API key in `Web.config`.
- `SMTP_HOST`, `SMTP_PORT`, `SMTP_USERNAME`, `SMTP_PASSWORD`, `SMTP_FROM_EMAIL`, and `SMTP_ENABLE_SSL` configure email. `PasswordResetService` checks process environment variables first and the current Windows user's environment as its existing local IIS Express fallback.
- `PLACEMENTPREP_DB_CONNECTION_STRING` optionally overrides the configured database connection for hosted environments. When it is absent, development continues to use the integrated-security LocalDB connection in `Web.config`.

Set environment variables for the identity that runs the application. Restart Visual Studio/IIS Express or the application pool after changing environment variables so the process sees the updated values. Do not put real credentials in examples, logs, or local test files.
