# AI-Portfolio-Assistant-DotNet
[![CI](https://github.com/kubaperkowski22/AI-Portfolio-Assistant-DotNet/actions/workflows/ci.yml/badge.svg)](https://github.com/kubaperkowski22/AI-Portfolio-Assistant-DotNet/actions/workflows/ci.yml)

An AI-powered personal portfolio application built
with ASP.NET Core and Retrieval-Augmented Generation (RAG).

## Planned Tech Stack

- .NET 10 / C# 14
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL + pgvector
- OpenAI API
- ASP.NET Core MVC / Razor Views
- HTML, CSS, Vanilla JavaScript
- xUnit
- Docker
- GitHub Actions

## Project Status

Currently under development.

## Testing

The project uses xUnit for unit and integration testing.

Integration tests run against an isolated PostgreSQL
instance with pgvector, managed by Testcontainers.

### Prerequisites

- .NET 10 SDK
- Docker

### Running tests

    dotnet test

No development database or OpenAI API key is required.

## Continuous Integration

GitHub Actions automatically builds the solution and
runs unit and integration tests on pushes and pull
requests targeting the main branch.

## Frontend

The original portfolio frontend has been migrated
from Jinja2 to ASP.NET Core MVC with Razor Views.

The existing HTML, CSS and vanilla JavaScript have
been preserved, including bilingual navigation
and project detail pages.

Portfolio content is loaded from strongly typed
JSON models. The frontend and API are hosted by
the same ASP.NET Core application.