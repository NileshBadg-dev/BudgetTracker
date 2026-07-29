# Coding Standards

## Language

C#

Latest stable .NET version.

---

## Naming

Classes

PascalCase

Methods

PascalCase

Properties

PascalCase

Variables

camelCase

Interfaces

Prefix with I

Example

IExpenseRepository

---

## Async

Use async/await.

Methods should end with Async.

Example

GetByIdAsync()

---

## Dependency Injection

Always use constructor injection.

Never use service locator.

---

## Exception Handling

Handle expected exceptions.

Log unexpected exceptions.

Never swallow exceptions.

---

## XML Documentation

Add XML comments for all public members.

---

## SOLID

Follow SOLID principles.

---

## DTO

Never expose Domain entities.

Use DTOs.

---

## Controllers

Keep controllers thin.

No business logic.

Return IActionResult.

---

## Validation

Use FluentValidation.

---

## Logging

Use Serilog.

---

## Repository

Use Repository Pattern.

Repository interfaces in Domain.

Repository implementations in Infrastructure.

---

## Nullable

Enable nullable reference types.

---

## Comments

Write self-explanatory code.

Avoid unnecessary comments.

---

## Formatting

Use file-scoped namespaces.

One class per file.

One public type per file.