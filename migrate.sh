#!/usr/bin/env bash
# migrate.sh — convenience wrapper around `dotnet ef`.
#
# Usage:
#   ./migrate.sh add <Name>     create a new migration
#   ./migrate.sh update [name]  apply migrations (optionally to a specific one)
#   ./migrate.sh remove         drop the most recent un-applied migration
#   ./migrate.sh script         emit an idempotent SQL script to migrate.sql
#   ./migrate.sh list           list migrations and which are applied

set -euo pipefail

PROJECT="src/Catalog.Infrastructure"
STARTUP="src/Catalog.Api"

cmd="${1:-help}"
shift || true

case "$cmd" in
  add)
    name="${1:?usage: ./migrate.sh add <Name>}"
    dotnet ef migrations add "$name" -p "$PROJECT" -s "$STARTUP"
    ;;
  update)
    target="${1:-}"
    if [[ -n "$target" ]]; then
      dotnet ef database update "$target" -p "$PROJECT" -s "$STARTUP"
    else
      dotnet ef database update -p "$PROJECT" -s "$STARTUP"
    fi
    ;;
  remove)
    dotnet ef migrations remove -p "$PROJECT" -s "$STARTUP"
    ;;
  script)
    dotnet ef migrations script -p "$PROJECT" -s "$STARTUP" -o migrate.sql --idempotent
    echo "Wrote migrate.sql"
    ;;
  list)
    dotnet ef migrations list -p "$PROJECT" -s "$STARTUP"
    ;;
  *)
    cat <<EOF
migrate.sh — wrapper around dotnet ef.

  ./migrate.sh add <Name>     create a new migration
  ./migrate.sh update [name]  apply migrations (optionally up to a specific one)
  ./migrate.sh remove         drop the most recent un-applied migration
  ./migrate.sh script         emit an idempotent SQL script to migrate.sql
  ./migrate.sh list           list migrations and which are applied
EOF
    exit 1
    ;;
esac
