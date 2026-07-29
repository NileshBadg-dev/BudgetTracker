# Development Workflow

## Goal

Develop one feature at a time following Clean Architecture and AI-assisted development practices.

Never generate the complete application in a single prompt.

Every feature must be implemented incrementally.

---

# Step 1

Understand the Requirement

Read

- docs/Features/<Feature>.md

Objective

Understand the business requirement before generating code.

Use GitHub Copilot Ask Mode if clarification is needed.

---

# Step 2

Design

Use GitHub Copilot Plan Mode.

Objective

Design the feature.

The plan should include

- Required classes
- Folder structure
- Project locations
- Dependencies
- API endpoints
- Database changes

No code should be generated during this step.

Review the design before proceeding.

---

# Step 3

Domain Layer

Generate only Domain code.

Possible classes

- Entity
- Value Object
- Enum
- Repository Interface
- Domain Exception

Review the generated code before moving to the next step.

---

# Step 4

Application Layer

Generate only Application code.

Possible classes

- DTOs
- Commands
- Queries
- Validators
- Service Interfaces
- Service Implementations
- AutoMapper Profiles

Do not generate Infrastructure or API code.

---

# Step 5

Infrastructure Layer

Generate only Infrastructure code.

Possible classes

- DbContext Configuration
- Repository Implementations
- EF Core Configurations
- Dependency Injection
- External Service Implementations

Review all generated code.

---

# Step 6

API Layer

Generate only API code.

Possible items

- Controllers
- Request Models
- Middleware
- API Configuration

Controllers must remain thin.

Business logic belongs in Application.

---

# Step 7

Testing

Generate

- Unit Tests
- Mock Dependencies
- Integration Tests (if applicable)

Use Arrange-Act-Assert pattern.

---

# Step 8

Manual Review

Review

- Naming
- SOLID Principles
- Clean Architecture
- Performance
- Security
- Exception Handling
- Logging
- Validation

Refactor if necessary.

---

# Step 9

Run the Application

Verify

- Build succeeds
- APIs function correctly
- Database migrations apply
- Swagger loads
- Validation works

Fix issues before continuing.

---

# Step 10

Git

Create a commit after each completed feature.

Example

feat(authentication): add user login

feat(expense): implement expense CRUD

fix(expense): validate amount

refactor(repository): improve query performance

---

# AI Development Rules

Always generate one layer at a time.

Always review generated code before accepting it.

Never allow AI to modify unrelated files.

Do not generate multiple features in one prompt.

Keep prompts focused on a single task.

Ask for explanations whenever generated code is unclear.

---

# Preferred AI Workflow

Requirement

↓

Ask Mode (Understand)

↓

Plan Mode (Design)

↓

Agent Mode (Generate One Layer)

↓

Review

↓

Test

↓

Commit

↓

Repeat