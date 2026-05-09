# Fish Tank API

![badge0](https://img.shields.io/badge/.NET-8-512bd4?logo=dotnet&logoColor=white) ![badge1](https://img.shields.io/badge/ASP.NET_Core-8-512bd4?logo=dotnet&logoColor=white) ![badge2](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)

## Overview
This is the backend service for the Fish Tank application, managing aquarium configurations, inhabitants, and water parameter logs.

## Tech Stack
- .NET 8
- ASP.NET Core Web API
- In-memory Data Store

## Getting Started
1. Ensure .NET 8 SDK is installed.
2. Run `dotnet run` from the project root.
3. Access Swagger UI at `/swagger`.

## API Reference
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| GET | /api/tanks | List all tanks |
| GET | /api/tanks/{id} | Get tank details |
| POST | /api/tanks | Create new tank |
| GET | /api/tanks/{id}/stats | Get water parameter trends |