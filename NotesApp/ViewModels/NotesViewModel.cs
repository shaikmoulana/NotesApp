using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NotesApp.Models;
using NotesApp.Database;
using System.Collections.ObjectModel;
using NotesApp.Views;

namespace NotesApp.ViewModels;

public partial class NotesViewModel : BaseViewModel
{
    private readonly NotesDatabase _database;

    public ObservableCollection<Note> Notes { get; } = new();

    [ObservableProperty]
    private Note? selectedNote;

    public IRelayCommand AddNoteCommand { get; }
    public IAsyncRelayCommand LoadNotesCommand { get; }
    public IAsyncRelayCommand<Note> DeleteNoteCommand { get; }
    public IRelayCommand<Note> NoteSelectedCommand { get; }

    public NotesViewModel(NotesDatabase database)
    {
        _database = database;
        AddNoteCommand = new RelayCommand(OnAddNote);
        LoadNotesCommand = new AsyncRelayCommand(LoadNotesAsync);
        DeleteNoteCommand = new AsyncRelayCommand<Note>(DeleteNoteAsync);
        NoteSelectedCommand = new RelayCommand<Note>(OnNoteSelected);
    }

    private async void OnAddNote()
    {
        await Shell.Current.GoToAsync("///CreateOrEditNotePage");
    }

    private async Task LoadNotesAsync()
    {
        Notes.Clear();
        var notes = await _database.GetNotesAsync();
        foreach (var note in notes)
            Notes.Add(note);
    }

    private async Task DeleteNoteAsync(Note? note)
    {
        if (note is null) return;
        await _database.DeleteNoteAsync(note);
        Notes.Remove(note);
    }
    partial void OnSelectedNoteChanged(Note? value)
    {
        if (value != null)
        {
            var navParams = new Dictionary<string, object> { { "note", value } };
            Shell.Current.GoToAsync("NoteDetailsPage",true, navParams);
            SelectedNote = null; // Reset selection
        }
    }
    private async void OnNoteSelected(Note selectedNote)
    {
        if (selectedNote == null)
            return;

        // Pass the note as a navigation parameter
        await Shell.Current.GoToAsync($"///CreateOrEditNotePage?noteId={selectedNote.Id}");
    }
}