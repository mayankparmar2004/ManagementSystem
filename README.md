# ManagementSystem

A simple Employee and Student Management System built using ASP.NET Core Web API, Entity Framework Core, and SQL Server.

## Technologies Used

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI

## Features

- Employee CRUD operations
- Soft Delete
- Restore deleted employees
- DTO-based request and response handling
- Validation
- Standard API response format
- HTTP status codes
- Entity Framework Core migrations
- Swagger API documentation

## Architecture

The project follows a simple layered Web API structure:

Controller → Service → DbContext → SQL Server

## Database

The project uses SQL Server with the following entities:

- Employee
- Student

## API Documentation

Swagger is used to test and document the APIs.



