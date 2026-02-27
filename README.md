🚀 Task Management System API

A secure and scalable Task Management RESTful API built using ASP.NET Core (.NET 8) following the Onion Architecture pattern

This project demonstrates authentication, authorization, caching, and clean separation of concerns using modern backend development practices.

🧅 Architecture – Onion Architecture

The project follows Onion Architecture principles where dependencies flow inward only.

🔵 Layers
1️⃣ Domain Layer

Entities

Enums

Core business rules

2️⃣ Application Layer

DTOs

Service interfaces

Business logic

Caching logic (IMemoryCache)

3️⃣ Infrastructure Layer

EF Core implementation

Repository implementations

Database context

External services

4️⃣ Presentation Layer (Web API)

Controllers

Authentication & Authorization

Swagger documentation

🛠️ Tech Stack

ASP.NET Core Web API (.NET 8)

Entity Framework Core

SQL Server

JWT Authentication

Role-Based Authorization

IMemoryCache

Swagger (OpenAPI)

🔐 Authentication & Authorization

The system uses JWT Authentication with Role-Based Authorization.

Supported Roles:

Admin

Manager

User

Example:

[Authorize(Roles = "Admin,Manager")]
Possible Responses:

200 OK

401 Unauthorized (No or invalid token)

403 Forbidden (Valid token but insufficient role)

⚡ Caching Strategy

Implemented using IMemoryCache

Caching applied in the Application Layer

Example: Users list cached for 5 minutes

Cache invalidated on update/delete operations

Purpose:

Improve performance

Reduce database load

Optimize repeated read operations

📦 Features
👤 User Management

Register

Login (JWT Token)

Refresh Token

Get All Users (Admin & Manager only)

Activate / Deactivate User

📋 Task Management

Create Task

Update Task

Delete Task

Assign Task

Change Task Status

📄 API Documentation

Swagger UI available at:

https://localhost:{port}/swagger

All endpoints include documented response types:

200 OK

400 BadRequest

401 Unauthorized

403 Forbidden

404 NotFound

🧠 Key Concepts Applied

Onion Architecture

Dependency Injection

Repository Pattern

DTO Mapping

JWT Authentication

Role-Based Authorization

In-Memory Caching

Separation of Concerns

Clean Code Principles

▶️ How To Run

1️⃣ Clone the repository

2️⃣ Update connection string in appsettings.json

3️⃣ Run migrations:

Update-Database

4️⃣ Run the project

5️⃣ Open Swagger

📌 Future Improvements

Pagination & Filtering

Redis Distributed Caching

Logging with Serilog

Docker Support

Unit & Integration Testing

👨‍💻 Author

Andrew Emad
Backend Developer (.NET)
Focused on building secure, scalable backend systems.
