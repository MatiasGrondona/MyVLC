Branch reference for repositories exposing HTTP endpoints, GraphQL schemas, or CLI commands.

## Extraction

Scan route definitions, controllers, GraphQL type/resolver definitions, and CLI command registrations. Record the full path/command, HTTP method or operation type, middleware/auth guards, request/response payload types, and handler `moduleId`.

## Schema extension

Add to `REPO_DATA` and append `"api"` to `meta.branches`:

```json
{
  "api": {
    "endpoints": [
      {
        "id": "",
        "protocol": "http|graphql|cli",
        "method": "GET|POST|PUT|DELETE|QUERY|MUTATION|COMMAND",
        "path": "",
        "auth": "",
        "middleware": [],
        "handlerModuleId": "",
        "summary": ""
      }
    ]
  }
}
```

## View: API & Route Map

- Add an **API & Routes** tab to the navigation bar.
- Render a searchable table filterable by `protocol`, `method`, and `auth` requirement, displaying middleware chains as ordered badges and linking each row to its handler module in the detail drawer.
