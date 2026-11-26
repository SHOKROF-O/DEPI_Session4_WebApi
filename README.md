# Session 4 - Middlewares, Action Filters, CORS

Builds on Session 3 and adds:
- Middlewares: `ExceptionHandlingMiddleware` (returns ProblemDetails), `RequestTimingMiddleware`, `RequestIdHeaderMiddleware` (IMiddleware style, adds `X-Request-Id`)
- Filters: `ActionTimingFilter` (async), `ActionExecutionLoggingFilter` (sync, on the GetById actions), `ExceptionHandlingFilter`
- CORS policy that reads the allowed origins from `appsettings.json`

## Run
Just run the project (`LibrarySystem_Session4`).
