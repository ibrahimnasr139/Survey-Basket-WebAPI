# Survey Basket API

## Overview
**Survey Basket API** is a modern, robust, and scalable **ASP.NET Core Web API** designed for managing surveys, polls, questions, votes, and notifications. The API implements **best practices** including layered architecture, Dependency Injection, JWT Authentication, FluentValidation, Caching, Rate Limiting, Health Checks, and background jobs using **Hangfire**.

---

## Features
- **Polls Management:** Create, update, delete, and retrieve polls.
- **Questions & Answers:** Add questions, manage options, and handle responses.
- **Voting System:** Users can vote on polls, with validation and results calculation.
- **User Authentication:** JWT-based authentication with Identity, roles, and permissions.
- **Notifications:** Email notifications for new polls via **INotificationService**.
- **Background Jobs:** Automated recurring tasks handled by **Hangfire**.
- **Rate Limiting:** Multiple strategies including IP-based, User-based, and Concurrency Limiter.
- **Caching:** Hybrid caching with **Redis** support.
- **Health Checks:** Database and email service health monitoring.
- **API Documentation:** Swagger / OpenAPI integration.
- **Pagination:** Supports server-side pagination for large datasets.
- **CORS:** Configurable Cross-Origin Resource Sharing for client apps.
- **Logging:** Centralized structured logging using **Serilog**.

---

## Technology Stack

- **Framework:** .NET 10 / ASP.NET Core Web API
- **Database:** SQL Server
- **Authentication & Authorization:** ASP.NET Core Identity, JWT Bearer
- **Caching:** Redis (StackExchange.Redis), HybridCache
- **Background Jobs:** Hangfire
- **Validation:** FluentValidation
- **Mapping:** AutoMapper
- **Logging:** Serilog
- **Rate Limiting:** Microsoft.AspNetCore.RateLimiting
- **Health Monitoring:** Microsoft.Extensions.Diagnostics.HealthChecks, HealthChecks.UI.Client
- **Others:** Swagger / OpenAPI, OneOf library for response handling, MailKit for email

---

## NuGet Packages Used
- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore`
- `Microsoft.AspNetCore.Authentication.JwtBearer`
- `FluentValidation.AspNetCore`
- `AutoMapper.Extensions.Microsoft.DependencyInjection`
- `StackExchange.Redis`
- `Microsoft.Extensions.Caching.Hybrid`
- `Hangfire`
- `Hangfire.SqlServer`
- `HangfireBasicAuthenticationFilter`
- `Serilog.AspNetCore` # Structured logging
- `OneOf`
- `Microsoft.AspNetCore.RateLimiting`
- `HealthChecks.UI.Client`
- `MailKit` # Used for sending emails via `IEmailSender` and `EmailService`

---

## Project Structure

SurveyBasketApi/
│
├─ **Controllers/**           # Contains all API controllers (Polls, Questions, Votes, Users, etc.)  
├─ **Data/**                  # Entity Framework Core DbContext and entity configurations  
├─ **Models/**                # Domain models (Entities)  
├─ **Services/**              # Service layer including repositories & implementations  
├─ **Contract/**              # DTOs, request and response contracts for API communication  
├─ **Authentication/**        # JWT, Identity, and authorization related classes  
├─ **Helpers/**               # Helper and utility classes  
├─ **Health/**                # Custom health checks for database and email services  
├─ **Templates/**             # Email or file templates used in notifications  
├─ **Program.cs**             # Main entry point for the application  
└─ **DependancyInjection.cs** # Centralized Dependency Injection and service configuration


---
## Database Schema

The database structure is designed to efficiently handle polls, questions, votes, users, roles, and notifications.  
![DB Schema](DataBase%20Schema.png)
