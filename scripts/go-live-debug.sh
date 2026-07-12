#!/usr/bin/env bash
# Debug version of go-live.sh. Logs every check and pause.

set +e   # never auto-exit on error
set -x   # print each command before running it

echo
echo "── go-live-debug.sh ──"
echo "Shell:  $0  ($BASH_VERSION)"
echo "Pwd:    $PWD"
echo "Script: ${BASH_SOURCE[0]}"
echo

# Tool check
for tool in az dotnet jq curl dig zip; do
  if command -v "$tool" >/dev/null 2>&1; then
    echo "  $tool: $(command -v $tool)"
  else
    echo "  $tool: NOT FOUND"
  fi
done

echo
echo "── Read test ──"
echo -n "Type anything and press Enter: "
read -r reply
echo "You typed: '$reply' (length: ${#reply})"

echo
echo "── 'az account show' test ──"
az account show
echo "  exit code: $?"

echo
echo "── Done ──"
echo -n "Press Enter to close: "
read -r _
echo "If you saw all that, your environment is OK."
