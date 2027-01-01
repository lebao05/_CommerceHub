# Repository guidance

## Project layout

- This repository contains .NET microservices under `src/DotNet` and tests under `tests`.
- Services generally use Domain, Application, Infrastructure, and API projects. Follow the existing layout of the service being changed.
- Shared abstractions and infrastructure live in `src/DotNet/BuildingBlocks`.
- Check the target framework and package versions in the affected project files before building; they can differ between services.

## Layering

- Keep business rules and state transitions in Domain entities and domain services.
- Put commands, queries, handlers, contracts, and repository interfaces in Application.
- Put EF Core mappings, repository implementations, event bus registrations, and persistence adapters in Infrastructure.
- Keep API endpoints and transport setup in API.
- Application handlers should call repositories to stage changes, then use `IUnitOfWork.SaveChangesAsync` to persist them. Repositories should not call `SaveChangesAsync`.
- Prefer the service's existing abstractions and patterns over introducing a new persistence or messaging mechanism.

## Events

- Domain events describe facts inside a service. Integration events are wire contracts exchanged between services; keep these types distinct.
- When a domain event must reach another service, persist it through the outbox, handle it in Infrastructure, convert it to the appropriate integration event, and publish it through `IEventBus`.
- Register an outbox processor when the service writes domain events to its outbox.
- Keep integration event names and JSON fields compatible with the service that publishes or consumes the message.
- Design message handlers to tolerate duplicate delivery where the service's existing workflow does so.

## Changes and verification

- Keep changes scoped to the requested behavior and preserve existing wire contracts unless the task asks to change them.
- Do not add or run tests unless requested. Build the affected project when useful to check compilation, and report pre-existing warnings separately from errors.
- Update EF Core model configuration and add a migration when a persisted schema changes. Preserve historical migrations.
