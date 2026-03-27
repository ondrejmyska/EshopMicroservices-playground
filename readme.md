# EshopMicroservices

A microservices-based e-commerce backend snippet built with ASP.NET Core, .NET 10, SQL Server, and RabbitMQ.

## Solution overview

This solution contains three services:

- **UserService** — user registration, authentication, and user data
- **ProductService** — product management and product catalog initialization which emits evens
- **OrderService** — order processing and integration with user/product events to make local readonly copy to be possible to create order

The services follow a clean architecture:

- API - API application layer with controllers, and messaging listeners
- Application - application logic, validation DTOs
- Domain - only domain objects with domain validation
- Infrastructure - MSSQL, RabbitMQ, and other infrastructure components, outbox pattern

Shared contracts and infrastructure helpers are located in the `Shared` folder.

## Tech stack

- .NET 10
- C# 14
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- RabbitMQ
- Docker / Docker Compose

## Repository structure

- `EshopMicroservices.sln`
- `compose.yaml`
- `src/`
  - `OrderService/`
  - `ProductService/`
  - `Shared/`
  - `UserService/`

## Prerequisites

Before running the solution, make sure you have:

- .NET 10 SDK
- Docker Desktop
- A tool for sending HTTP requests, such as Rider HTTP Client, Postman, or curl

## Running with Docker

The repository includes a `compose.yaml` file with:

- SQL Server containers for each service
- RabbitMQ with management UI
- All three API services

Start everything with:

    docker compose up --build

### Testing
EshopMicroservices.API.http contains collection of http calls to test the services cooperation

### Ports

- UserService API: `http://localhost:8080`
- OrderService API: `http://localhost:8081`
- ProductService API: `http://localhost:8082`
- RabbitMQ Management UI: `http://localhost:15672`

RabbitMQ credentials in the compose file:

- username: `guest`
- password: `guest`

## Health checks
### not ready yet and !
UserService exposes health endpoints:

- `GET /health/live`
- `GET /health/ready`

## Notes

- Each service uses Entity Framework Core migrations on startup.
- OrderService listens to domain events such as `UserCreated` and `ProductCreated`.
- Shared event contracts are located in `src/Shared/Shared.Events`.