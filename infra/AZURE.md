# Azure deployment (Planning Poker)

Single **Linux App Service** (.NET 8) serves the React SPA and SignalR API. **Azure SignalR Service** handles WebSocket scale-out to the app. Room state stays **in-memory on one instance** — do not scale the Web App to multiple instances until a shared store exists.

## Option A — New resources (Bicep)

With Azure CLI:

```bash
az login
az group create --name rg-planning-poker-dev --location southcentralus
az deployment group create \
  --resource-group rg-planning-poker-dev \
  --template-file infra/main.bicep \
  --parameters infra/main.parameters.json
```

Note outputs:

- `webAppName` — deploy target
- `webAppHostName` — public URL
- `signalRCorsOrigin` — must match the browser origin

Bicep sets:

| App setting | Purpose |
|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `Azure__SignalR__ConnectionString` | Azure SignalR (required in Azure) |

Site config: **WebSockets enabled**, **Always On**, health check **`/health`**.

### Custom domain

Redeploy Bicep with `customAppOrigin=https://your.domain` so SignalR CORS matches. Add the custom domain on the Web App in the portal.

## Option B — Existing App Service (e.g. shared dev plan)

Do **not** overwrite an unrelated site (e.g. `/admin/` on another product). Prefer a **new Web App** on the same App Service plan:

1. Portal → App Service plan → **Add Web App** (Linux, .NET 8).
2. **Configuration** → Application settings:
   - `ASPNETCORE_ENVIRONMENT` = `Production`
   - `Azure__SignalR__ConnectionString` = *(from Azure SignalR resource)*
3. **Configuration** → General settings: **Web sockets** On, **Always on** On (if SKU allows).
4. **Health check** path: `/health`
5. **Scale out** → instance count **1**.
6. On the SignalR resource → **CORS**: add `https://<your-webapp>.azurewebsites.net`

Build and zip deploy locally:

```powershell
dotnet publish src/PlanningPoker.Api -c Release -o ./publish
Compress-Archive -Path ./publish\* -DestinationPath ./site.zip -Force
az webapp deploy --resource-group <rg> --name <webapp> --src-path ./site.zip --type zip
```

## Bitbucket Pipelines (SRS)

[`bitbucket-pipelines.yml`](../bitbucket-pipelines.yml) builds, tests, publishes, and deploys `site.zip` on pushes to `main`.

DevOps must configure repository variables: `AZURE_APP_ID`, `AZURE_PASSWORD`, `AZURE_TENANT_ID`, `AZURE_RESOURCE_GROUP`, `AZURE_WEBAPP_NAME`.

Service principal needs **Website Contributor** (or equivalent) on the target Web App / resource group.

## Verify after deploy

1. Open `https://<webapp>.azurewebsites.net` — home page loads.
2. `https://<webapp>.azurewebsites.net/health` returns **Healthy**.
3. Create a room; join from a second browser; vote, pass (coffee), reveal.
4. If real-time updates fail: check SignalR connection string, WebSockets, and SignalR CORS origin.

## Render vs Azure

| | Render (demo) | Azure (target) |
|---|---------------|----------------|
| SignalR | In-process | **Azure SignalR Service** |
| `Azure__SignalR__ConnectionString` | unset | **set** |
| Scale out | 1 instance | **1 instance** (until shared state) |