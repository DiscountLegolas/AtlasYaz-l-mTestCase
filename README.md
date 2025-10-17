# AtlasYazılım TestCase — Backend + SPA (Vite + React)

Small sample solution created by Visual Studio that contains:
- `TestCase.Server` — ASP.NET Core Web API (.NET 8) with EF Core (SQLite in-memory), Polly policies, middleware and Swagger.
- `testcase.client` — React + Vite SPA used as a simple front-end (dev server with HTTPS and SPA proxy).
- (Also includes a tiny `API` sample project created by template.)

This README explains how to run the solution, where the important endpoints are, and quick examples.

---

## Requirements

- .NET 8 SDK
- Node.js (v18+ recommended) and npm
- Visual Studio 2022 (recommended) or VS Code + CLI
- Docker (optional, to run the container)

---

## Project layout (important paths)

- `TestCase\TestCase.Server` — server project (main API)
  - Program and DI registration, in-memory SQLite & seeding are configured here.
  - Health check: `/health`
  - Swagger (Development): `/swagger`
- `testcase.client` — Vite + React SPA
  - Dev server certificate and proxy are set up in `vite.config.js` (uses ASP.NET dev certs).
- `Dockerfile` — multi-stage image for the server (exposes `8080`/`8081` in container).

---

## Running locally

Preferred: open the solution in Visual Studio and run the startup profile:

- Open solution in Visual Studio.
- Select the `TestCase.Server` startup project (or set multiple startup projects if you want SPA + API).
- Choose a launch profile (for example __http__, __https__, __IIS Express__ or __Container (Dockerfile)__ from the Run target dropdown).
- Press F5 (Debug) or Ctrl+F5 (Run).