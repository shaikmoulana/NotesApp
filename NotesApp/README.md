# NotesApp — .NET MAUI Client

**GitHub Repository:** [https://github.com/shaikmoulana/NotesApp](https://github.com/shaikmoulana/NotesApp)

Part of the **NotesApp POC** — see the [root README](../README.md) for the full project overview.

---

## Description

NotesApp is a cross-platform .NET MAUI 9 application that connects to the NotesApi back-end. It lets users list, create, and view notes — including an optional image attachment picked from the device.

## Tech Stack

- **.NET MAUI 9**
- **CommunityToolkit.Mvvm 8** — MVVM pattern
- **System.Net.Http.Json** — REST API communication
- **Entity Framework Core 9** — direct DB access (alternative service)
- **Newtonsoft.Json 13**

## Supported Platforms

| Platform | Min Version |
|---|---|
| Android | API 21 |
| iOS | 15.0 |
| macOS (Catalyst) | 15.0 |
| Windows | 10 (1809) |

## Project Structure

```
NotesApp/
├── Models/            # Note model
├── Services/          # ApiNotesService (HTTP) + NotesService (direct EF)
├── ViewModels/        # NotesViewModel, CreateNoteViewModel, BaseViewModel
├── Views/             # NotesPage, CreateNotePage, NoteDetailsPage
├── Converters/        # ByteArrayToImageSourceConverter
├── Database/          # EF Core DbContext (direct DB option)
└── MauiProgram.cs     # DI and service registration
```

## Key Screens

- **Notes** — scrollable list of all notes with title, image, and content
- **Create Note** — form with title, content, image picker, and save
- **Note Details** — full view of a single note

## API URL Configuration

Update the base URL in `MauiProgram.cs` and `Services/ApiNotesService.cs` to point to your running NotesApi instance:

```csharp
new HttpClient { BaseAddress = new Uri("http://<your-ip>:5123") }
```

## Running

Open the solution in Visual Studio 2022, select your target platform, and press **Run**.  
Make sure the NotesApi is running and reachable from the target device/emulator.
