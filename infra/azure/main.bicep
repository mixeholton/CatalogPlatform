// ─────────────────────────────────────────────────────────────────────
// Catalog Platform — Azure infrastructure
//
// Provisions:
//   • One Linux App Service plan
//   • Two Linux App Services (catalog-api-* and catalog-web-*)
//   • SQLite at /home/data/catalog.db (persisted via /home mount)
//   • Optional: custom domain bindings + free managed certs
// ─────────────────────────────────────────────────────────────────────

@description('Azure region.')
param location string = resourceGroup().location

@description('Short environment label.')
@allowed([ 'dev', 'staging', 'prod' ])
param environmentName string = 'dev'

@description('App Service plan SKU.')
@allowed([ 'F1', 'B1', 'B2', 'P0v3', 'P1v3' ])
param appServicePlanSku string = 'B1'

@description('JWT signing key. Provide a 32+ char random string.')
@secure()
param jwtSigningKey string

@description('Optional TMDb API key.')
@secure()
param tmdbApiKey string = ''

@description('Optional RAWG API key.')
@secure()
param rawgApiKey string = ''

@description('SMTP host. Empty = use the dev "Log" email provider.')
param smtpHost string = ''
param smtpUsername string = ''
@secure()
param smtpPassword string = ''
param emailFromAddress string = 'no-reply@duckamentory.com'

@description('When true, binds custom hostnames + provisions managed SSL certs.')
param enableCustomDomain bool = false

@description('Custom Web hostname (apex).')
param webHostname string = 'duckamentory.com'

@description('Custom API hostname.')
param apiHostname string = 'api.duckamentory.com'

// Deterministic naming.
var uniq = uniqueString(resourceGroup().id)
var apiAppName = 'catalog-api-${environmentName}-${uniq}'
var webAppName = 'catalog-web-${environmentName}-${uniq}'
var planName   = 'catalog-plan-${environmentName}-${uniq}'

// ── KEY FIX: Pre-compute the Azure default hostnames using a deterministic
//    formula instead of reading them off the resource. This breaks the cycle:
//    the web resource needs the API URL for ApiBaseUrl, and previously we
//    were reading it back off the deployed API resource, which Bicep refused.
//
// App Service Linux default hostname format: <name>.azurewebsites.net
var apiDefaultHost = '${apiAppName}.azurewebsites.net'
var webDefaultHost = '${webAppName}.azurewebsites.net'

// URLs the apps publish at — custom domain if enabled, else Azure default.
var apiPublicUrl = enableCustomDomain ? 'https://${apiHostname}' : 'https://${apiDefaultHost}'
var webPublicUrl = enableCustomDomain ? 'https://${webHostname}' : 'https://${webDefaultHost}'

// ─── App Service plan ──────────────────────────────────
resource plan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: planName
  location: location
  kind: 'linux'
  sku: {
    name: appServicePlanSku
  }
  properties: {
    reserved: true
  }
}

// ─── API ────────────────────────────────────────────────
resource api 'Microsoft.Web/sites@2023-12-01' = {
  name: apiAppName
  location: location
  kind: 'app,linux'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|8.0'
      alwaysOn: appServicePlanSku != 'F1'
      ftpsState: 'Disabled'
      http20Enabled: true
      minTlsVersion: '1.2'
      healthCheckPath: '/health'
      cors: {
        allowedOrigins: [
          webPublicUrl
        ]
        supportCredentials: true
      }
      appSettings: [
        {
          name: 'ASPNETCORE_ENVIRONMENT'
          value: environmentName == 'prod' ? 'Production' : 'Development'
        }
        {
          name: 'ConnectionStrings__Default'
          value: 'Data Source=/home/data/catalog.db'
        }
        {
          name: 'Jwt__SigningKey'
          value: jwtSigningKey
        }
        {
          name: 'Jwt__Issuer'
          value: 'catalog-api'
        }
        {
          name: 'Jwt__Audience'
          value: 'catalog-clients'
        }
        {
          name: 'Imports__Tmdb__ApiKey'
          value: tmdbApiKey
        }
        {
          name: 'Imports__Rawg__ApiKey'
          value: rawgApiKey
        }
        {
          name: 'Email__Provider'
          value: empty(smtpHost) ? 'Log' : 'Smtp'
        }
        {
          name: 'Email__FromAddress'
          value: emailFromAddress
        }
        {
          name: 'Email__Smtp__Host'
          value: smtpHost
        }
        {
          name: 'Email__Smtp__Port'
          value: '587'
        }
        {
          name: 'Email__Smtp__UseSsl'
          value: 'true'
        }
        {
          name: 'Email__Smtp__Username'
          value: smtpUsername
        }
        {
          name: 'Email__Smtp__Password'
          value: smtpPassword
        }
        {
          name: 'WEBSITE_RUN_FROM_PACKAGE'
          value: '1'
        }
      ]
    }
  }
}

// ─── Web (Blazor) ──────────────────────────────────────
resource web 'Microsoft.Web/sites@2023-12-01' = {
  name: webAppName
  location: location
  kind: 'app,linux'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|8.0'
      alwaysOn: appServicePlanSku != 'F1'
      ftpsState: 'Disabled'
      http20Enabled: true
      minTlsVersion: '1.2'
      appSettings: [
        {
          name: 'ASPNETCORE_ENVIRONMENT'
          value: environmentName == 'prod' ? 'Production' : 'Development'
        }
        {
          name: 'ApiBaseUrl'
          value: apiPublicUrl
        }
        {
          name: 'WEBSITE_RUN_FROM_PACKAGE'
          value: '1'
        }
      ]
    }
  }
}

// ─── Custom domain (optional) ──────────────────────────
module domain 'domain.bicep' = if (enableCustomDomain) {
  name: 'domain-binding'
  params: {
    apiAppName: api.name
    webAppName: web.name
    apiHostname: apiHostname
    webHostname: webHostname
  }
}

// ─── Outputs ────────────────────────────────────────────
output apiAppName       string = api.name
output webAppName       string = web.name
output apiDefaultUrl    string = 'https://${api.properties.defaultHostName}'
output webDefaultUrl    string = 'https://${web.properties.defaultHostName}'
output apiCustomUrl     string = enableCustomDomain ? 'https://${apiHostname}' : ''
output webCustomUrl     string = enableCustomDomain ? 'https://${webHostname}' : ''
output apiInboundIp     string = api.properties.inboundIpAddress
output webInboundIp     string = web.properties.inboundIpAddress
output apiCustomDomainVerificationId string = api.properties.customDomainVerificationId
output webCustomDomainVerificationId string = web.properties.customDomainVerificationId
