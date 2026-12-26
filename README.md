# FleetOps Support Hub

FleetOps Support Hub is a portfolio-ready **C# ASP.NET Core Web API** built in **VS Code** to demonstrate backend development skills relevant to full-stack .NET roles.

## Try it

This is an API-only project, so there is no hosted demo and no front end to click through. The intended visitor path is the downloadable Windows package on the [Releases page](https://github.com/Kyla-Zeit/fleetops-support-hub/releases): unzip it, run `FleetOpsSupportHub.exe`, and open http://localhost:5184/swagger to explore and call every endpoint against seeded demo data. The package is self-contained, so no .NET install is required. Until that release is published, [Run Locally](#run-locally) below is the working path, and it needs the .NET 8 SDK.

The application simulates an internal operations platform for a custom software company that manages **client accounts**, **escalated support tickets**, and **scheduled software releases**. It is designed to reflect real business workflows rather than a toy project.

- ASP.NET Core Web API development
- Relational data modeling with **Entity Framework Core** and **SQLite**
- CRUD operations with filtering and status-based workflows
- RESTful endpoint design
- Support and escalation tracking logic
- Release management workflows
- Swagger / OpenAPI documentation
- Clean GitHub-ready project structure
- Development in **VS Code**

## Tech Stack

- C#
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger / OpenAPI
- VS Code

## Core Entities

### ClientAccount
Represents a client organisation using the software platform.

### SupportTicket
Represents escalated issues, investigation work, and ticket status tracking.

### ReleaseItem
Represents scheduled software releases, optionally linked to support tickets.

## Features

- Manage client accounts
- Create and update support tickets
- Track ticket priority and status
- Schedule and complete release items
- Filter data through API query parameters
- Test endpoints through Swagger UI

## API Routes

### Clients
- `GET /api/clients`
- `GET /api/clients/{id}`
- `POST /api/clients`
- `PUT /api/clients/{id}`
- `DELETE /api/clients/{id}`

### Tickets
- `GET /api/tickets`
- `GET /api/tickets?status=Escalated`
- `GET /api/tickets?priority=High`
- `GET /api/tickets/{id}`
- `POST /api/tickets`
- `PUT /api/tickets/{id}`
- `PATCH /api/tickets/{id}/resolve`
- `DELETE /api/tickets/{id}`

### Releases
- `GET /api/releases`
- `GET /api/releases?sundayNightOnly=true`
- `GET /api/releases/{id}`
- `POST /api/releases`
- `PUT /api/releases/{id}`
- `PATCH /api/releases/{id}/complete`
- `DELETE /api/releases/{id}`

## Run Locally

### Requirements
- .NET 8 SDK
- VS Code or Visual Studio

### Steps
```bash
git clone https://github.com/Kyla-Zeit/fleetops-support-hub.git
cd fleetops-support-hub
dotnet restore
dotnet run
```

Then open Swagger UI in your browser at:

http://localhost:5184/swagger

The SQLite database (`fleetops.db`) is created and seeded automatically on first run beside the executable, so no database setup, account, or API key is required. `GET /health` returns a simple liveness response, and `GET /` redirects to Swagger UI.

## Licence

No licence file is included, so no licence to reuse this code is granted. It is published as a portfolio project for review.
