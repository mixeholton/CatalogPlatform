#!/usr/bin/env bash
# publish-azure.sh — Build, zip, and deploy to the App Services
# that setup-azure.sh provisioned. Reads names from deploy.outputs.json.

set -euo pipefail

ROOT_DIR=$( cd -- "$( dirname -- "${BASH_SOURCE[0]}" )/.." &> /dev/null && pwd )
cd "$ROOT_DIR"

if [ -f deploy.outputs.json ]; then
  API_APP_NAME=${API_APP_NAME:-$(jq -r '.apiAppName.value' deploy.outputs.json)}
  WEB_APP_NAME=${WEB_APP_NAME:-$(jq -r '.webAppName.value' deploy.outputs.json)}
fi
RESOURCE_GROUP="${RESOURCE_GROUP:-rg-catalog-dev}"

if [ -z "${API_APP_NAME:-}" ] || [ -z "${WEB_APP_NAME:-}" ]; then
  echo "ERROR: app names not found. Run setup-azure.sh first, or set API_APP_NAME / WEB_APP_NAME."
  exit 1
fi

echo "Resource group: $RESOURCE_GROUP"
echo "API app:        $API_APP_NAME"
echo "Web app:        $WEB_APP_NAME"
echo

command -v dotnet >/dev/null || { echo "ERROR: dotnet SDK not found."; exit 1; }
command -v az     >/dev/null || { echo "ERROR: azure CLI not found.";  exit 1; }
command -v zip    >/dev/null || { echo "ERROR: 'zip' not found.";       exit 1; }

PUBLISH_ROOT="$(pwd)/publish"
rm -rf "$PUBLISH_ROOT" && mkdir -p "$PUBLISH_ROOT"

echo "Publishing API…"
dotnet publish src/Catalog.Api/Catalog.Api.csproj \
  -c Release -o "$PUBLISH_ROOT/api" \
  --no-self-contained -p:UseAppHost=false

echo "Publishing Web…"
dotnet publish src/Catalog.Web/Catalog.Web.csproj \
  -c Release -o "$PUBLISH_ROOT/web" \
  --no-self-contained -p:UseAppHost=false

echo "Zipping…"
( cd "$PUBLISH_ROOT/api" && zip -rq "$PUBLISH_ROOT/api.zip" . )
( cd "$PUBLISH_ROOT/web" && zip -rq "$PUBLISH_ROOT/web.zip" . )

echo "Deploying API → $API_APP_NAME"
az webapp deploy --resource-group "$RESOURCE_GROUP" --name "$API_APP_NAME" \
  --src-path "$PUBLISH_ROOT/api.zip" --type zip

echo "Deploying Web → $WEB_APP_NAME"
az webapp deploy --resource-group "$RESOURCE_GROUP" --name "$WEB_APP_NAME" \
  --src-path "$PUBLISH_ROOT/web.zip" --type zip

API_HOST=$(az webapp show -g "$RESOURCE_GROUP" -n "$API_APP_NAME" --query defaultHostName -o tsv)
WEB_HOST=$(az webapp show -g "$RESOURCE_GROUP" -n "$WEB_APP_NAME" --query defaultHostName -o tsv)

cat <<EOF

──────────────────────────────────────────────────────────
  Published.

  API:  https://$API_HOST
  Web:  https://$WEB_HOST

  First request will be slow (cold start + catalog imports).
  Tail logs:  az webapp log tail -g $RESOURCE_GROUP -n $API_APP_NAME
──────────────────────────────────────────────────────────
EOF
