using NotesApp;
using NotesApp.Database;
using NotesApp.ViewModels;
using NotesApp.Views;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Storage;
using Plugin.LocalNotification;
using CommunityToolkit.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseLocalNotification()
            .UseMauiCommunityToolkit(); // <-- Add this line

        // Use a single, consistent database file name
        builder.Services.AddSingleton<NotesDatabase>(provider =>
        {
            var dbPath = Path.Combine(
                FileSystem.AppDataDirectory, "notesapp.db3");
            return new NotesDatabase(dbPath);
        });

        builder.Services.AddTransient<NotesViewModel>();
        builder.Services.AddTransient<CreateOrEditNoteViewModel>();
        builder.Services.AddTransient<NotesPage>();
        builder.Services.AddTransient<CreateOrEditNotePage>();
        builder.Services.AddTransient<NoteDetailsViewModel>();
        builder.Services.AddTransient<NoteDetailsPage>();
        builder.Services.AddTransient<FoldersViewModel>();
        builder.Services.AddTransient<FoldersPage>();
        builder.Services.AddTransient<FolderNotesViewModel>();
        builder.Services.AddTransient<FolderNotesPage>();

        builder.ConfigureMauiHandlers(handlers =>
        {
#if ANDROID
            EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
            {
                handler.PlatformView.Background = null;
            });
            EditorHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
            {
                handler.PlatformView.Background = null;
            });
#endif
        });

        return builder.Build();
    }
}