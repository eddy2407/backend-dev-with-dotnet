# Backend User API

An ASP.NET Core 8 Web API that manages users with CRUD operations.

## Features

- `GET`, `POST`, `PUT`, and `DELETE` endpoints for users
- DataAnnotations validation for names and email addresses
- API-key authentication middleware using `X-API-Key`
- Request logging middleware
- Swagger/OpenAPI documentation
- Thread-safe in-memory storage

## Run

```bash
dotnet run --project UserApi
```

Swagger is available at `http://localhost:5000/swagger` in development mode.

## API key

The default development key is `dev-api-key`. Send it with protected requests:

```http
X-API-Key: dev-api-key
```

Override it with configuration:

```bash
ApiKey=your-secret dotnet run --project UserApi
```

## Debugging

The implementation was developed and debugged interactively with GitHub Copilot to identify build issues, verify endpoint behavior, and validate middleware and configuration.
