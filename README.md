# InventoryHub

A full-stack inventory app: a Blazor WebAssembly front-end calling a .NET 8 Minimal API.

## Structure
| Folder | Contents |
|--------|----------|
| `ClientApp` | Blazor WebAssembly front-end |
| `ServerApp` | Minimal API back-end |
| `Shared` | Models used by both |

## Run
Requires the .NET 8 SDK. Use two terminals from the repository root:

```bash
dotnet run --project ServerApp   # http://localhost:5100
dotnet run --project ClientApp   # http://localhost:5200
```

Then open http://localhost:5200/fetchproducts.

## API
`GET /api/productlist`

```json
[
  {
    "id": 1,
    "name": "Laptop",
    "price": 1200.50,
    "stock": 25,
    "category": { "id": 101, "name": "Electronics" }
  }
]
```

## Integration and performance
- CORS allows only the front-end origin, set in `ServerApp/appsettings.json`.
- The client handles connection failures, timeouts and invalid JSON.
- The server caches the product list for 5 minutes.
- The client also caches it for 5 minutes, so page navigation makes no repeat calls. **Refresh** skips the client cache.

See [REFLECTION.md](REFLECTION.md) for the reflective summary.
