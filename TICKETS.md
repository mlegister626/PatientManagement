# PatientManagement — Tickets

**North star:** a meal-tracking API that holds up in a technical interview (tested, secure, consistent errors) plus one clickable nurse screen that shows it off.

Sizes: **S** ≈ under 1 hr · **M** ≈ one evening · **L** ≈ a weekend. Each ticket = one branch + one PR named after the ticket key.
Status: `[ ]` todo · `[~]` in progress · `[x]` done

---

## EPIC PM-E0 — Repo hygiene

Goal: someone who clones the repo sees a clean, professional history.

- [x] **PM-201 · Clean up `.gitignore`** (S)
      The first line of the root `.gitignore` is the literal text `PatientApi/.gitignore`, so git ignores a file that doesn't exist. Remove it, and add backup/archive patterns (`*.zip`, `*.bak`).
  - Done when: `git status` is clean, and `git ls-files` shows no archives, no `.env`, and no bin/obj.
- [x] **PM-202 · Finish and merge the `docs/readme` branch** (S)
      You have an uncommitted README change on `docs/readme`. Finish it or park it before you start new work. (The full README rewrite is PM-251.)

## EPIC PM-E1 — Test suite (the biggest portfolio gap)

Goal: `dotnet test` covers every business rule, and the known bugs are proven by failing tests before they're fixed.

- [x] **PM-1xx · PatientService unit tests** (done; see the review notes)
- [x] **PM-210 · PatientService test cleanup from review** (S)
  - Make the facility test use a _different_ `FacilityId` in the DTO than on the existing patient, and verify `ExistsAsync` was called with the DTO's id.
  - Make the "passes DTO values" test change _every_ field, not just FirstName.
  - Replace reliance on Moq's default null with explicit setups (GetById-missing and Update-missing tests).
  - Remove the dead `AddAsync` setup in the invalid-facility Create test, and the unused `using`s.
  - Optional: a small test-data helper so `new Patient { ... }` isn't copy-pasted 6 times.
  - Done when: each test fails if you break exactly the thing it names (try it: mutate the service, watch it go red).
- [x] **PM-211 · Decide the test database strategy** (S, a decision rather than code)
      EF InMemory vs SQLite in-memory vs Testcontainers. Record the choice in the decision log.
  - Key fact: EF InMemory ignores unique indexes and foreign keys, so it can't reproduce PM-221.
- [x] **PM-212 · FacilityService unit tests** (M)
- [ ] **PM-213 · FoodService unit tests**: include calorie boundary cases (0, negative, max, max+1) (M)
- [ ] **PM-214 · MealDeliveryService unit tests**: date rules, including the evening/UTC edge case (expect red until PM-224) (M)
- [ ] **PM-215 · MealConsumptionService unit tests**: MarkEaten happy path, already eaten, delivery not found, correction flow (M)
- [ ] **PM-216 · Integration test harness** (L)
      `WebApplicationFactory<Program>`, swap the DB per PM-211, and a way to reset or seed data between tests. You may need `public partial class Program {}` so the test project can see `Program`.
  - Done when: one smoke test does `GET /api/patients` → 200 against the test DB.
- [ ] **PM-217 · Integration tests: delivery → mark eaten → read back** (M)
      Assert status codes _and_ the response shape.
- [ ] **PM-218 · Failing integration tests for known bugs** (S)
      A double mark-eaten should return 409. Today it returns 500, so the test is red until PM-221.

## EPIC PM-E2 — Consistency & correctness

Goal: every error has the right status code, and business rules live in services, not controllers.

- [x] **PM-106 · Facility check on patient Update** (done in the service)
- [ ] **PM-220 · Move existence checks out of controllers** (M)
  - `PatientsController.Create` still calls `_facilityService.GetByIdAsync` even though the service now checks. Remove it, along with the injected `IFacilityService` if nothing else uses it.
  - Do the same for the MealDelivery patient/food checks: move them into `MealDeliveryServices`.
  - Done when: controllers only translate HTTP to and from service calls.
- [ ] **PM-221 · Duplicate mark-eaten → 409 Conflict** (M)
      Catch _only_ the unique-constraint violation (inspect the inner provider exception or error number), map it to a custom exception, and have the global handler return 409.
  - Done when: PM-218 is green, and other DB errors still return 500.
- [ ] **PM-222 · `GetAllPatientsAsync`: empty → 200 `[]`** (S)
      Delete the null branch and the test `GetAllPatientsAsync_WhenRepositoryReturnsNull_ThrowsNotFoundException` (it tests a state EF can't produce).
- [ ] **PM-223 · Remove redundant `ModelState.IsValid` checks** (S)
- [ ] **PM-224 · Fix the local vs UTC "future date" check** (M)
      Decide what "today" means (the server's UTC? the facility's time zone? `DateOnly`?). Record it in the decision log. Consider injecting `TimeProvider` so tests can control the current time.
- [ ] **PM-225 · Update returns 204 even when nothing was updated** (S)
      `PatientsController.Update` ignores the `bool` from the service. Decide what `false` means and return the right status for it. Do the same audit on the other controllers.
- [ ] **PM-226 · Soft delete patients** (L)
      Add an `IsActive`/`DeletedAt` column, a migration, and a global query filter, so meal history survives.
  - Decide: does `GET /patients/{id}` on a soft-deleted patient return 404? Can an admin see inactive patients?
- [ ] **PM-227 · Consistent ProblemDetails for 400/404/409/500** (M)

## EPIC PM-E3 — Authentication & authorization

Goal: no anonymous access, and each role can do only its job.

- [ ] **PM-230 · Decide the auth approach** (S, a decision): ASP.NET Core Identity vs a simple Users table with hashed passwords.
- [ ] **PM-231 · JWT bearer authentication** (M). The signing key comes from user-secrets or an env var, never `appsettings.json`.
- [ ] **PM-232 · Login endpoint that issues tokens** (M)
- [ ] **PM-233 · Roles & policies** (M): DietaryStaff (deliveries), Nurse (mark eaten/correct), Admin (patients, facilities, food). Add a fallback policy so new endpoints are locked by default.
- [ ] **PM-234 · Auth integration tests** (M): 401 with no token, 403 with the wrong role, 2xx with the right role, for at least one endpoint per role.
- [ ] **PM-235 · Swagger "Authorize" button** (S)

## EPIC PM-E4 — Nurse screen (TypeScript front end)

Goal: a recruiter can click through a real workflow in under a minute.

- [ ] **PM-240 · `GET /api/patients/{id}/meals?date=`** (M), with unit and integration tests.
- [ ] **PM-241 · CORS policy** (S): a named policy, and only the front end's origin is allowed.
- [ ] **PM-242 · Scaffold the front end** (S): choose a framework (React/Angular/plain TS + Vite), and record the choice.
- [ ] **PM-243 · Login page + token handling** (M)
- [ ] **PM-244 · Patient meals-today view** (M): a list of the day's meals plus a calorie total.
- [ ] **PM-245 · "Mark eaten" button** (M): handle 409 with an "already marked" message, and 401 by sending the user back to login.

## EPIC PM-E5 — Polish & presentation

Goal: the repo explains itself.

- [ ] **PM-250 · GitHub Actions CI**: build + test on every PR, plus a badge (S)
- [ ] **PM-251 · README rewrite**: setup, every resource, roles, how to run the tests, an architecture diagram (M)
- [ ] **PM-252 · Interview notes**: one paragraph per decision in the log (S)

---

## Decision log

One entry per decision, newest at the bottom. Each one is a talking point for interviews (PM-252).

### PM-211 · Test database: Testcontainers (MySQL)

_2026-12-06_

**Decision:** Integration tests run against a real MySQL database in a Testcontainers container.

**Why:** It's the same SQL engine I use in production, so key rules (unique indexes, foreign keys) are enforced and I get real MySQL errors instead of EF errors.

**Alternatives considered:**

- **EF InMemory:** ignores constraints, so it can't reproduce PM-221.
- **Other engines (SQLite, SQL Server):** wouldn't give me the exact errors my MySQL database does.

<!-- Template for the next decision:
### PM-XXX · Short title
_YYYY-MM-DD_

**Decision:**

**Why:**

**Alternatives considered:**
-
-->
