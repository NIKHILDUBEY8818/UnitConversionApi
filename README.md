# Unit Conversion API

A lightweight RESTful API built with **ASP.NET Core 8** that converts numerical values between different units of measurement. Supports length, temperature, weight/mass, volume, speed, and area — with a design that makes adding new units or categories straightforward.

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run Locally

```bash
# 1. Clone the repository
git clone https://github.com/your-username/unit-conversion-api.git
cd unit-conversion-api

# 2. Restore dependencies
dotnet restore

# 3. Run the API
dotnet run --project src/UnitConversionApi
```

Once running, open your browser at:

```
http://localhost:5000/swagger
```

Swagger UI will load automatically and lets you try all endpoints interactively.

---

## API Endpoints

### `GET /api/convert`

Convert a value from one unit to another.

| Parameter | Type   | Required | Description                    |
|-----------|--------|----------|--------------------------------|
| `from`    | string | Yes      | Source unit (e.g. `meter`)     |
| `to`      | string | Yes      | Target unit (e.g. `foot`)      |
| `value`   | double | Yes      | Numerical value to convert     |

**Example request:**
```
GET /api/convert?from=meter&to=foot&value=10
```

**Example response:**
```json
{
  "from": "meter",
  "to": "foot",
  "category": "length",
  "inputValue": 10,
  "convertedValue": 32.8084
}
```

---

### `GET /api/units`

Returns all supported units. Optionally filter by category.

```
GET /api/units
GET /api/units?category=temperature
```

---

### `GET /api/categories`

Returns all available conversion categories.

```
GET /api/categories
```

**Response:**
```json
["area", "length", "speed", "temperature", "volume", "weight"]
```

---

## Supported Units

| Category    | Units                                                                 |
|-------------|-----------------------------------------------------------------------|
| Length      | meter, kilometer, centimeter, millimeter, mile, yard, foot, inch, nautical mile |
| Temperature | celsius, fahrenheit, kelvin                                           |
| Weight      | kilogram, gram, milligram, pound, ounce, ton, stone                  |
| Volume      | liter, milliliter, gallon, quart, pint, cup, fluid ounce, cubic meter |
| Speed       | meter per second, kilometer per hour, mile per hour, knot, foot per second |
| Area        | square meter, square kilometer, square foot, square inch, square mile, acre, hectare |

---

## Running Tests

```bash
dotnet test
```

The test suite includes both unit tests (service logic) and integration tests (full HTTP request/response cycle via `WebApplicationFactory`).

---

## Project Structure

```
UnitConversionApi/
├── src/
│   └── UnitConversionApi/
│       ├── Controllers/
│       │   └── ConversionController.cs     # API endpoints
│       ├── Services/
│       │   ├── IConversionService.cs       # Abstraction
│       │   └── ConversionService.cs        # Conversion logic
│       ├── Models/
│       │   ├── UnitDefinition.cs           # Unit metadata
│       │   ├── ConversionRequest.cs        # Input model
│       │   └── ConversionResult.cs         # Output model + error response
│       ├── Data/
│       │   └── UnitRegistry.cs             # All hardcoded unit definitions
│       ├── Program.cs
│       └── appsettings.json
├── tests/
│   └── UnitConversionApi.Tests/
│       ├── ConversionServiceTests.cs       # Unit tests
│       └── ConversionControllerIntegrationTests.cs
├── UnitConversionApi.sln
└── README.md
```

---

## Design Decisions & Trade-offs

### Base-unit conversion pattern
Each unit stores a single `ToBaseFactor` (and optional `ToBaseOffset` for temperature). Converting from A → B always goes A → base → B. This means adding a new unit is just one line in `UnitRegistry.cs` — no conditional logic needed anywhere else.

### Temperature offset handling
Unlike length or weight, temperature can't be converted with just multiplication (e.g., 0°C ≠ 0°F). I used a combined factor + offset formula (`baseValue = value * factor + offset`) which handles Celsius, Fahrenheit, and Kelvin correctly with a uniform formula — no special-casing in the service.

### Hardcoded unit registry
Units are hardcoded in `UnitRegistry.cs` as required. The class is intentionally isolated from the service so that swapping it for a database-backed implementation later only touches one file. The public API (`Find`, `All`, `GetByCategory`) stays the same.

### Interface-driven service
`IConversionService` is injected into the controller. This makes the controller unit-testable without spinning up the full app, and makes it easy for multiple developers to work on the service and controller independently.

### Cross-category validation
The API explicitly rejects conversions between different categories (e.g., meters to kilograms) with a descriptive 400 error. Silently returning wrong data would be worse than a clear error.

---

## Scaling to Hundreds of Units (Future)

The current `UnitRegistry` is a static in-memory list. When the system needs to support hundreds of units:

- Replace `UnitRegistry` with a database-backed repository (e.g., EF Core + PostgreSQL/SQL Server)
- Add an admin endpoint to create/update/delete units without redeployment
- Add caching (e.g., `IMemoryCache`) so the database isn't queried on every conversion
- Add a search/filter endpoint (`/api/units?search=kilo`) for discoverability

None of these changes require touching the controller or conversion logic.
