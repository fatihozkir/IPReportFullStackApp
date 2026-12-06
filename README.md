# Full Stack App – IP Forensics Report

> [!IMPORTANT]
> Before using the application, run the setup script from the repository root:
>
> ```powershell
> .\scripts\setup-local.ps1
> ```
>
> The script prepares the required secrets, database migrations, and application containers.

## Overview

This application allows users to register, log in, and generate IP forensics reports. The backend retrieves data from IP-API and AbuseIPDB, combines the results, encrypts the report, and stores it for the authenticated user.

Users can:

- Generate an IP forensics report using the provided parameters
- List their previously generated reports
- View the details of a saved report

## Features

- User registration, login, token refresh, and logout
- IPv4 address validation
- Report generation using IP-API and AbuseIPDB
- Encrypted report storage in MySQL
- Pagination for saved reports
- Access to reports is restricted to their owner
- Centralized API and frontend error handling

## Technology Stack

- **Backend:** .NET 10 REST API and Entity Framework Core
- **Frontend:** Angular 21, Angular Material, and RxJS
- **Database:** MySQL 8.4
- **Documentation:** OpenAPI and Scalar
- **Containerization:** Docker and Docker Compose

## Architecture

The backend is organized as a modular, layered monolith. Authentication and IP reporting are separated into business modules, while reusable concerns are kept in SharedKernel. Within each business module, domain entities, application services, data access, external integrations, and web endpoints have separate responsibilities.

## Running the Application

### Prerequisites

- Docker Desktop
- .NET 10 SDK
- An [AbuseIPDB API key](https://www.abuseipdb.com/api)

### Setup

Run the following command from the repository root:

```powershell
.\scripts\setup-local.ps1
```

If an `.env` file does not exist, the script creates it and generates the required encryption, JWT, and database secrets. It then starts MySQL, applies migrations for both database contexts, and builds and starts the application containers. The script prompts for the AbuseIPDB API key during the initial setup.

### Application URLs

| Application | URL |
| --- | --- |
| Angular application | http://localhost:4200 |
| Web API | http://localhost:8080 |
| Scalar API documentation | http://localhost:8080/scalar |
| phpMyAdmin | http://localhost:8082 |
| MySQL | localhost:3306 |

## Security

- Passwords are hashed and salted using ASP.NET Core's `PasswordHasher<TUser>`.
- Short-lived JWT access tokens authorize protected API requests.
- Refresh tokens are rotated, stored as hashes in the database, and transferred in a `Secure`, `HttpOnly`, `SameSite=Strict` cookie.
- The combined report is serialized and encrypted with AES-256-GCM before being stored.
- API keys and cryptographic keys are provided through environment configuration and are not committed to the repository.
- EF Core automatically assigns report ownership and filters report queries by the authenticated user. It prevents unauthorized report access.

## Project Structure

- `Modules/Authentication` — user registration, authentication, and token management
- `Modules/IPReport` — report generation, persistence, and external API (IP-API and AbuseIPDB) integrations
- `Modules/SharedKernel` — reusable application, persistence, security, and web concerns
- `IPReport.WebAPI` — application host and module composition
- `ipReport-angular-app` — Angular frontend
- `scripts` — automated local setup and database migration

## Key Libraries

| Library | Purpose |
| --- | --- |
| `MySql.EntityFrameworkCore` | MySQL provider for Entity Framework Core |
| `Microsoft.Extensions.Identity.Core` | Secure password hashing and verification |
| `Scalar.AspNetCore` | Interactive OpenAPI documentation |
| `Angular Material` | Reusable and responsive UI components |
| `xUnit` | Unit testing framework |
| `Moq` | Mocking dependencies in unit tests |

## Testing

The `SharedKernel.Security.Test` project contains unit tests for the security services:

- `DataSecurityService` encryption, decryption, input validation, and AES-GCM integrity checks
- `PasswordSecurityService` password hashing, input validation, and password verification results

Run the security unit tests from the repository root:


## References

- [Password Hashing in ASP.NET Core](https://medium.com/@nambi2210/password-hashing-in-asp-net-core-ee377c29fa24)
- [Understanding AES Encryption and AES/GCM Mode](https://medium.com/@pravallikayakkala123/understanding-aes-encryption-and-aes-gcm-mode-an-in-depth-exploration-using-java-e03be85a3faa)
- [AesGcm class – Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.aesgcm)
- [ASP.NET Core authentication – Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
- [IP-API documentation](https://ip-api.com/docs)
- [AbuseIPDB API documentation](https://docs.abuseipdb.com/)
