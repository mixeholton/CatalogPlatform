// ─────────────────────────────────────────────────────────────────────
// Custom-domain binding for duckamentory.com.
//   Web  →  duckamentory.com         (apex)
//   API  →  api.duckamentory.com
//
// Required DNS records (add at Cloudflare first):
//   A      @           <web inbound IP>
//   TXT    asuid       <web customDomainVerificationId>
//   CNAME  api         <api default hostname>
//   TXT    asuid.api   <api customDomainVerificationId>
// ─────────────────────────────────────────────────────────────────────

param apiAppName string
param webAppName string
param apiHostname string = 'api.duckamentory.com'
param webHostname string = 'duckamentory.com'

resource apiApp 'Microsoft.Web/sites@2023-12-01' existing = { name: apiAppName }
resource webApp 'Microsoft.Web/sites@2023-12-01' existing = { name: webAppName }

// Step 1 — bind hostnames (no SSL yet).
resource apiBinding 'Microsoft.Web/sites/hostNameBindings@2023-12-01' = {
  parent: apiApp
  name: apiHostname
  properties: {
    siteName: apiAppName
    hostNameType: 'Verified'
    sslState: 'Disabled'
    customHostNameDnsRecordType: 'CName'
  }
}

resource webBinding 'Microsoft.Web/sites/hostNameBindings@2023-12-01' = {
  parent: webApp
  name: webHostname
  properties: {
    siteName: webAppName
    hostNameType: 'Verified'
    sslState: 'Disabled'
    customHostNameDnsRecordType: 'A'
  }
}

// Step 2 — provision free, auto-renewing managed certificates.
resource apiCert 'Microsoft.Web/certificates@2023-12-01' = {
  name: 'cert-${replace(apiHostname, '.', '-')}'
  location: resourceGroup().location
  properties: {
    canonicalName: apiHostname
    serverFarmId: apiApp.properties.serverFarmId
  }
  dependsOn: [ apiBinding ]
}

resource webCert 'Microsoft.Web/certificates@2023-12-01' = {
  name: 'cert-${replace(webHostname, '.', '-')}'
  location: resourceGroup().location
  properties: {
    canonicalName: webHostname
    serverFarmId: webApp.properties.serverFarmId
  }
  dependsOn: [ webBinding ]
}

// Step 3 — re-bind hostnames with SNI SSL using the cert thumbprints.
resource apiBindingSsl 'Microsoft.Web/sites/hostNameBindings@2023-12-01' = {
  parent: apiApp
  name: '${apiHostname}-ssl'
  properties: {
    siteName: apiAppName
    hostNameType: 'Verified'
    sslState: 'SniEnabled'
    thumbprint: apiCert.properties.thumbprint
    customHostNameDnsRecordType: 'CName'
  }
  dependsOn: [ apiBinding ]
}

resource webBindingSsl 'Microsoft.Web/sites/hostNameBindings@2023-12-01' = {
  parent: webApp
  name: '${webHostname}-ssl'
  properties: {
    siteName: webAppName
    hostNameType: 'Verified'
    sslState: 'SniEnabled'
    thumbprint: webCert.properties.thumbprint
    customHostNameDnsRecordType: 'A'
  }
  dependsOn: [ webBinding ]
}

output apiHostnameBound string = apiHostname
output webHostnameBound string = webHostname
