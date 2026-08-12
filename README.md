# Customer Support RAG Platform

ASP.NET Core 8 + Angular 19 Clean Architecture console for enterprise support chat.

Integrations (free by default):
- **Workday** — mock worker directory for requester linking
- **Azure AI** — local grounded replies with citations (swap to Azure free tier via config)
- **Payments** — mock/Stripe test premium escalation fee ($25.00)

## Run API
```bash
dotnet run --project src/SupportRag.Api --urls http://127.0.0.1:5092
```

## Run UI
```bash
cd web && npm install && npm start -- --port 4205
```

## Authorship

Maintained by Finn6667.

## Testing

- **xUnit** — `dotnet test` (see `tests/`)
- **Jasmine + Karma** — `cd web && npm run test:ci`

Details: [TESTING.md](./TESTING.md)

## Docker

```bash
docker compose up --build
```

- API: `Dockerfile` (ASP.NET Core 8)
- Web: `Dockerfile.web` (Angular build + nginx)
