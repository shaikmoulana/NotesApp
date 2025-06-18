using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NotesApp.Models;

public partial class NoteDetailsViewModel : ObservableObject, IQueryAttributable
{
    [ObservableProperty]
    private Note note;

    public IRelayCommand EditNoteCommand { get; }

    public NoteDetailsViewModel()
    {
        EditNoteCommand = new RelayCommand(OnEditNote);
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("note", out var noteObj) && noteObj is Note n)
            Note = n;
    }

    private async void OnEditNote()
    {
        // Navigate to CreateOrEditNotePage with the note as a parameter
        var navParams = new Dictionary<string, object> { { "note", Note } };
        await Shell.Current.GoToAsync("///CreateOrEditNotePage", navParams);
    }
}