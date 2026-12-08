# Atlas API

Atlas is an ASP.NET Core learning project for managing customers. It supports listing, searching, creating, updating, and deleting customers through a REST API. The app starts with sample customers and stores changes in memory until it restarts. The API is intended for local development and runs without authentication.

## Run locally

Install the .NET 10 SDK, then run this command from the repository root:

```sh
dotnet run --project src/Atlas.Api/Atlas.Api.csproj --launch-profile http
```

The API listens at `http://localhost:5047`. In Development, the OpenAPI document is available at `http://localhost:5047/openapi/v1.json`.

## Customer endpoints

| Method | Path | Description |
| --- | --- | --- |
| `GET` | `/api/customers` | List all customers |
| `GET` | `/api/customers/{id}` | Get a customer by ID |
| `GET` | `/api/customers/search?name=alice` | Search by a case-insensitive name substring |
| `POST` | `/api/customers` | Create a customer |
| `PUT` | `/api/customers/{id}` | Update a customer's name and email |
| `DELETE` | `/api/customers/{id}` | Delete a customer |

To create a customer, send a JSON body with `name` and `email`. Updates use the same fields.

```sh
curl -i http://localhost:5047/api/customers \
  -H 'Content-Type: application/json' \
  -d '{"name":"Charlie","email":"charlie@example.com"}'
```

You can also try the customer requests in [Atlas.Api.http](src/Atlas.Api/Atlas.Api.http).
