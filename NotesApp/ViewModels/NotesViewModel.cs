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
    public ObservableCollection<Note> FilteredNotes { get; } = new();

    [ObservableProperty]
    private Note? selectedNote;

    [ObservableProperty]
    private string searchText = string.Empty;

    public IRelayCommand AddNoteCommand { get; }
    public IAsyncRelayCommand LoadNotesCommand { get; }
    public IAsyncRelayCommand<Note> DeleteNoteCommand { get; }
    public IRelayCommand<Note> NoteSelectedCommand { get; }
    public IRelayCommand SearchCommand { get; }
    public IRelayCommand HomeCommand { get; }
    public IRelayCommand FolderCommand { get; }
    
    public NotesViewModel(NotesDatabase database)
    {
        _database = database;
        AddNoteCommand = new RelayCommand(OnAddNote);
        LoadNotesCommand = new AsyncRelayCommand(LoadNotesAsync);
        DeleteNoteCommand = new AsyncRelayCommand<Note>(DeleteNoteAsync);
        NoteSelectedCommand = new RelayCommand<Note>(OnNoteSelected);
        SearchCommand = new RelayCommand(OnSearch);
        HomeCommand = new RelayCommand(OnHome);
        FolderCommand = new RelayCommand(OnFolder);
        FilterNotes();
    }

    private async void OnAddNote()
    {
        //await Shell.Current.GoToAsync("///CreateOrEditNotePage");
        try
        {
            await Shell.Current.GoToAsync(nameof(CreateOrEditNotePage));
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Navigation Error", ex.Message, "OK");
        }
    }

    private async Task LoadNotesAsync()
    {
        Notes.Clear();
        var notes = await _database.GetNotesAsync();
        foreach (var note in notes)
            Notes.Add(note);
        FilterNotes();
    }

    private async Task DeleteNoteAsync(Note? note)
    {
        if (note is null) return;
        await _database.DeleteNoteAsync(note);
        Notes.Remove(note);
        FilterNotes();
    }

    partial void OnSelectedNoteChanged(Note? value)
    {
        if (value != null)
        {
            var navParams = new Dictionary<string, object> { { "note", value } };
            Shell.Current.GoToAsync("NoteDetailsPage", true, navParams);
            SelectedNote = null; // Reset selection
        }
    }

    private async void OnNoteSelected(Note selectedNote)
    {
        if (selectedNote == null)
            return;

        // Pass the note as a navigation parameter
        //await Shell.Current.GoToAsync($"///CreateOrEditNotePage?noteId={selectedNote.Id}");
        await Shell.Current.GoToAsync($"{nameof(CreateOrEditNotePage)}?noteId={selectedNote.Id}");
    }

    partial void OnSearchTextChanged(string value)
    {
        FilterNotes();
    }

    private void OnSearch()
    {
        FilterNotes();
    }

    private void FilterNotes()
    {
        FilteredNotes.Clear();
        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? Notes
            : Notes.Where(n => n.Title?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true);
        foreach (var note in filtered)
            FilteredNotes.Add(note);
    }

    private async void OnHome()
    {
        await Shell.Current.GoToAsync("///NotesPage");
    }


    private async void OnFolder()
    {
        //await Shell.Current.GoToAsync(nameof(FoldersPage));
        await Shell.Current.GoToAsync("///FoldersPage");

    }
}