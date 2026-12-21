# NotesApp — .NET MAUI + ASP.NET Core REST API POC

**GitHub Repository:** [https://github.com/shaikmoulana/NotesApp](https://github.com/shaikmoulana/NotesApp)

---

## Description

This is a Proof of Concept (POC) demonstrating how to build a cross-platform mobile/desktop notes application using **.NET MAUI** as the front-end and **ASP.NET Core Web API** as the back-end. The app allows users to create, view, and delete notes — each note can include a title, text content, an optional image, and a creation timestamp. Data is stored in a **SQL Server** database accessed through **Entity Framework Core**.

The POC explores:
- End-to-end communication between a MAUI app and a REST API over HTTP
- MVVM architecture in .NET MAUI using `INotifyPropertyChanged` and `CommunityToolkit.Mvvm`
- Image selection from the device and storage as a byte array
- EF Core database operations from both the API (via `NotesDbContext`) and the MAUI app (direct DB context, used as an alternative approach)

---

## Solution Structure

```
NotesApp/
├── NotesApi/          # ASP.NET Core Web API (back-end)
└── NotesApp/          # .NET MAUI application (front-end)
```

---

## NotesApi — Back-End

An ASP.NET Core 9 REST API that exposes CRUD endpoints for notes.

### Tech Stack
| Component | Library / Version |
|---|---|
| Framework | ASP.NET Core 9 |
| ORM | Entity Framework Core 9 |
| Database | SQL Server |
| API Docs | NSwag + Swagger UI |

### Project Structure

```
NotesApi/
├── Controllers/
│   └── NotesController.cs      # REST endpoints: GET, POST, PUT, DELETE
├── Data/
│   └── NotesDbContext.cs        # EF Core DbContext
├── Models/
│   └── Note.cs                  # Note entity
├── Services/
│   └── NotesService.cs          # Business logic / data access layer
├── Program.cs                   # App bootstrap, DI, middleware
└── appsettings.json             # Connection string configuration
```

### API Endpoints

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/Notes` | Retrieve all notes |
| `GET` | `/api/Notes/{id}` | Retrieve a note by ID |
| `POST` | `/api/Notes` | Create a new note |
| `PUT` | `/api/Notes/{id}` | Update an existing note |
| `DELETE` | `/api/Notes/{id}` | Delete a note |

### Note Model

```csharp
public class Note
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public byte[]? Image { get; set; }     // optional image as byte array
    public DateTime CreatedAt { get; set; }
}
```

### Configuration

Update the connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=<your-server>;Database=<your-db>;User Id=<user>;Password=<password>;TrustServerCertificate=True"
}
```

### Running the API

```bash
cd NotesApi
dotnet run
```

Swagger UI will be available at `http://localhost:5123/swagger` in Development mode.

---

## NotesApp — Front-End (.NET MAUI)

A cross-platform MAUI application targeting Android, iOS, macOS (Mac Catalyst), and Windows.

### Tech Stack
| Component | Library / Version |
|---|---|
| Framework | .NET MAUI 9 |
| MVVM Toolkit | CommunityToolkit.Mvvm 8 |
| ORM (direct) | Entity Framework Core 9 (SQL Server) |
| HTTP Client | System.Net.Http.Json |
| Serialization | Newtonsoft.Json 13 |

### Project Structure

```
NotesApp/
├── Models/
│   └── Note.cs                        # Shared Note model
├── Services/
│   ├── ApiNotesService.cs             # HTTP client calls to NotesApi
│   └── NotesService.cs                # Direct EF Core DB access (alternative)
├── ViewModels/
│   ├── BaseViewModel.cs               # Base MVVM helpers
│   ├── NotesViewModel.cs              # Notes list logic
│   └── CreateNoteViewModel.cs         # Create note logic + image picker
├── Views/
│   ├── NotesPage.xaml                 # Displays list of notes
│   ├── CreateNotePage.xaml            # Form to create a new note
│   └── NoteDetailsPage.xaml          # Displays a single note's details
├── Converters/
│   └── ByteArrayToImageSourceConverter.cs   # Converts byte[] to ImageSource
├── Database/
│   └── NotesDbContext.cs              # EF Core context (direct DB option)
├── AppShell.xaml                      # Shell navigation
└── MauiProgram.cs                     # DI setup, HTTP client registration
```

### Key Features

- **Notes list** — fetches all notes from the API and displays title, content, and image
- **Create note** — enter a title, write content, optionally pick an image from device storage, and save
- **Note details** — view full details of a selected note
- **Image support** — images are picked via `FilePicker`, converted to `byte[]`, sent to the API, and rendered back using a custom `IValueConverter`
- **MVVM pattern** — views are bound to ViewModels; no business logic in code-behind

### API Base URL

Configured in `MauiProgram.cs` and `ApiNotesService.cs`. Update to your machine's IP/hostname when running on a physical device:

```csharp
new HttpClient { BaseAddress = new Uri("http://localhost:5123") }
```

### Supported Platforms

| Platform | Minimum Version |
|---|---|
| Android | API 21 (Android 5.0) |
| iOS | 15.0 |
| macOS (Catalyst) | 15.0 |
| Windows | 10.0.17763.0 (1809) |

---

## Getting Started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 17.9+ with **MAUI** and **ASP.NET** workloads
- SQL Server (local or remote)

### Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/shaikmoulana/NotesApp.git
   cd NotesApp
   ```

2. **Configure the database connection** in `NotesApi/appsettings.json`

3. **Apply EF Core migrations** (run from `NotesApi/`)
   ```bash
   dotnet ef database update
   ```

4. **Start the API**
   ```bash
   cd NotesApi
   dotnet run
   ```

5. **Run the MAUI app** from Visual Studio, selecting your target platform (Android emulator, Windows, etc.)

---

## Architecture Overview

```
┌─────────────────────────┐         HTTP (JSON)        ┌────────────────────────┐
│   .NET MAUI App          │  ◄────────────────────►   │  ASP.NET Core Web API  │
│                         │                            │                        │
│  Views (XAML)           │                            │  NotesController       │
│  ViewModels (MVVM)      │                            │  NotesService          │
│  ApiNotesService        │                            │  NotesDbContext (EF)   │
└─────────────────────────┘                            └──────────┬─────────────┘
                                                                   │
                                                            SQL Server DB
                                                          (MauiTblNotes table)
```
