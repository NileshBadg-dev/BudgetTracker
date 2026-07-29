# Authentication

## Purpose

Allow users to securely register and log in.

---

## Features

- Register
- Login
- JWT Authentication
- Refresh Token
- Logout

---

## Validation

Email required.

Password required.

Password minimum 8 characters.

Email must be unique.

---

## APIs

POST /api/auth/register

POST /api/auth/login

POST /api/auth/refresh

POST /api/auth/logout

---

## Database

Users

RefreshTokens

---

## DTOs

RegisterRequest

LoginRequest

LoginResponse

RefreshTokenRequest

---

## Services

IAuthService

AuthService

---

## Repository

IUserRepository

UserRepository