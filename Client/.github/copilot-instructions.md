# Copilot / AI Agent Instructions (client-app)

Purpose: Give immediate, actionable guidance for an AI coding agent working on the Angular client located in `project-client/client-app`.

Big picture
- Single-page Angular 21 app (client-app) that talks to a separate backend API at `https://localhost:7006/api`.
- Major areas: UI components in `src/app/componets/*` (note the project uses the misspelled `componets` folder), shared `models/` and `services/` for API interaction, and routing configured in `src/app/app.routes.ts`.
- Auth flow: `AuthService` obtains/stores a JWT in `localStorage` under key `token`; `auth.interceptor.ts` attaches `Authorization: Bearer <token>` to outgoing requests. The interceptor is wired in `src/app/app.config.ts` via `provideHttpClient(withInterceptors([authInterceptor]))`.

Key patterns & conventions
- DataService base class (`src/app/services/data-service.ts`) provides generic CRUD helpers. Concrete services extend it and must set `this.url` (see `GiftService` constructor) or use their own `apiUrl` constants.
- Services use both `inject(HttpClient)` and constructor injection; support both patterns when generating or patching code.
- API endpoints are often hard-coded to `https://localhost:7006/api/...` inside services — prefer reusing `DataService` patterns when adding new services.
- Route names sometimes use capitalization (e.g., `Register`) — follow existing names in `src/app/app.routes.ts` when adding routes.
- Token storage: `localStorage.getItem('token')` and `localStorage.setItem('token', token)` are the canonical usages.
- File types: components accompany `*.html` template and `*.scss` style files under `src/app/componets/<feature>/`.

Developer workflows
- Run the client from `project-client/client-app`:

```
cd project-client/client-app
npm install
ng serve
```

- Build and tests (from same folder): `ng build`, `ng test`, `ng e2e` (see `README.md` in `client-app`).
- Backend: the client expects the API on `https://localhost:7006`. When implementing or debugging features that call the API, ensure the backend is running and CORS and TLS are configured for localhost.

What to look for when changing code
- When adding a new service: extend `DataService<T>` where helpful and set `this.url = '<apiBase>/Resource'` in the constructor. Example: `src/app/services/gift-service.ts`.
- When adding authenticated requests: rely on the global `authInterceptor` — do not manually re-attach the token header elsewhere.
- When adding routes, update `src/app/app.routes.ts` and keep component imports consistent with the `componets` folder.
- Components should keep presentation in `.html`/`.scss` and logic in `.ts`; follow existing naming and class patterns (see `src/app/componets/login/login.ts`).

Examples (copyable)
- Use DataService to fetch all items:

```ts
// inside a concrete service that extends DataService<T>
getAllItems() { return this.getAll(); }
```

- Call the raffle run endpoint (example already in `data-service.ts`):

```ts
this.http.post<any>(`${this.baseUrl}/Raffles/run/${giftId}`, {});
```

Project-specific gotchas
- The components directory is named `componets` (typo) and is used across routing and imports — keep the same spelling.
- Comments and some identifiers contain Hebrew; assume bilingual context when guessing meaning.
- `app.config.ts` registers `provideHttpClient()` twice; avoid blindly changing app configuration unless fixing a clear bug.

Where to look first
- Routing and app bootstrap: `src/app/app.routes.ts`, `src/app/app.config.ts`, `src/app/app.ts`.
- Auth and HTTP: `src/app/auth.interceptor.ts`, `src/app/services/auth-service.ts`.
- Data patterns and examples: `src/app/services/data-service.ts`, `src/app/services/gift-service.ts`.
- Models: `src/app/models/*` (look at `base.model.ts`, `user.modle.ts`).

If unsure
- Run `ng serve` and reproduce the behavior; inspect network calls in browser devtools to confirm API shape and headers.
- Prefer minimal, local edits: follow service extension pattern and don't restructure folders.

Please review this draft and tell me if you want additional examples (component skeletons, unit-test patterns, or common refactors to centralize API base URL).
