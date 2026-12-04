# PatientManagement

An ASP.NET Core Web API for managing patients at care facilities and tracking the meals delivered to them and eaten. It uses a layered architecture (Controller → Service → Repository → EF Core) on MySQL, with an xUnit + Moq test suite.

## Features

- **Facilities**: care facilities that patients belong to
- **Patients**: patient records, each assigned to a facility (validated on create and update)
- **Foods**: menu items with calorie counts
- **Meal deliveries**: a food portion delivered to a patient for a given meal
- **Meal consumption**: records that a delivered meal was eaten, and how many calories were consumed

## Tech stack

| Area | Technology |
|---|---|
| API | ASP.NET Core Web API (.NET 8) |
| Data | Entity Framework Core 8 with the Pomelo MySQL provider |
| Database | MySQL |
| Configuration | `.env` file loaded with DotNetEnv |
| API docs | Swagger / Swashbuckle (Development only) |
| Tests | xUnit, Moq (.NET 10) |

## Project structure

```
PatientManagement/
├── PatientManagement.slnx          # Solution file
├── PatientApi/                     # The Web API
│   ├── Controllers/                # HTTP endpoints
│   ├── Services/                   # Business logic and entity <-> DTO mapping
│   ├── Repositories/               # Data access via EF Core
│   ├── Entities/                   # EF Core database models
│   ├── Dtos/                       # Request and response shapes
│   ├── Data/                       # ApplicationDbContext
│   ├── Migrations/                 # EF Core migrations
│   ├── ErrorHandling/              # Global exception handler -> ProblemDetails
│   ├── Exceptions/                 # Custom exceptions (e.g. NotFoundException)
│   └── Program.cs                  # DI registration and middleware pipeline
└── tests/
    └── PatientApi.Tests/           # Unit tests (xUnit + Moq)
```

### Request flow

```
HTTP request → Controller → Service → Repository → EF Core → MySQL
```

- **Controllers** handle HTTP only and work with DTOs.
- **Services** hold business rules (e.g. "a patient's facility must exist") and map between entities and DTOs.
- **Repositories** handle data access only and work with entities.
- Services depend on repository interfaces, never on other services.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download): the test project targets .NET 10, and the `.slnx` solution format needs a recent SDK
- .NET 8 runtime, to run the API (it targets `net8.0`)
- A running MySQL server
- The EF Core CLI: `dotnet tool install --global dotnet-ef`

### 1. Configure the database connection

The connection string is built from environment variables. Create a `.env` file in the `PatientApi/` folder:

```env
DB_HOST=localhost
DB_PORT=3306
DB_NAME=patient_db
DB_USER=root
DB_PASSWORD=your_password
```

`.env` is git-ignored. **Never commit it.** The API won't start if `DB_HOST` or `DB_NAME` is missing.

### 2. Create the database

From the `PatientApi/` folder:

```bash
dotnet ef database update
```

This applies all migrations in `Migrations/` and creates the tables.

### 3. Run the API

```bash
cd PatientApi
dotnet run
```

The console prints the URL it's listening on. In Development, open `/swagger` at that address for interactive API docs.

## API endpoints

All routes are prefixed with `/api`.

### Patients: `/api/patients`

| Verb | Route | Description |
|---|---|---|
| GET | `/api/patients` | List all patients |
| GET | `/api/patients/{id}` | Get a patient |
| POST | `/api/patients` | Create a patient (facility must exist) |
| PUT | `/api/patients/{id}` | Update a patient (facility must exist) |
| DELETE | `/api/patients/{id}` | Delete a patient |

```json
POST /api/patients
{
  "firstName": "Jane",
  "lastName": "Doe",
  "dob": "1950-05-14",
  "facilityId": 1
}
```

### Facilities: `/api/facility`

| Verb | Route | Description |
|---|---|---|
| GET | `/api/facility` | List all facilities |
| GET | `/api/facility/{id}` | Get a facility |
| GET | `/api/facility/AllPatients/{id}` | List the patients at a facility |
| POST | `/api/facility` | Create a facility (`{ "name": "..." }`) |
| PUT | `/api/facility/{id}` | Update a facility |
| DELETE | `/api/facility/{id}` | Delete a facility |

### Foods: `/api/food`

| Verb | Route | Description |
|---|---|---|
| GET | `/api/food` | List all foods |
| GET | `/api/food/{id}` | Get a food |
| POST | `/api/food` | Create a food (`{ "name": "...", "calories": 250 }`) |
| PUT | `/api/food/{id}` | Update a food |
| DELETE | `/api/food/{id}` | Delete a food |

### Meal deliveries: `/api/mealdelivery`

| Verb | Route | Description |
|---|---|---|
| GET | `/api/mealdelivery` | List all deliveries |
| GET | `/api/mealdelivery/{id}` | Get a delivery |
| GET | `/api/mealdelivery/patient/{patientId}` | List a patient's deliveries |
| POST | `/api/mealdelivery` | Record a delivery |
| PUT | `/api/mealdelivery/{id}` | Update a delivery |
| DELETE | `/api/mealdelivery/{id}` | Delete a delivery |

```json
POST /api/mealdelivery
{
  "patientId": 1,
  "foodId": 2,
  "portionGiven": 1.0,
  "mealType": 1,
  "dateDelivered": "2026-11-30T12:00:00"
}
```

`mealType` is sent as a number: `0` Breakfast, `1` Lunch, `2` Dinner, `3` Snack, `4` Dessert. `portionGiven` must be greater than 0.

### Meal consumption: `/api/mealconsumption`

| Verb | Route | Description |
|---|---|---|
| GET | `/api/mealconsumption` | List all consumption records |
| GET | `/api/mealconsumption/{id}` | Get a consumption record |
| POST | `/api/mealconsumption/deliveries/{deliveredMealId}/eaten` | Mark a delivered meal as eaten |
| PUT | `/api/mealconsumption/{id}` | Correct a consumption record |

```json
POST /api/mealconsumption/deliveries/5/eaten
{
  "caloriesEaten": 400,
  "dateEaten": "2026-11-30T12:30:00"
}
```

A meal can only be marked as eaten once.

## Error handling

All exceptions go through `GlobalExceptionHandler` and are returned as [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457) JSON:

| Exception | Status |
|---|---|
| `NotFoundException` | 404 Not Found |
| `ArgumentException` | 400 Bad Request |
| `InvalidOperationException` | 409 Conflict (e.g. a meal already marked as eaten) |
| Anything else | 500 Internal Server Error (details hidden) |

## Testing

From the repository root:

```bash
dotnet test
```

The tests are unit tests for the service layer. Repositories are mocked with Moq, so **no database is needed** to run them.

| Area | Status |
|---|---|
| `PatientService` | ✅ Full coverage: get, get all, create, update, delete, facility validation |
| `FacilityService` | ⬜ Not yet covered |
| `FoodService` | ⬜ Not yet covered |
| `MealDeliveryService` | ⬜ Not yet covered |
| `MealConsumptionService` | ⬜ Not yet covered |

Conventions used in the test suite:
- Test names follow `Method_WhenCondition_ExpectedResult`.
- Tests use Arrange / Act / Assert.
- Each test checks one behavior. Use `[Theory]` when only the input data changes.
- Moq setups are explicit. Tests don't rely on Moq's default return values.

## Adding a new resource

1. Add the entity in `Entities/` and a `DbSet<T>` in `ApplicationDbContext`.
2. Add create, update and read DTOs in `Dtos/`.
3. Add `I{Name}Repository` and `{Name}Repository` in `Repositories/`.
4. Add `I{Name}Service` and `{Name}Service` in `Services/`.
5. Add `{Name}Controller` in `Controllers/`.
6. Register the repository and service in `Program.cs`.
7. Run `dotnet ef migrations add Add{Name}`, then `dotnet ef database update`.
8. Add service tests in `tests/PatientApi.Tests/Services/`.
