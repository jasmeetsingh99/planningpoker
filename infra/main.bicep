@description('Base name used for Azure resources (letters and numbers, 3-20 chars).')
param baseName string

@description('Azure region for all resources.')
param location string = resourceGroup().location

@description('App Service plan SKU (B1 recommended for small teams).')
param appServicePlanSku string = 'B1'

@description('Optional custom hostname for SignalR CORS (e.g. https://poker.contoso.com). Leave empty to use the default azurewebsites.net host.')
param customAppOrigin string = ''

var appServicePlanName = 'asp-${baseName}'
var webAppName = 'app-${baseName}'
var signalRName = 'sigr-${baseName}'
var defaultAppOrigin = 'https://${webAppName}.azurewebsites.net'
var signalRCorsOrigin = empty(customAppOrigin) ? defaultAppOrigin : customAppOrigin

resource plan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: appServicePlanName
  location: location
  sku: {
    name: appServicePlanSku
    tier: startsWith(appServicePlanSku, 'B') ? 'Basic' : 'Standard'
    capacity: 1
  }
  kind: 'linux'
  properties: {
    reserved: true
  }
}

resource signalR 'Microsoft.SignalRService/signalR@2024-03-01' = {
  name: signalRName
  location: location
  sku: {
    name: 'Standard_S1'
    tier: 'Standard'
    capacity: 1
  }
  properties: {
    features: [
      {
        flag: 'ServiceMode'
        value: 'Default'
      }
    ]
    cors: {
      allowedOrigins: [
        signalRCorsOrigin
      ]
    }
  }
}

resource web 'Microsoft.Web/sites@2023-12-01' = {
  name: webAppName
  location: location
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|8.0'
      alwaysOn: true
      webSocketsEnabled: true
      healthCheckPath: '/health'
      appSettings: [
        {
          name: 'ASPNETCORE_ENVIRONMENT'
          value: 'Production'
        }
        {
          name: 'Azure__SignalR__ConnectionString'
          value: signalR.listKeys().primaryConnectionString
        }
      ]
    }
  }
}

output webAppName string = web.name
output webAppHostName string = web.properties.defaultHostName
output signalRName string = signalR.name
output appServicePlanName string = plan.name
output signalRCorsOrigin string = signalRCorsOrigin