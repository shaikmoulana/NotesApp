using NotesApp;
using NotesApp.Database;
using NotesApp.ViewModels;
using NotesApp.Views;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "notes.db3");
        builder.Services.AddSingleton(new NotesDatabase(dbPath));
        builder.Services.AddTransient<NotesViewModel>();
        builder.Services.AddTransient<CreateOrEditNoteViewModel>();
        builder.Services.AddTransient<NotesPage>();
        builder.Services.AddTransient<CreateOrEditNotePage>();
        builder.Services.AddTransient<NoteDetailsViewModel>();
        builder.Services.AddTransient<NoteDetailsPage>();

        // Register pages...

        return builder.Build();
    }
}