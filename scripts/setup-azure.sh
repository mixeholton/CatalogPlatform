#!/usr/bin/env bash
# ─────────────────────────────────────────────────────────────────────
# setup-azure.sh — Provision the Catalog Platform on Azure.
#
# Two-phase domain rollout:
#   Phase 1 (no domain yet):
#     ./scripts/setup-azure.sh
#   → creates infra, prints DNS records to add at Cloudflare.
#
#   Phase 2 (after DNS records propagate):
#     ./scripts/setup-azure.sh --with-domain
#   → binds duckamentory.com / api.duckamentory.com and provisions
#     free managed SSL certs.
#
# Optional env vars: JWT_SIGNING_KEY (else auto-generated),
#                    TMDB_API_KEY, RAWG_API_KEY,
#                    SMTP_HOST, SMTP_USERNAME, SMTP_PASSWORD, EMAIL_FROM
# ─────────────────────────────────────────────────────────────────────
set -euo pipefail

RESOURCE_GROUP="${RESOURCE_GROUP:-rg-catalog-dev}"
LOCATION="${LOCATION:-westeurope}"
ENVIRONMENT="${ENVIRONMENT:-dev}"
SKU="${SKU:-B1}"
WITH_DOMAIN=false
WEB_HOSTNAME="${WEB_HOSTNAME:-duckamentory.com}"
API_HOSTNAME="${API_HOSTNAME:-api.duckamentory.com}"

while [[ $# -gt 0 ]]; do
  case "$1" in
    --rg|--resource-group)  RESOURCE_GROUP="$2"; shift 2;;
    --location)             LOCATION="$2";       shift 2;;
    --env|--environment)    ENVIRONMENT="$2";    shift 2;;
    --sku)                  SKU="$2";            shift 2;;
    --with-domain)          WITH_DOMAIN=true;    shift;;
    --web-hostname)         WEB_HOSTNAME="$2";   shift 2;;
    --api-hostname)         API_HOSTNAME="$2";   shift 2;;
    -h|--help)
      sed -n '1,/^set -euo/p' "$0" | sed 's/^# \?//' | head -n 22; exit 0;;
    *) echo "Unknown arg: $1"; exit 1;;
  esac
done

command -v az >/dev/null || { echo "ERROR: azure CLI not found. Install from https://aka.ms/azcli"; exit 1; }
command -v jq >/dev/null || { echo "ERROR: jq not found. apt install jq / brew install jq"; exit 1; }
az account show >/dev/null 2>&1 || { echo "ERROR: not signed in. Run 'az login' first."; exit 1; }

SUB=$(az account show --query name -o tsv)
echo "Subscription:       $SUB"
echo "Resource group:     $RESOURCE_GROUP"
echo "Location:           $LOCATION"
echo "Environment:        $ENVIRONMENT"
echo "App Service SKU:    $SKU"
echo "With custom domain: $WITH_DOMAIN"
[[ "$WITH_DOMAIN" == "true" ]] && {
  echo "  Web hostname:     $WEB_HOSTNAME"
  echo "  API hostname:     $API_HOSTNAME"
}
echo

JWT_SIGNING_KEY="${JWT_SIGNING_KEY:-}"
if [ -z "$JWT_SIGNING_KEY" ]; then
  if command -v openssl >/dev/null; then
    JWT_SIGNING_KEY=$(openssl rand -base64 48 | tr -d '\n=' | tr '/+' '_-' | head -c 64)
  else
    JWT_SIGNING_KEY=$(head -c 48 /dev/urandom | base64 | tr -d '\n=' | tr '/+' '_-' | head -c 64)
  fi
  echo "Generated JWT signing key: ${JWT_SIGNING_KEY:0:8}…"
fi

TMDB_API_KEY="${TMDB_API_KEY:-}"
RAWG_API_KEY="${RAWG_API_KEY:-}"
SMTP_HOST="${SMTP_HOST:-}"
SMTP_USERNAME="${SMTP_USERNAME:-}"
SMTP_PASSWORD="${SMTP_PASSWORD:-}"
EMAIL_FROM="${EMAIL_FROM:-no-reply@${WEB_HOSTNAME}}"

echo "Ensuring resource group exists…"
az group create --name "$RESOURCE_GROUP" --location "$LOCATION" -o none

DEPLOY_NAME="catalog-$(date +%Y%m%d-%H%M%S)"
SCRIPT_DIR=$( cd -- "$( dirname -- "${BASH_SOURCE[0]}" )" &> /dev/null && pwd )
TEMPLATE="$SCRIPT_DIR/../infra/azure/main.bicep"

echo "Running Bicep deployment (2–4 minutes)…"

az deployment group create \
  --name "$DEPLOY_NAME" \
  --resource-group "$RESOURCE_GROUP" \
  --template-file "$TEMPLATE" \
  --parameters \
      environmentName="$ENVIRONMENT" \
      appServicePlanSku="$SKU" \
      jwtSigningKey="$JWT_SIGNING_KEY" \
      tmdbApiKey="$TMDB_API_KEY" \
      rawgApiKey="$RAWG_API_KEY" \
      smtpHost="$SMTP_HOST" \
      smtpUsername="$SMTP_USERNAME" \
      smtpPassword="$SMTP_PASSWORD" \
      emailFromAddress="$EMAIL_FROM" \
      enableCustomDomain="$WITH_DOMAIN" \
      webHostname="$WEB_HOSTNAME" \
      apiHostname="$API_HOSTNAME" \
  --query 'properties.outputs' \
  -o json > deploy.outputs.json

API_NAME=$(jq -r '.apiAppName.value'                       deploy.outputs.json)
WEB_NAME=$(jq -r '.webAppName.value'                       deploy.outputs.json)
API_DEFAULT_URL=$(jq -r '.apiDefaultUrl.value'             deploy.outputs.json)
WEB_DEFAULT_URL=$(jq -r '.webDefaultUrl.value'             deploy.outputs.json)
API_INBOUND_IP=$(jq -r '.apiInboundIp.value'               deploy.outputs.json)
WEB_INBOUND_IP=$(jq -r '.webInboundIp.value'               deploy.outputs.json)
API_VERIFY_ID=$(jq -r '.apiCustomDomainVerificationId.value' deploy.outputs.json)
WEB_VERIFY_ID=$(jq -r '.webCustomDomainVerificationId.value' deploy.outputs.json)

cat <<EOF

──────────────────────────────────────────────────────────
  Deployment complete.

  API:  $API_DEFAULT_URL  ($API_NAME)
  Web:  $WEB_DEFAULT_URL  ($WEB_NAME)
EOF

if [[ "$WITH_DOMAIN" == "true" ]]; then
  cat <<EOF

  Custom domain bound:
    Web:  https://$WEB_HOSTNAME
    API:  https://$API_HOSTNAME

  HTTPS certificates: provisioned (free, auto-renewing).
EOF
else
  API_DEFAULT_HOST=$(echo "$API_DEFAULT_URL" | sed 's#^https://##')
  cat <<EOF

──────────────────────────────────────────────────────────
  DNS RECORDS TO ADD AT CLOUDFLARE (duckamentory.com)
──────────────────────────────────────────────────────────

  Open: https://dash.cloudflare.com → duckamentory.com → DNS → Records.
  Add ALL FOUR records below, then re-run with --with-domain.

   TYPE   NAME         CONTENT
   ─────  ───────────  ────────────────────────────────────────
   A      @            $WEB_INBOUND_IP
   TXT    asuid        $WEB_VERIFY_ID
   CNAME  api          $API_DEFAULT_HOST
   TXT    asuid.api    $API_VERIFY_ID

  Cloudflare specific: on each A and CNAME record, click the
  orange cloud icon to make it GREY (DNS-only). Otherwise
  Cloudflare's proxy interferes with Azure cert validation.
  You can flip them back to orange after the cert is issued.

  Check propagation with:  dig api.duckamentory.com  (or dnschecker.org)

  Then run:  ./scripts/setup-azure.sh --with-domain
──────────────────────────────────────────────────────────
EOF
fi

cat <<EOF

NEXT STEPS

  1. Publish the code:        ./scripts/publish-azure.sh
  2. Tail logs (2FA codes):   az webapp log tail -n $API_NAME -g $RESOURCE_GROUP
  3. Sign in:                 admin@catalog.local / Admin#12345
──────────────────────────────────────────────────────────
EOF
