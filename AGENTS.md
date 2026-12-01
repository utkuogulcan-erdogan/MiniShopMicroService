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
- OrderService Bus Outbox for order creation
- CatalogService stock result events and publisher abstraction
- CatalogService EF Consumer Outbox configuration and CatalogOutbox migration
- OrderService stock result consumer, DI registration, and receive endpoint
- Order status updates through IOrderService

Current task:

- Verify the basic Saga flow end to end before starting BasketService.

## Resume Checkpoint - 2026-12-01

The Saga implementation is connected in code. Runtime behavior has not yet
been verified end to end against SQL Server and RabbitMQ in this review.
The CatalogOutbox migration exists; database application was reported by the
developer but was not independently checked during this review.

Current message flow:

1. OrderService creates a Pending order and records OrderCreatedIntegrationEvent
   using the Bus Outbox and the same DbContext as the order save.
2. CatalogService consumes the event on order-created-queue. It groups repeated
   product IDs, checks all requested stock before changing any product, and
   saves the stock changes.
3. CatalogService publishes StockDecreasedIntegrationEvent on success, or
   StockDecreaseFailedIntegrationEvent with OrderId and Reason on a business
   rejection. Rejection branches return before changing stock.
4. OrderStockResultConsumer consumes both result types on
   order-stock-result-queue and calls IOrderService.UpdateOrderAsync(UpdateOrderDto).
5. The current terminal order statuses are Confirmed and Failed. Earlier
   discussion used Cancelled, but the implementation currently uses Failed.

Key files:

- Contracts/IntegrationEvents/StockDecreasedIntegrationEvent.cs
- Contracts/IntegrationEvents/StockDecreaseFailedIntegrationEvent.cs
- MiniShop.CatalogService.Business/Concrete/ProductManager.cs
- MiniShop.CatalogService.Infrastructure/Messaging/MassTransitStockEventPublisher.cs
- MiniShop.CatalogService.Infrastructure/Migrations/20261124061354_CatalogOutbox.cs
- MiniShop.CatalogService.WebApi/Program.cs
- MiniShop.OrderService.Infrastructure/Messaging/OrderStockResultConsumer.cs
- MiniShop.OrderService.Business/Concrete/OrderManager.cs
- MiniShop.OrderService.WebApi/Program.cs

### First Steps When Returning

1. Run the existing services with SQL Server and RabbitMQ. Create a new order
   with sufficient stock; verify stock decreases and the order becomes Confirmed.
2. Exercise a Catalog business rejection and verify the order becomes Failed
   without decreasing any stock. OrderService already rejects obvious shortages
   over HTTP before creating an order. One way to reach Catalog's rejection
   branch is a product with stock 5 requested in two separate lines of quantity
   3: each preliminary line check passes, but Catalog rejects the combined 6.
3. After these basic checks, proceed to BasketService in small explained steps.

Latest validation: dotnet build MiniShop.sln --no-restore --disable-build-servers
-m:1 -v:minimal succeeded. A successful build is not an end-to-end Saga test.
The build still reports a nullable warning for ServiceUrls:CatalogService being
passed to new Uri in OrderService startup; configuration cleanup is pending.

### Deferred Work and Known Limits

The developer explicitly deferred detailed edge-case work for now. Keep these
items visible; they have not been solved or tested merely by adding Outbox:

- Retry/redelivery behavior during database, broker, and service failures.
- Business idempotency by OrderId, including a repeated business operation with
  a different MessageId or outside the inbox duplicate-detection window.
- Order status transition validation: UpdateOrderAsync currently overwrites
  OrderStatus without rejecting contradictory or late results.
- Concurrent stock updates and competing orders.
- Partial fulfillment is outside the current scope: all requested products
  must be available, otherwise the whole stock operation is rejected.

If backend v1 is frozen before these items are addressed, document them as
known limitations rather than claiming complete distributed failure handling.

## Remaining Backend Plan

1. Verify basic Saga success and rejection flows
2. Add BasketService
3. Add Basket CRUD
4. Basket -> Catalog HTTP validation
5. Add checkout flow and define when the basket is cleared
6. Add Basket routes to Ocelot
7. Add BasketService to Docker Compose
8. Clean configuration/environment variables
9. Add basic service health checks
10. Add seed data
11. Clean Swagger endpoints/DTOs
12. Write README and architecture documentation, including known limitations
13. Freeze backend v1

After backend v1, the developer wants to focus on C# fundamentals and algorithms
for interview preparation, then revisit deeper runtime/OS topics as needed.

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
