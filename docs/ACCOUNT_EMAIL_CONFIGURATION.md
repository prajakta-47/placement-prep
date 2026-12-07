# Account email delivery

The account verification and password reset flows read `SMTP_HOST`, `SMTP_PORT`, `SMTP_USERNAME`, `SMTP_PASSWORD`, `SMTP_FROM_EMAIL`, and `SMTP_ENABLE_SSL` from process environment variables, with a fallback to the current Windows user's environment variables for local IIS Express. They do not read SMTP credentials from `Web.config`. Do not commit SMTP secrets. The sender address must be authorized by the SMTP provider.

Run `Database/Migrations/002_AccountSecurityTokens.sql` against the active `PlacementPrepDB` LocalDB before enabling these flows. Tokens are random 256-bit values; only SHA-256 hashes are stored. Verification links expire after 24 hours; reset links expire after 30 minutes. Tokens are single-use. New accounts stay suspended until email verification succeeds. Forgot-password responses are generic and the request limiter is process-local (three per hashed email and IP per 15 minutes).

If SMTP is not configured or rejects the sender, delivery fails and the account remains pending. Never copy a token from the application or logs; this implementation does not expose raw tokens in the UI or logs.
