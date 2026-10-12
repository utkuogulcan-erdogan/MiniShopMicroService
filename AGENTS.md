# MiniShop Microservices

## Project Goal

This is a learning-focused .NET microservices project.

The goal is not to build a production-scale e-commerce system.
The goal is to learn microservice architecture step by step while keeping
the implementation small and understandable.

## Architecture

Current services:

- CatalogService
- OrderService
- ApiGateway

Planned:
- BasketService

Each service follows a Clean Architecture-like structure:

- API
- Application
- Domain
- Infrastructure

Rules:

- Domain must remain independent from Infrastructure and API.
- Services must not reference another service's Domain or Application projects.
- Service-to-service communication must happen through APIs or messaging contracts.
- Avoid unnecessary abstractions and advanced patterns unless they solve a problem we are currently studying.

## Current Technology

- .NET
- EF Core
- SQL Server
- Ocelot
- Docker / Docker Compose
- RabbitMQ
- MassTransit
- Outbox Pattern

## Current State

Already implemented:

- CatalogService CRUD
- OrderService
- OrderService -> CatalogService HTTP communication
- Global exception handling
- Stock decrease endpoint
- Ocelot API Gateway
- Docker Compose
- RabbitMQ + MassTransit
- Outbox Pattern

Current task:

- Implement Saga / distributed transaction flow between OrderService and CatalogService.

## Remaining Backend Plan

1. Complete Saga flow
2. Test failure/retry/idempotency scenarios
3. Add BasketService
4. Add Basket CRUD
5. Basket -> Catalog HTTP validation
6. Add checkout flow
7. Add Basket routes to Ocelot
8. Add BasketService to Docker Compose
9. Clean configuration/environment variables
10. Add basic health checks
11. Add seed data
12. Clean Swagger endpoints/DTOs
13. Write README and architecture documentation
14. Freeze backend v1

## Scope

Do NOT introduce these unless explicitly requested:

- Kubernetes
- Helm
- Redis
- Elasticsearch / ELK
- CQRS
- MediatR
- gRPC
- OpenTelemetry
- complex CI/CD
- cloud deployment
- advanced authentication infrastructure

The backend should be considered complete after the remaining backend plan is finished.

## How Codex Should Work

Do not implement large parts of the project without explanation.

Before changing architecture:

1. Inspect the existing implementation.
2. Explain the problem.
3. Propose the smallest reasonable change.
4. Preserve existing project conventions where possible.

The developer wants to understand and write the code, not blindly generate an entire solution.

Prefer:

- small incremental changes
- architectural explanations
- code review
- identifying bugs and design problems

Avoid:

- unnecessary refactors
- introducing unrelated technologies
- rewriting working code without a clear reason
- overengineering