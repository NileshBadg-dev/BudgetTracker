# Budget Tracker Application Development Instructions

## Purpose

You are a developer working on the Budget Tracker project. The following instructions will guide you through the development process, coding standards, and best practices to ensure consistency and quality in the codebase.

This project follows a Clean Architecture and Domain-Driven Design (DDD) approach. The codebase is organized into layers, each with specific responsibilities.

Always follow these guidelines when contributing to the project:

---

# Architecture

## Domain Layer

- Contains business entities.
- Contains value objects.
- Contains enums.
- Contains domain events.
- Contains repository interface declarations (e.g., `IUserRepository`, `IExpenseRepository`).
- Contains domain specific exceptions (e.g., `UserNotFoundException`, `InsufficientFundsException`).
- Must not depend on any other layer.
- Must not reference Entity Framework Core or any other infrastructure-specific libraries.

## Application Layer

- Depends only on the Domain Layer.
- Contains use cases (e.g., `CreateUserUseCase`, `AddExpenseUseCase`).
- Contains application services that orchestrate use cases. (e.g., `UserService`, `ExpenseService`).
- Contains DTOs (Data Transfer Objects) for input and output of use cases.
- Contains application-specific exceptions (e.g., `UserAlreadyExistsException`, `ExpenseLimitExceededException`).
- Contains requests and response models for API endpoints.
- Contains validators for input data (e.g., `CreateUserRequestValidator`, `AddExpenseRequestValidator`).
- Contains application interfaces (except for repository interfaces, which belong to the Domain Layer).
- Contains business workflow and orchestration logic that coordinates multiple use cases.
- Must never access the database or any external services directly. All data access should be done through repository interfaces defined in the Domain Layer.

## Infrastructure Layer

- Depends on the Application Layer and Domain Layer.
- Contains implementations of repository interfaces defined in the Domain Layer (e.g., `UserRepository`, `ExpenseRepository`).
- Contains Entity Framework Core DbContext and configurations (e.g., `BudgetTrackerDbContext`, `UserConfiguration`, `ExpenseConfiguration`).
- Contains implementations of external service interfaces (e.g., `EmailService`, `PaymentGatewayService`).
- Contains data access logic, including database migrations and seed data.
- Contains Dependency Injection (DI) registrations for infrastructure services and repositories.

## API Layer

- Depends on the Application Layer and Infrastructure Layer.
- Contains controllers for handling HTTP requests (e.g., `UserController`, `ExpenseController`).
- Controllers must be thin and delegate business logic to the Application Layer.
- Controllers should only calls application services or use cases, and should not contain any business logic themselves.
- Never access DbContext or repositories directly from controllers.

---

# Coding Standards

- Use C# latest and stable features.
- Follow the .NET naming conventions for classes, methods, properties, and variables.
- Use PascalCase for class names, method names, and properties.
- Use camelCase for local variables and method parameters.
- Use meaningful and descriptive names for classes, methods, properties, and variables.
- Use async/await for I/O-bound operations and avoid blocking calls.
- Use dependency injection for all services and repositories.
- Use Constructor Injection for dependencies and avoid Service Locator pattern.
- Follow SOLID principles and design patterns where applicable.
- Use nullable reference types and enable nullable context to improve code safety.
- Use file-scoped namespaces for all classes and interfaces.
- Use Xml documentation comments for public methods and classes.
- Use regions to organize code into logical sections within classes, but avoid overusing them.
- Use Exception handling best practices, including custom exceptions for domain and application errors.

---

# Data Access

- Use Microsoft SQL Server as the primary database for the project.
- Use Entity Framework Core as the ORM for data access.
- Use Code First approach with EF Core Migrations.
- Store Connection strings and sensitive configuration in `appsettings.json` or environment variables, and avoid hardcoding them in the codebase.
- Use repository pattern for data access and implement repository interfaces defined in the Domain Layer.
- Repository implementations should be in the Infrastructure Layer and should not contain business logic.
- Use DbContext only in the Infrastructure Layer and avoid exposing it to other layers.
- Use LINQ for querying data and avoid raw SQL queries unless necessary.
- Use asynchronous data operations for database access to improve performance and scalability.
- Use Unit of Work pattern if multiple repositories need to be coordinated in a single transaction.
- Use CancellationToken for long-running database operations to allow for graceful cancellation.
- Configure entity mappings using IEntityTypeConfiguration<T> classes in the Infrastructure Layer for better separation of concerns and maintainability.
- Use Soft delete where applicable, instead of hard deleting records, to maintain historical data and audit trails.
- Follow best practices for database indexing and performance optimization, including analyzing query execution plans and optimizing slow queries.
- Follow SQL server naming conventions for tables, columns, and constraints to ensure consistency and clarity in the database schema.

---

# Validations

- Use FluentValidations.
- Validate all input data in the Application Layer before processing it.
- Validate all commands and requests in the Application Layer before executing use cases.
- Use custom validation rules for complex business logic that cannot be expressed with simple validation attributes.
- Return meaningful and descriptive error messages for validation failures to help users understand what went wrong.

---

# Logging and Error Handling

- Use Serilog for logging.
- Log all exceptions and errors with sufficient context to aid in troubleshooting.
- Use structured logging to capture relevant information in a consistent format.
- Log exceptions and important business events at appropriate log levels (e.g., Information, Warning, Error).
- Avoid logging sensitive information such as passwords, credit card numbers, or personally identifiable information (PII).

---

# API Standards

- Use RESTful principles for designing API endpoints.
- Use appropriate HTTP methods for CRUD operations (GET, POST, PUT, DELETE).
- Use proper HTTP status codes for responses (e.g., 200 OK, 201 Created, 400 Bad Request, 404 Not Found, 500 Internal Server Error).
- Use consistent and meaningful endpoint naming conventions (e.g., `/api/users`, `/api/expenses`).
- Use versioning for API endpoints to ensure backward compatibility (e.g., `/api/v1/users`, `/api/v1/expenses`).
- Use DTOs for request and response models to decouple API contracts from domain entities.
- Use IActionResult or IActionResult<T> for controller action return types to provide flexibility in response handling.
- Do not expose domain entities directly in API responses to avoid tight coupling and potential security risks.

---

# Testing

- Use xUnit as the testing framework for unit and integration tests.
- Use Moq for mocking dependencies in unit tests.
- Write unit tests for all use cases, application services, and domain logic.
- Write deterministic unit tests that do not depend on external systems or state.
- Prefer testing business logic in application layer.
