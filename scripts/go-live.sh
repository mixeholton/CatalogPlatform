#!/usr/bin/env bash
# ─────────────────────────────────────────────────────────────────────
# go-live.sh — One-command guided deploy of Catalog Platform to Azure.
#
# Walks you through every stage from GOING-LIVE.md.
# Safe to interrupt and resume — every stage is idempotent.
#
# Usage:
#   ./scripts/go-live.sh                        # full guided flow
#   ./scripts/go-live.sh --domain duckamentory.com
#   ./scripts/go-live.sh --skip-domain          # use *.azurewebsites.net
#   ./scripts/go-live.sh --resume               # skip ahead
#
# Tested with bash 4+ on Git Bash (Windows), WSL, macOS, Linux.
# ─────────────────────────────────────────────────────────────────────

# IMPORTANT: NO `set -e` or `set -u` — Git Bash + some bash 4.x versions
# silently exit on read errors / unset vars. We handle errors explicitly.
set -o pipefail

# ── Window-stays-open trap (especially helps Git Bash on Windows) ──
LOG_FILE="$HOME/.catalog-go-live.log"
echo "── go-live.sh run started at $(date) ──" > "$LOG_FILE"

cleanup_exit() {
  local rc=$?
  if [[ $rc -ne 0 ]]; then
    echo
    echo "────────────────────────────────────────────────"
    echo "Script exited with code $rc"
    echo "Full log:  $LOG_FILE"
    echo "────────────────────────────────────────────────"
    echo
    # Only pause if we have an interactive terminal
    if [[ -t 0 ]]; then
      echo "Press Enter to close this window..."
      read -r _stash || true
    fi
  fi
}
trap cleanup_exit EXIT

# ── Visual helpers ──────────────────────────────────────────────────
if [[ -t 1 ]]; then
  C_RESET=$'\033[0m'; C_BOLD=$'\033[1m'; C_DIM=$'\033[2m'
  C_BLUE=$'\033[34m'; C_GREEN=$'\033[32m'; C_YELLOW=$'\033[33m'; C_RED=$'\033[31m'
else
  C_RESET=''; C_BOLD=''; C_DIM=''; C_BLUE=''; C_GREEN=''; C_YELLOW=''; C_RED=''
fi

stage()   { echo; echo "${C_BOLD}${C_BLUE}=== $* ===${C_RESET}"; echo; echo "[STAGE] $*" >> "$LOG_FILE"; }
step()    { echo "${C_BOLD}>${C_RESET} $*"; echo "[STEP] $*" >> "$LOG_FILE"; }
ok()      { echo "${C_GREEN}OK${C_RESET}  $*"; }
warn()    { echo "${C_YELLOW}!!${C_RESET}  $*"; }
err()     { echo "${C_RED}XX${C_RESET}  $*" >&2; echo "[ERR] $*" >> "$LOG_FILE"; }

# Read input that tolerates Git Bash quirks. Always returns 0.
ask() {
  local prompt_msg="$1"
  local default_val="${2:-}"
  local result
  echo -n "${C_BOLD}?${C_RESET} $prompt_msg "
  if ! read -r result; then
    # EOF or read error — fall back to default
    result="$default_val"
  fi
  echo "${result:-$default_val}"
}

pause_for_user() {
  local msg="${1:-Press Enter to continue, Ctrl-C to abort...}"
  echo -n "${C_BOLD}?${C_RESET} $msg "
  read -r _stash || true   # Tolerate EOF
}

confirm() {
  local msg="$1"
  local default_val="${2:-y}"
  local hint
  if [[ "$default_val" == "y" ]]; then hint="[Y/n]"; else hint="[y/N]"; fi
  while true; do
    echo -n "${C_BOLD}?${C_RESET} $msg $hint "
    local reply
    if ! read -r reply; then
      reply="$default_val"
    fi
    reply="${reply:-$default_val}"
    case "$reply" in
      [Yy]*) return 0;;
      [Nn]*) return 1;;
      *)     warn "Please answer y or n.";;
    esac
  done
}

# ── Defaults & arg parsing ──────────────────────────────────────────
DOMAIN=""
SKIP_DOMAIN=false
RESUME=false
RESOURCE_GROUP="${RESOURCE_GROUP:-rg-catalog-dev}"
LOCATION="${LOCATION:-westeurope}"

while [[ $# -gt 0 ]]; do
  case "${1:-}" in
    --domain)
      DOMAIN="${2:-}"
      if [[ -z "$DOMAIN" ]]; then err "--domain requires a value"; exit 1; fi
      shift 2;;
    --skip-domain)
      SKIP_DOMAIN=true; shift;;
    --resume)
      RESUME=true; shift;;
    --rg|--resource-group)
      RESOURCE_GROUP="${2:-}"
      if [[ -z "$RESOURCE_GROUP" ]]; then err "--rg requires a value"; exit 1; fi
      shift 2;;
    --location)
      LOCATION="${2:-}"
      if [[ -z "$LOCATION" ]]; then err "--location requires a value"; exit 1; fi
      shift 2;;
    -h|--help)
      grep '^# ' "$0" | sed 's/^# \?//' | head -n 16
      exit 0;;
    *)
      err "Unknown arg: $1"
      exit 1;;
  esac
done

ROOT_DIR=$( cd -- "$( dirname -- "${BASH_SOURCE[0]}" )/.." &> /dev/null && pwd )
cd "$ROOT_DIR" || { err "Could not cd into project root: $ROOT_DIR"; exit 1; }

echo "[INFO] root: $ROOT_DIR" >> "$LOG_FILE"
echo "[INFO] domain: $DOMAIN" >> "$LOG_FILE"
echo "[INFO] skip-domain: $SKIP_DOMAIN" >> "$LOG_FILE"
echo "[INFO] resume: $RESUME" >> "$LOG_FILE"
echo "[INFO] rg: $RESOURCE_GROUP" >> "$LOG_FILE"
echo "[INFO] location: $LOCATION" >> "$LOG_FILE"

# ── Welcome ──────────────────────────────────────────────────────────
clear 2>/dev/null || true
cat <<WELCOME
${C_BOLD}Catalog Platform -- guided deployment to Azure${C_RESET}

This script walks you through everything in GOING-LIVE.md.

Manual steps you'll do during this run:
  - Sign in to Azure (browser opens)
  - Buy a domain at Cloudflare (only if you don't already own one)
  - Paste 4 DNS records at Cloudflare

Everything else is automated. ~30 minutes total.

Log file: $LOG_FILE
You can interrupt with Ctrl-C and resume with --resume.

WELCOME
pause_for_user "Press Enter to begin (Ctrl-C to abort)..."

# ────────────────────────────────────────────────────────────────────
# STAGE 1 — Prerequisites
# ────────────────────────────────────────────────────────────────────
stage "1/7  Verifying prerequisites"

REQUIRED_TOOLS_NAMES="az dotnet jq curl zip"
REQUIRED_TOOLS_HINTS="az:Azure_CLI(https://aka.ms/azcli) dotnet:.NET_8_SDK(https://dotnet.microsoft.com/download) jq:JSON_parser(apt_install_jq) curl:built-in_on_Win10+ zip:install_via_package_manager"

missing=0
for tool in $REQUIRED_TOOLS_NAMES; do
  if command -v "$tool" >/dev/null 2>&1; then
    ok "$tool found at $(command -v "$tool")"
    echo "[OK] $tool at $(command -v "$tool")" >> "$LOG_FILE"
  else
    err "$tool MISSING"
    missing=$((missing + 1))
  fi
done

# dig is nice but not required — used for DNS verification
if command -v dig >/dev/null 2>&1; then
  ok "dig found (will be used for DNS checks)"
else
  warn "dig not found — DNS verification will skip (install dnsutils / bind-tools to enable)"
fi

if [[ $missing -gt 0 ]]; then
  err "Install the missing tools first, then re-run this script."
  err "Hints:"
  err "  az      → https://aka.ms/azcli"
  err "  dotnet  → https://dotnet.microsoft.com/download (need 8.0+)"
  err "  jq      → apt install jq / brew install jq / choco install jq"
  err "  zip     → usually preinstalled; on Git Bash for Windows it's part of msys"
  exit 1
fi

dotnet_version=$(dotnet --version 2>/dev/null || echo "0.0.0")
case "$dotnet_version" in
  8.*|9.*) ok ".NET $dotnet_version detected";;
  *)
    warn "dotnet $dotnet_version detected -- this project targets net8.0"
    if ! confirm "Continue anyway?" "n"; then exit 1; fi
    ;;
esac

ok "All prerequisites met."

# ────────────────────────────────────────────────────────────────────
# STAGE 2 — Azure sign-in
# ────────────────────────────────────────────────────────────────────
stage "2/7  Signing in to Azure"

if az account show >/dev/null 2>&1; then
  current_sub=$(az account show --query name -o tsv 2>/dev/null || echo "")
  ok "Already signed in: ${C_BOLD}${current_sub:-(unknown)}${C_RESET}"
  if ! confirm "Use this subscription?" "y"; then
    az account list --query "[].{Name:name, ID:id}" -o table
    sub_choice=$(ask "Subscription name or ID:")
    if ! az account set --subscription "$sub_choice"; then
      err "Could not switch subscription."
      exit 1
    fi
    new_sub=$(az account show --query name -o tsv)
    ok "Switched to: $new_sub"
  fi
else
  step "Opening browser for az login..."
  if ! az login; then
    err "Sign-in failed. Try 'az login' manually first, then re-run."
    exit 1
  fi
  user_email=$(az account show --query user.name -o tsv 2>/dev/null || echo "")
  ok "Signed in as ${user_email:-(unknown)}"
fi

# ────────────────────────────────────────────────────────────────────
# STAGE 3 — Domain choice
# ────────────────────────────────────────────────────────────────────
stage "3/7  Domain"

if [[ "$SKIP_DOMAIN" == "true" ]]; then
  ok "Skipping custom domain -- site will live at *.azurewebsites.net"
  DOMAIN=""
elif [[ -z "$DOMAIN" ]]; then
  cat <<DOMHELP
You can deploy now to Azure-assigned URLs (free, no domain needed):
   https://catalog-web-<random>.azurewebsites.net

Or use a custom domain you own -- like duckamentory.com -- which gives
you a real URL plus free auto-renewing HTTPS.

If you don't own a domain yet:
  1. Open https://dash.cloudflare.com -> Domain Registration -> Register Domains
  2. Buy duckamentory.com (around \$10/year, sold at cost)
  3. Come back here and enter the domain below

DOMHELP
  DOMAIN=$(ask "Domain (e.g. duckamentory.com), or 'skip' for Azure URLs:")
  if [[ "$DOMAIN" == "skip" ]] || [[ -z "$DOMAIN" ]]; then
    SKIP_DOMAIN=true
    DOMAIN=""
    ok "Will use Azure URLs only."
  fi
fi

WEB_HOSTNAME=""
API_HOSTNAME=""
if [[ -n "$DOMAIN" ]]; then
  WEB_HOSTNAME="$DOMAIN"
  API_HOSTNAME="api.$DOMAIN"
  ok "Web will live at: ${C_BOLD}https://$WEB_HOSTNAME${C_RESET}"
  ok "API will live at: ${C_BOLD}https://$API_HOSTNAME${C_RESET}"
fi

# ────────────────────────────────────────────────────────────────────
# STAGE 4 — Provision
# ────────────────────────────────────────────────────────────────────
stage "4/7  Provisioning Azure infrastructure"

if [[ "$RESUME" == "true" ]] && [[ -f deploy.outputs.json ]]; then
  ok "Found deploy.outputs.json -- skipping provisioning (omit --resume to redeploy)"
else
  step "Running setup-azure.sh (2-4 minutes)..."
  if ! ./scripts/setup-azure.sh --rg "$RESOURCE_GROUP" --location "$LOCATION"; then
    err "Provisioning failed. See output above."
    exit 1
  fi
fi

if [[ ! -f deploy.outputs.json ]]; then
  err "deploy.outputs.json missing -- provisioning didn't complete."
  exit 1
fi

API_NAME=$(jq -r '.apiAppName.value' deploy.outputs.json)
WEB_NAME=$(jq -r '.webAppName.value' deploy.outputs.json)
API_DEFAULT_URL=$(jq -r '.apiDefaultUrl.value' deploy.outputs.json)
WEB_DEFAULT_URL=$(jq -r '.webDefaultUrl.value' deploy.outputs.json)
WEB_INBOUND_IP=$(jq -r '.webInboundIp.value' deploy.outputs.json)
API_VERIFY_ID=$(jq -r '.apiCustomDomainVerificationId.value' deploy.outputs.json)
WEB_VERIFY_ID=$(jq -r '.webCustomDomainVerificationId.value' deploy.outputs.json)
API_DEFAULT_HOST="${API_DEFAULT_URL#https://}"

ok "Provisioned: $API_NAME and $WEB_NAME"

# ────────────────────────────────────────────────────────────────────
# STAGE 5 — Publish
# ────────────────────────────────────────────────────────────────────
stage "5/7  Publishing code"

step "Running publish-azure.sh (2-3 minutes)..."
if ! ./scripts/publish-azure.sh; then
  err "Publish failed."
  exit 1
fi

step "Waiting for site (up to 90s)..."
healthy=false
for i in 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25 26 27 28 29 30; do
  if curl -ksSf "$API_DEFAULT_URL/health" >/dev/null 2>&1; then
    healthy=true
    break
  fi
  echo -n "."
  sleep 3
done
echo

if [[ "$healthy" == "true" ]]; then
  ok "API is healthy."
else
  warn "API didn't respond to /health within 90s. Cold start can be slow."
  warn "Tail logs:  az webapp log tail -g $RESOURCE_GROUP -n $API_NAME"
fi

echo
ok "Your site is live at:"
echo "   ${C_BOLD}$WEB_DEFAULT_URL${C_RESET}"
echo

if [[ "$SKIP_DOMAIN" == "true" ]]; then
  cat <<DONE_NOTDOMAIN

${C_GREEN}${C_BOLD}Done! Skipping custom domain.${C_RESET}

To add a custom domain later: re-run with --domain duckamentory.com

Sign in:    admin@catalog.local / Admin#12345
2FA code is in API log stream:
   az webapp log tail -g $RESOURCE_GROUP -n $API_NAME

DONE_NOTDOMAIN
  exit 0
fi

# ────────────────────────────────────────────────────────────────────
# STAGE 6 — DNS records
# ────────────────────────────────────────────────────────────────────
stage "6/7  DNS records (manual step at Cloudflare)"

cat <<DNS
The site works at the Azure URL. To use ${C_BOLD}$DOMAIN${C_RESET}, paste these 4
records into Cloudflare:

  ${C_DIM}https://dash.cloudflare.com -> $DOMAIN -> DNS -> Records${C_RESET}

  +-----------------------------------------------------------------+
  |  TYPE   NAME          CONTENT                                   |
  +-----------------------------------------------------------------+
  |  A      @             $WEB_INBOUND_IP
  |  TXT    asuid         $WEB_VERIFY_ID
  |  CNAME  api           $API_DEFAULT_HOST
  |  TXT    asuid.api     $API_VERIFY_ID
  +-----------------------------------------------------------------+

${C_YELLOW}!! Critical${C_RESET}: For the A and CNAME records, click the orange cloud
   icon so it turns ${C_BOLD}grey${C_RESET} ('DNS only'). Otherwise Cloudflare's proxy
   blocks Azure's cert provisioning in the next step.

   (TXT records have no toggle -- always fine as-is.)

DNS
pause_for_user "Once all 4 records are saved at Cloudflare, press Enter..."

# Poll DNS
step "Checking DNS propagation (up to 10 minutes)..."

dns_ok=false
apex_result=""
api_result=""

if command -v dig >/dev/null 2>&1; then
  for attempt in 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25 26 27 28 29 30 31 32 33 34 35 36 37 38 39 40 41 42 43 44 45 46 47 48 49 50 51 52 53 54 55 56 57 58 59 60; do
    apex_result=$(dig "$DOMAIN" +short 2>/dev/null | head -1)
    api_result=$(dig "$API_HOSTNAME" +short 2>/dev/null | head -1)

    if [[ -n "$apex_result" ]] && [[ -n "$api_result" ]]; then
      dns_ok=true
      break
    fi

    if (( attempt % 5 == 0 )); then
      echo "  Waiting... (apex='${apex_result:-none}', api='${api_result:-none}')"
    else
      echo -n "."
    fi
    sleep 10
  done
  echo

  if [[ "$dns_ok" == "true" ]]; then
    ok "DNS resolves: apex=$apex_result, api=$api_result"
  else
    warn "DNS hasn't propagated yet."
    if ! confirm "Try binding anyway?" "n"; then
      echo "Re-run with --resume once DNS is ready."
      exit 1
    fi
  fi
else
  warn "dig not available -- skipping DNS check. Hope it's ready!"
fi

# ────────────────────────────────────────────────────────────────────
# STAGE 7 — Bind + HTTPS
# ────────────────────────────────────────────────────────────────────
stage "7/7  Binding domain + provisioning HTTPS"

step "Re-running setup-azure.sh with --with-domain (2-3 minutes)..."

if ! ./scripts/setup-azure.sh --with-domain \
       --rg "$RESOURCE_GROUP" \
       --location "$LOCATION" \
       --web-hostname "$WEB_HOSTNAME" \
       --api-hostname "$API_HOSTNAME"; then
  err "Domain binding failed."
  cat <<RETRY

Most common causes:
  - DNS isn't fully propagated yet -- wait 5 minutes and retry:
      ./scripts/go-live.sh --domain $DOMAIN --resume
  - A or CNAME records still orange-cloud at Cloudflare
  - TXT records have wrong values (recompare with the table above)

RETRY
  exit 1
fi

# ────────────────────────────────────────────────────────────────────
# Done
# ────────────────────────────────────────────────────────────────────
echo
echo "${C_GREEN}${C_BOLD}═══════════════════════════════════════════════════════${C_RESET}"
echo "${C_GREEN}${C_BOLD}                   You're live!${C_RESET}"
echo "${C_GREEN}${C_BOLD}═══════════════════════════════════════════════════════${C_RESET}"
echo
echo "  Web:     ${C_BOLD}https://$WEB_HOSTNAME${C_RESET}"
echo "  API:     ${C_BOLD}https://$API_HOSTNAME${C_RESET}"
echo
echo "  Sign in: ${C_BOLD}admin@catalog.local${C_RESET} / ${C_BOLD}Admin#12345${C_RESET}"
echo "  2FA code lands in the API log stream:"
echo "     az webapp log tail -g $RESOURCE_GROUP -n $API_NAME"
echo

# Try opening browser
opener=""
if command -v xdg-open >/dev/null 2>&1; then opener=xdg-open
elif command -v open >/dev/null 2>&1; then opener=open
elif command -v start >/dev/null 2>&1; then opener=start
fi

if [[ -n "$opener" ]]; then
  if confirm "Open https://$WEB_HOSTNAME in your browser now?" "y"; then
    "$opener" "https://$WEB_HOSTNAME" >/dev/null 2>&1 &
  fi
fi

echo
echo "${C_DIM}To tear everything down later:${C_RESET}"
echo "${C_DIM}   az group delete --name $RESOURCE_GROUP --yes${C_RESET}"
echo
echo "[DONE]" >> "$LOG_FILE"

# Explicit zero exit so the trap doesn't fire as if there were an error.
exit 0
