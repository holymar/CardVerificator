# CardVerificator

REST API for verifying chip card validity and state.

## Features

- Returns card expiry date and current state
- Basic authentication
- In-memory caching of card info
- Token bucket rate limiting
- Resilient HTTP calls with automatic retry and circuit breaker (Polly)

## Technologies

- .NET 10.0
- ASP.NET Core Web API
- [Swashbuckle.AspNetCore](https://www.nuget.org/packages/Swashbuckle.AspNetCore/)
- [Microsoft.Extensions.Http.Resilience](https://www.nuget.org/packages/Microsoft.Extensions.Http.Resilience/)

## Configuration

| Key | Description | Default |
|-----|-------------|---------|
| `Auth:UserName` | Basic auth username | `card-app` |
| `Auth:Password` | Basic auth password | `changeme` |
| `CardProvider:BaseUrl` | Base URL of the card provider API | — |
| `Cache:CardInfoExpirationMinutes` | How long to cache card info | `5` |
| `RateLimit:TokenLimit` | Max burst request count | `10` |
| `RateLimit:ReplenishmentPeriodSeconds` | Token replenishment interval | `1` |
| `RateLimit:TokensPerPeriod` | Tokens added per interval | `2` |

## Getting Started

### Run Locally

```bash
dotnet run --project src/CardVerificator.Api
```

API will be available at `http://localhost:5000`

Swagger UI is available at `http://localhost:5000`

### Docker

```bash
# Build image
docker build -t cardverificator .

# Run container
docker run -d -p 5000:5000 \
  -e Auth__Password=your-secret-password \
  -e CardProvider__BaseUrl=https://your-card-provider-api.example.com/ \
  cardverificator
```

API will be available at `http://localhost:5000`

## API Endpoints

### Health Check

```
GET /healthz
```

No authentication required. Returns `Healthy` (HTTP 200) when the service is running.

### Get Card Info

```
GET /cards/{cardNumber}
```

**Authentication:** Basic auth required (`Authorization: Basic base64(username:password)`)

**Parameters:**

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| cardNumber | string | Yes | Card number (8–20 digits) |

**Response:**

```json
{
  "validityEnd": "12.8.2020",
  "state": "Aktivní v držení klienta"
}
```

**Status codes:**

| Code | Description |
|------|-------------|
| 200 | Card info returned |
| 400 | Invalid card number |
| 401 | Missing or invalid credentials |
| 429 | Too many requests |

**Example:**

```bash
curl -u card-app:changeme http://localhost:5000/cards/1234567890
```

## Swagger UI

Interactive API documentation available after starting the application:

- **Local:** http://localhost:5000
- **Docker:** http://localhost:5000

## Project Structure

```
CardVerificator/
├── src/
│   ├── CardVerificator.Api/
│   │   ├── Authentication/
│   │   ├── Connectors/
│   │   ├── Controllers/
│   │   ├── Extensions/
│   │   ├── Models/
│   │   ├── Options/
│   │   ├── Services/
│   │   └── Program.cs
│   └── CardVerificator.Contracts/
├── tests/
│   ├── CardVerificator.Tests/
│   └── CardVerificator.Component.Tests/
├── Dockerfile
└── CardVerificator.sln
```

## License

MIT
