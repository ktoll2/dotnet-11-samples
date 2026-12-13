#!/usr/bin/env bash
# Builds the sample, starts it, posts registrations with curl, then starts it
# again with an unreachable directory to show startup validation failing.
# Requires dotnet and curl.
set -eu

PORT="${PORT:-5197}"
ARTIFACTS="${ARTIFACTS:-artifacts}"
BASE="http://localhost:${PORT}"
DLL="${ARTIFACTS}/demo/bin/async-validation/debug/async-validation.dll"

dotnet build --artifacts-path "${ARTIFACTS}/demo" --nologo -v quiet > /dev/null
dotnet "${DLL}" --urls "${BASE}" > "${ARTIFACTS}/demo-server.log" 2>&1 &
SERVER_PID=$!
trap 'kill "${SERVER_PID}" 2> /dev/null || true' EXIT

for _ in $(seq 1 30); do
  if curl -s -o /dev/null -X POST "${BASE}/registrations"; then
    break
  fi
  sleep 1
done

# register JSON_BODY
register() {
  local body="$1" out
  out="$(curl -s -w ' [HTTP %{http_code}]' -X POST -H 'Content-Type: application/json' -d "${body}" "${BASE}/registrations")"
  printf 'POST /registrations %s\n  -> %s\n' "${body}" "${out}"
}

echo "A valid registration:"
register '{"email":"new@example.com","age":30}'

echo
echo "An async property rule (email already registered):"
register '{"email":"taken@example.com","age":30}'

echo
echo "Synchronous rules still apply:"
register '{"email":"not-an-email","age":30}'
register '{"email":"new@example.com","age":10}'

echo
echo "An async object rule (referrer must exist):"
register '{"email":"new@example.com","age":30,"referrer":"nobody@example.com"}'
register '{"email":"new@example.com","age":30,"referrer":"taken@example.com"}'

echo
echo "The object rule is skipped while a property rule fails:"
register '{"email":"taken@example.com","age":10,"referrer":"nobody@example.com"}'

kill "${SERVER_PID}" 2> /dev/null || true
wait "${SERVER_PID}" 2> /dev/null || true

echo
echo "Async startup validation (directory unreachable):"
STATUS=0
# An unhandled exception during startup aborts the process. Disable core dumps and
# hide the shell's "Aborted" notice so the demo output stays readable.
{
  (
    ulimit -c 0
    Directory__Endpoint="https://unreachable.example.com" exec timeout 30 dotnet "${DLL}" --urls "${BASE}"
  ) > "${ARTIFACTS}/demo-startup.log" 2>&1
} 2> /dev/null || STATUS=$?
EXCEPTION="$(grep -m1 -o 'OptionsValidationException' "${ARTIFACTS}/demo-startup.log" || echo '(exception not found)')"
MESSAGE="$(grep -m1 -o 'The directory at .*' "${ARTIFACTS}/demo-startup.log" || echo '(message not found)')"
echo "  exit code: ${STATUS} (the process aborted)"
echo "  ${EXCEPTION}: ${MESSAGE}"
