# Planning Poker

Anonymous planning-poker sessions for Fibonacci estimation (1, 2, 3, 5, 8, 13, 20). ASP.NET Core SignalR backend, React client, Azure App Service + Azure SignalR Service for production.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Node.js 20+

## Local development

Terminal 1 — API (HTTPS):

```bash
dotnet run --project src/PlanningPoker.Api
```

Terminal 2 — React dev server (proxies `/api` and `/hubs` to the API):

```bash
cd src/PlanningPoker.Web
npm install
npm run dev
```

Open http://localhost:5173, create a room, and join from another browser profile or incognito window.

## Tests

```bash
dotnet test
```

## Production publish

```bash
cd src/PlanningPoker.Web && npm ci && npm run build
dotnet publish src/PlanningPoker.Api -c Release
```

Deploy the publish output to Linux App Service (.NET 8). Set `Azure__SignalR__ConnectionString` to your Azure SignalR Service connection string.

## Azure infrastructure

```bash
az deployment group create -g <resource-group> -f infra/main.bicep -p infra/main.parameters.json
```

Then deploy the published API zip to the output web app (`webAppName`).