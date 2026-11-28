
# Smart Campus Service Portal

A web-based campus service management system built using ASP.NET Core 8 and SQLite.

## Features

- Dashboard with request statistics
- Submit service requests
- View all requests
- Update request status
- Delete requests
- REST API integration
- SQLite database

## Tech Stack

- C#
- ASP.NET Core 8
- Entity Framework Core
- SQLite
- HTML & CSS

## Run Locally

```bash
dotnet restore
dotnet run
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/requests` | Get all requests |
| GET | `/api/requests/{id}` | Get request by ID |
| POST | `/api/requests` | Create a request |

## Author

**Krishna Popat**
