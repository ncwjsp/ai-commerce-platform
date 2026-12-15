# AI Commerce Platform

An AI-powered e-commerce platform built as a hands-on learning project for backend engineering, cloud-native development, distributed systems, and AI engineering.

## Project Status

Phase 1 — Backend Engineering

Current milestone: Project Setup and Health API.

## Technology Stack

- Backend: C#, .NET 10, ASP.NET Core
- Database: PostgreSQL (planned)
- Frontend: React, TypeScript (planned)
- AI: Python, FastAPI, LLM integration (planned)
- Infrastructure: Docker, Kubernetes, Terraform (planned)
- CI/CD: GitHub Actions, Argo CD (planned)

## Project Structure

- `backend/` — ASP.NET Core applications and tests
- `frontend/` — Customer storefront and admin dashboard
- `ai-service/` — AI-powered services
- `infrastructure/` — Deployment and infrastructure configuration
- `docs/` — Project documentation
- `scripts/` — Automation scripts

## Prerequisites

- .NET 10 SDK
- Git
- WSL2 Ubuntu (recommended for Windows)

## Getting Started

```bash
dotnet build backend/AiCommerce.slnx
```

Start the API:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run --project backend/src/AiCommerce.Api --no-launch-profile --urls http://localhost:5080
```

Test the health endpoint:

```bash
curl http://localhost:5080/api/health
```

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/health | Basic API health endpoint |
| GET | /openapi/v1.json | OpenAPI documentation (Development only) |

## Learning Roadmap

- [ ] Phase 1: Backend Engineering
- [ ] Phase 2: Core E-commerce
- [ ] Phase 3: Frontend Development
- [ ] Phase 4: Containerization
- [ ] Phase 5: Kubernetes
- [ ] Phase 6: Advanced Backend
- [ ] Phase 7: Distributed Systems
- [ ] Phase 8: Cloud and DevOps
- [ ] Phase 9: AI Engineering
- [ ] Phase 10: Production Engineering