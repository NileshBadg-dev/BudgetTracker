# Database Design

Database

Microsoft SQL Server

ORM

Entity Framework Core

Approach

Code First

---

## Tables

Users

Categories

Income

Expense

RefreshTokens

---

## Relationships

User

↓

Income

User

↓

Expense

Category

↓

Expense

User

↓

RefreshToken

---

## Naming

Primary Key

Id

Foreign Keys

UserId

CategoryId

---

## Audit Columns

CreatedOn

CreatedBy

ModifiedOn

ModifiedBy

IsDeleted

---

## Data Types

Money

decimal(18,2)

Date

datetime2

String

nvarchar

Boolean

bit

---

## Migrations

Use EF Core Code First Migrations.

Never modify migration files manually unless necessary.

---

## DbContext

BudgetTrackerDbContext

Located in

Infrastructure

---

## Repository Pattern

DbContext is only used inside Infrastructure.

Application never accesses DbContext directly.

---

## Soft Delete

Use IsDeleted instead of deleting records permanently where applicable.

---

## Seed Data

Default Categories

Food

Travel

Shopping

Rent

Medical

Utilities

Entertainment

Others