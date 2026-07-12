#!/usr/bin/env bash
# ─────────────────────────────────────────────────────────────────────
# test-e2e.sh — Run Playwright E2E tests against the local dev server.
#
# What it does:
#   1. Starts Catalog.Api in the background on https://localhost:5443
#   2. Starts Catalog.Web in the background on https://localhost:5444
#   3. Waits for both /health endpoints to respond
#   4. Sets RunE2E=true and runs the Catalog.E2ETests project
#   5. Kills both background processes on exit (success or failure)
#
# Prereqs:
#   • .NET 8 SDK
#   • Playwright browsers installed (run once: pwsh -c "dotnet build && dotnet test --filter Category=___noop___" then `pwsh bin/.../playwright.ps1 install --with-deps`)
#     — actually easiest: cd tests/Catalog.E2ETests && dotnet build && pwsh bin/Debug/net8.0/playwright.ps1 install
#
# Override URLs via env vars if needed:
#   CATALOG_API_URL  (default https://localhost:5443)
#   CATALOG_WEB_URL  (default https://localhost:5444)
#
# Run the browser visibly: HEADED=1 ./scripts/test-e2e.sh
# ─────────────────────────────────────────────────────────────────────
set -uo pipefail

ROOT_DIR=$( cd -- "$( dirname -- "${BASH_SOURCE[0]}" )/.." &> /dev/null && pwd )
cd "$ROOT_DIR"

API_URL="${CATALOG_API_URL:-https://localhost:5443}"
WEB_URL="${CATALOG_WEB_URL:-https://localhost:5444}"

API_LOG="$(pwd)/test-e2e-api.log"
WEB_LOG="$(pwd)/test-e2e-web.log"

API_PID=
WEB_PID=

cleanup() {
  echo
  echo "Stopping background processes…"
  [[ -n "$API_PID" ]] && kill "$API_PID" 2>/dev/null && wait "$API_PID" 2>/dev/null
  [[ -n "$WEB_PID" ]] && kill "$WEB_PID" 2>/dev/null && wait "$WEB_PID" 2>/dev/null
  echo "API log: $API_LOG"
  echo "Web log: $WEB_LOG"
}
trap cleanup EXIT INT TERM

echo "==> Starting Catalog.Api on $API_URL"
ASPNETCORE_URLS="$API_URL" dotnet run --project src/Catalog.Api --no-launch-profile > "$API_LOG" 2>&1 &
API_PID=$!
echo "    PID $API_PID, log → $API_LOG"

echo "==> Starting Catalog.Web on $WEB_URL"
ASPNETCORE_URLS="$WEB_URL" dotnet run --project src/Catalog.Web --no-launch-profile > "$WEB_LOG" 2>&1 &
WEB_PID=$!
echo "    PID $WEB_PID, log → $WEB_LOG"

echo "==> Waiting for /health on both apps (up to 60s)…"
for i in $(seq 1 60); do
  api_ok=0; web_ok=0
  curl -ksSf "$API_URL/health" >/dev/null 2>&1 && api_ok=1
  curl -ksSf "$WEB_URL/"       >/dev/null 2>&1 && web_ok=1
  [[ $api_ok -eq 1 && $web_ok -eq 1 ]] && { echo "    Both up after ${i}s."; break; }
  if ! kill -0 "$API_PID" 2>/dev/null; then echo "API exited early. Tail of log:"; tail -30 "$API_LOG"; exit 1; fi
  if ! kill -0 "$WEB_PID" 2>/dev/null; then echo "Web exited early. Tail of log:"; tail -30 "$WEB_LOG"; exit 1; fi
  sleep 1
done

if ! curl -ksSf "$API_URL/health" >/dev/null 2>&1; then
  echo "API never became healthy. Tail:"; tail -50 "$API_LOG"; exit 1
fi

echo "==> Running Playwright tests"
RunE2E=true \
  CATALOG_API_URL="$API_URL" \
  CATALOG_WEB_URL="$WEB_URL" \
  dotnet test tests/Catalog.E2ETests --configuration Release --logger "console;verbosity=normal"
TEST_RC=$?

echo
echo "Exit code: $TEST_RC"
exit $TEST_RC
