# Planning Poker

Anonymous planning-poker sessions for Fibonacci estimation (1, 2, 3, 5, 8), optional pass (coffee), and a 30-second voting timer. ASP.NET Core SignalR backend, React client, Azure App Service + Azure SignalR Service for production.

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

## Deploy to Render (free demo)

Uses Docker (API + SPA in one container). **Do not** set `Azure__SignalR__ConnectionString` on Render — in-process SignalR is used on a single instance.

1. Push this repo to GitHub (e.g. `jasmeetsingh99/planningpoker`).
2. In [Render](https://dashboard.render.com): open your **Project** → **Add new** → **Web Service**.
3. Connect the GitHub repo, branch `main`, **Language: Docker**, Dockerfile path `./Dockerfile`.
4. **Instance type:** Free (optional; service sleeps after ~15 min idle).
5. **Environment variables:**
   - `ASPNETCORE_ENVIRONMENT` = `Production`
   - `ASPNETCORE_URLS` = `http://0.0.0.0:$PORT`
6. Create the service and wait for the first build (often 5–10 minutes).
7. Open the `*.onrender.com` URL, create a room, and test from a second browser.

Alternatively: **Add new** → **Blueprint** and point at the repo root (uses [`render.yaml`](render.yaml)).