# Budget Tracker - Architecture

## Overview

This project follows Clean Architecture with Domain-Driven Design (DDD).

Project Structure

BudgetTracker

src

    BudgetTracker.API

    BudgetTracker.Web

    BudgetTracker.Application

    BudgetTracker.Domain

    BudgetTracker.Infrastructure

tests

    BudgetTracker.Tests

---

## Layer Responsibilities

### Domain

Purpose

Contains core business rules.

Responsibilities

- Business Entities
- Value Objects
- Enums
- Domain Events
- Repository Interfaces
- Domain Exceptions

Rules

- No dependency on any project.
- No Entity Framework Core.
- No ASP.NET Core.
- No Infrastructure code.

---

### Application

Purpose

Contains application use cases.

Responsibilities

- Services
- DTOs
- Commands
- Queries
- Validators
- Mapping Profiles
- Interfaces for external services

Rules

- Depends only on Domain.
- Never access database directly.
- Never reference Infrastructure.

---

### Infrastructure

Purpose

Contains all external implementations.

Responsibilities

- Entity Framework Core
- DbContext
- Repository Implementations
- Dependency Injection
- SQL Server
- Email Service
- File Storage
- Logging
- Authentication Implementations

Rules

- Depends on Domain and Application.
- Implements interfaces declared in Domain/Application.
- Never contains business logic.

---

### API

Purpose

Expose REST APIs.

Responsibilities

- Controllers
- Middleware
- Authentication
- Authorization
- Swagger Configuration

Rules

- Controllers must be thin.
- No business logic.
- Call only Application services.

---

### MVC Web

Purpose

User Interface.

Responsibilities

- Razor Views
- ViewModels
- Client-side validation
- Calling Web APIs

---

## Dependency Flow

API
↓

Application
↓

Domain

Infrastructure implements Domain/Application interfaces.

---

## Dependency Rules

Allowed

API → Application

API → Infrastructure

Application → Domain

Infrastructure → Application

Infrastructure → Domain

Not Allowed

Domain → Application

Domain → Infrastructure

Application → Infrastructure

API → Domain (except when absolutely necessary)

---

## Repository Pattern

Repository interfaces belong to Domain.

Repository implementations belong to Infrastructure.

---

## Dependency Injection

Register services only in API.

Infrastructure exposes extension methods for service registration.

---

## Validation

Use FluentValidation.

---

## Logging

Use Serilog.

---

## Mapping

Use AutoMapper.

---

## Unit Testing

Use xUnit.

Mock repository interfaces.