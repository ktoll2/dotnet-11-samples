#!/usr/bin/env bash
# Builds the sample, starts it, calls each endpoint with curl, prints the
# results and stops the app. Requires dotnet, curl and (for the OpenAPI part) jq.
set -eu

PORT="${PORT:-5199}"
ARTIFACTS="${ARTIFACTS:-artifacts}"
BASE="http://localhost:${PORT}"
DLL="${ARTIFACTS}/demo/bin/unions-across-the-wire/debug/unions-across-the-wire.dll"

dotnet build --artifacts-path "${ARTIFACTS}/demo" --nologo -v quiet > /dev/null
dotnet "${DLL}" --urls "${BASE}" > "${ARTIFACTS}/demo-server.log" 2>&1 &
SERVER_PID=$!
trap 'kill "${SERVER_PID}" 2> /dev/null || true' EXIT

for _ in $(seq 1 30); do
  if curl -s -o /dev/null "${BASE}/openapi/v1.json"; then
    break
  fi
  sleep 1
done

# call METHOD PATH [JSON_BODY]
call() {
  local method="$1" path="$2" body="${3-}" out
  if [ -n "${body}" ]; then
    out="$(curl -s -w ' [HTTP %{http_code}]' -X "${method}" -H 'Content-Type: application/json' -d "${body}" "${BASE}${path}")"
  else
    out="$(curl -s -w ' [HTTP %{http_code}]' -X "${method}" "${BASE}${path}")"
  fi
  printf '%s %s %s\n  -> %s\n' "${method}" "${path}" "${body}" "${out}"
}

echo "Returning the union directly (always 200, bare case value):"
call GET /products/1/raw
call GET /products/2/raw

echo
echo "Mapping each case to a status code:"
call GET /products/1
call GET /products/2
call GET /products/3

echo
echo "Reading a union from a request body:"
call POST /identifiers '42'
call POST /identifiers '{"id":1,"name":"Keyboard"}'
call POST /identifiers '"abc"'
call POST /lookups '{"id":1,"name":"Keyboard"}'

echo
echo "With a type classifier:"
call POST /lookups/tagged '{"type":"product","id":1,"name":"Keyboard"}'
call POST /lookups/tagged '{"type":"notFound","id":7}'
call POST /lookups/tagged '{"type":"forbidden","id":2}'
call POST /lookups/tagged '{"type":"bogus","id":2}'

echo
echo "OpenAPI:"
if command -v jq > /dev/null; then
  DOC="$(curl -s "${BASE}/openapi/v1.json")"
  echo "  openapi version:     $(echo "${DOC}" | jq -r '.openapi')"
  echo "  ProductLookup:       $(echo "${DOC}" | jq -c '.components.schemas.ProductLookup')"
  echo "  GET /products/{id}:  responses $(echo "${DOC}" | jq -c '.paths["/products/{id}"].get.responses | keys')"
else
  echo "  (install jq to print the OpenAPI details)"
fi
