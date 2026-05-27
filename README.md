# Monthly Premium Calculator - .NET Coding Test

## Project Overview

This project is a coding-test solution for calculating monthly death premium based on member details, occupation rating, rating factor, age next birthday, and death sum insured.

The solution demonstrates:

- ASP.NET Core MVC UI
- ASP.NET Core Web API endpoints
- C# business logic
- Mock/stub repository
- Repository pattern
- Service layer pattern
- Interface-based design
- Error handling and logging
- Unit testing with xUnit
- Basic database design representation

## Technology Stack

- .NET 8
- C#
- ASP.NET Core MVC
- ASP.NET Core Web API
- HTML/CSS/JavaScript
- xUnit for unit testing

## User Story

As a Member, I want to choose various options on the screen so that I can view the calculated monthly premium.

## Input Fields

All fields are mandatory:

1. Name
2. Age Next Birthday
3. Date of Birth in MM/YYYY format
4. Usual Occupation
5. Death Sum Insured

## Occupation and Rating Mapping

| Occupation | Rating |
|---|---|
| Cleaner | Light Manual |
| Doctor | Professional |
| Author | White Collar |
| Farmer | Heavy Manual |
| Mechanic | Heavy Manual |
| Florist | Light Manual |
| Other | Heavy Manual |

## Rating Factors

| Rating | Factor |
|---|---:|
| Professional | 1.5 |
| White Collar | 2.25 |
| Light Manual | 11.50 |
| Heavy Manual | 31.75 |

## Premium Formula

```text
Death Premium = (Death Cover Amount * Occupation Rating Factor * Age) / 1000 * 12
```

## API Endpoints

### Get Occupations

```http
GET /api/occupations
```

Returns the mock occupation list with rating and factor.

### Calculate Premium

```http
POST /api/premium/calculate
```

Sample request:

```json
{
  "name": "Supriya",
  "ageNextBirthday": 40,
  "dateOfBirth": "05/1986",
  "occupation": "Doctor",
  "deathSumInsured": 100000
}
```

Sample response:

```json
{
  "name": "Supriya",
  "occupation": "Doctor",
  "rating": "Professional",
  "ratingFactor": 1.5,
  "monthlyPremium": 72000.00
}
```

## Project Structure

```text
PremiumCalculatorSolution
│
├── PremiumCalculator.Web
│   ├── Controllers
│   │   ├── PremiumController.cs
│   │   ├── PremiumApiController.cs
│   │   └── OccupationsApiController.cs
│   ├── Models
│   ├── Repositories
│   ├── Services
│   ├── ViewModels
│   ├── Views
│   └── wwwroot
│
└── PremiumCalculator.Tests
    ├── PremiumServiceTests.cs
    └── FakeOccupationRepository.cs
```

## Design Patterns Used

### Repository Pattern

`IOccupationRepository` hides the data source from the business logic. Currently it uses mocked occupation data, but later it can be replaced with database access without changing the service layer.

### Service Layer Pattern

`IPremiumService` and `PremiumService` contain the premium calculation business logic. This keeps controllers clean and improves testability.

### Dependency Injection

Interfaces are injected into controllers and services using ASP.NET Core built-in dependency injection.

## Error Handling

The API validates:

- Required fields
- Age greater than zero
- Death sum insured greater than zero
- Valid occupation
- Date of birth format using model validation

Business validation errors return HTTP 400. Unexpected errors return HTTP 500.

## Logging

Console logging is configured in `Program.cs`. API controllers log successful operations, validation failures, and unexpected errors.

## Unit Testing

Unit tests are written using xUnit. Tests cover:

- Correct premium calculation
- Invalid occupation handling
- Invalid sum insured handling

Run tests:


dotnet test


## Database Design Representation

No database implementation is required for this coding test, but the suggested database design is below.

### Members

| Column | Type |
|---|---|
| MemberId | int |
| Name | varchar |
| DateOfBirth | varchar |
| AgeNextBirthday | int |
| OccupationId | int |
| DeathSumInsured | decimal |

### Occupations

| Column | Type |
|---|---|
| OccupationId | int |
| OccupationName | varchar |
| RatingId | int |

### OccupationRatings

| Column | Type |
|---|---|
| RatingId | int |
| RatingName | varchar |
| Factor | decimal |

### PremiumCalculations

| Column | Type |
|---|---|
| CalculationId | int |
| MemberId | int |
| MonthlyPremium | decimal |
| CreatedDate | datetime |

## Assumptions and Clarifications

1. Occupation data is mocked/stubbed because the requirement says APIs can use mock or stub data.
2. No physical database is implemented because database scripts are not mandatory; only design representation is required.
3. Premium calculation is triggered when the occupation dropdown changes.
4. UI also recalculates when user changes input values after selecting occupation.
5. Date of birth is validated in MM/YYYY format.
6. The calculation uses Age Next Birthday directly as provided by the user.
7. Monthly premium is rounded to two decimal places.

## Suggested Git Commit Sequence

Use sequential commits like this:

```bash
git init
git add .
git commit -m "Initial solution structure"

git add .
git commit -m "Add MVC premium calculator UI"

git add .
git commit -m "Add mock occupation repository and service layer"

git add .
git commit -m "Add premium calculation API endpoints"

git add .
git commit -m "Add error handling and logging"

git add .
git commit -m "Add unit tests for premium calculation"

git add .
git commit -m "Update README with assumptions and database design"
```

## How to Run

1. Open `PremiumCalculatorSolution.sln` in Visual Studio 2022.
2. Set `PremiumCalculator.Web` as startup project.
3. Run the application.
4. Open the premium calculator page.
5. Enter all mandatory fields.
6. Select occupation to calculate the monthly premium.

