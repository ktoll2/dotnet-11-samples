# unions-across-the-wire

C# 15 union types in an ASP.NET Core Minimal API: returning them from endpoints, reading them from request bodies, and what OpenAPI generates for them.

## What it shows

A union is easy to send and harder to receive.

| Endpoint | What it shows |
|---|---|
| `GET /products/{id}/raw` | Returns a `ProductLookup` directly. The response is always `200` with the bare case value, so a client cannot tell "not found" from "forbidden". |
| `GET /products/{id}` | Maps each case to its own status code (`200`, `403`, `404`) with a `switch`. |
| `POST /identifiers` | Reads an `Identifier(int, string, Product)` from the body. A number and an object work. A string fails. |
| `POST /lookups` | Reads a `ProductLookup` from the body. Fails, because `ProductNotFound` and `ProductForbidden` have the same JSON shape. |
| `POST /lookups/tagged` | Reads a `TaggedProductLookup`, which has a type classifier that picks the case from a `"type"` property. Works. |
| `GET /openapi/v1.json` | The generated OpenAPI document. |

### Why the string fails

`"abc"` is rejected because ASP.NET Core's JSON defaults allow numbers to be read from JSON strings. A JSON string can then be either the `int` case or the `string` case, which is ambiguous. With plain `JsonSerializer` defaults the same union reads `"abc"` fine (see the `unions` sample). I confirmed in `System.Text.Json` that setting `NumberHandling` to `Strict` on top of the web defaults makes it work. I did not try that setting inside this API.

### The type classifier

When cases cannot be told apart by JSON token type or property names, you tell System.Text.Json how to choose. `TaggedLookupClassifier` derives from `JsonTypeClassifierFactory<TaggedProductLookup>`, looks at a `"type"` property and returns the case type. It is attached to the union with:

```csharp
[JsonUnion(TypeClassifier = typeof(TaggedLookupClassifier))]
public union TaggedProductLookup(Product, ProductNotFound, ProductForbidden);
```

### OpenAPI

The generated document is OpenAPI 3.2.0, and a union becomes an `anyOf` over its cases:

```json
{"type":"object","anyOf":[{"$ref":"#/components/schemas/Product"},{"$ref":"#/components/schemas/ProductNotFound"},{"$ref":"#/components/schemas/ProductForbidden"}]}
```

Returning `IResult` from the status-code endpoint hides the types from OpenAPI, so `GET /products/{id}` declares them with `.Produces<T>(status)`.

## Requirements

- .NET SDK 11.0 or later
- `make` and `curl` for the demo (`jq` is optional and prints the OpenAPI details)

## Run it

```bash
make demo
```

This builds the app, starts it on port 5199, calls each endpoint with `curl`, prints the results and stops the app. Expected output:

```text
Returning the union directly (always 200, bare case value):
GET /products/1/raw 
  -> {"id":1,"name":"Keyboard"} [HTTP 200]
GET /products/2/raw 
  -> {"id":2} [HTTP 200]

Mapping each case to a status code:
GET /products/1 
  -> {"id":1,"name":"Keyboard"} [HTTP 200]
GET /products/2 
  -> {"id":2} [HTTP 403]
GET /products/3 
  -> {"id":3} [HTTP 404]

Reading a union from a request body:
POST /identifiers 42
  -> number 42 [HTTP 200]
POST /identifiers {"id":1,"name":"Keyboard"}
  -> product Keyboard [HTTP 200]
POST /identifiers "abc"
  ->  [HTTP 400]
POST /lookups {"id":1,"name":"Keyboard"}
  ->  [HTTP 400]

With a type classifier:
POST /lookups/tagged {"type":"product","id":1,"name":"Keyboard"}
  -> product Keyboard [HTTP 200]
POST /lookups/tagged {"type":"notFound","id":7}
  -> not found 7 [HTTP 200]
POST /lookups/tagged {"type":"forbidden","id":2}
  -> forbidden 2 [HTTP 200]
POST /lookups/tagged {"type":"bogus","id":2}
  ->  [HTTP 400]

OpenAPI:
  openapi version:     3.2.0
  ProductLookup:       {"type":"object","anyOf":[{"$ref":"#/components/schemas/Product"},{"$ref":"#/components/schemas/ProductNotFound"},{"$ref":"#/components/schemas/ProductForbidden"}]}
  GET /products/{id}:  responses ["200","403","404"]
```

The `400` responses have an empty body because the app runs in the Production environment. In Development you would get a developer exception page with the `JsonException` message, such as "JSON value type 'Object' is ambiguous for union type 'ProductLookup'".

## Run it yourself

```bash
make run
```

This starts the app on `http://localhost:5199` and keeps it running. Send requests with the `requests.http` file (VS Code REST Client or Rider), or with `curl`:

```bash
curl -i http://localhost:5199/products/2
curl -i -X POST -H 'Content-Type: application/json' -d '{"type":"notFound","id":7}' http://localhost:5199/lookups/tagged
```

Change the port with `make run PORT=8080`. Stop the app with Ctrl+C.

## Build output

Output goes to `artifacts/` in this folder, which is git-ignored and excluded from compilation in the csproj.
