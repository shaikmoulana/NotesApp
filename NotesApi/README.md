# NotesApi — ASP.NET Core Web API

**GitHub Repository:** [https://github.com/shaikmoulana/NotesApp](https://github.com/shaikmoulana/NotesApp)

Part of the **NotesApp POC** — see the [root README](../README.md) for the full project overview.

---

## Description

NotesApi is an ASP.NET Core 9 REST API that provides CRUD operations for notes. It uses Entity Framework Core with a SQL Server backend and exposes a Swagger UI for easy testing during development.

## Tech Stack

- **ASP.NET Core 9**
- **Entity Framework Core 9** (SQL Server)
- **NSwag + Swagger UI** for API documentation

## Project Structure

```
NotesApi/
├── Controllers/
│   └── NotesController.cs      # REST endpoints
├── Data/
│   └── NotesDbContext.cs        # EF Core DbContext
├── Models/
│   └── Note.cs                  # Note entity
├── Services/
│   └── NotesService.cs          # Data access layer
├── Program.cs
└── appsettings.json             # Connection string
```

## API Endpoints

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/Notes` | Get all notes |
| `GET` | `/api/Notes/{id}` | Get note by ID |
| `POST` | `/api/Notes` | Create a note |
| `PUT` | `/api/Notes/{id}` | Update a note |
| `DELETE` | `/api/Notes/{id}` | Delete a note |

## Configuration

Set your SQL Server connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=<your-server>;Database=<db-name>;User Id=<user>;Password=<password>;TrustServerCertificate=True"
}
```

## Running

```bash
dotnet ef database update
dotnet run
```

Swagger UI: `http://localhost:5123/swagger`
