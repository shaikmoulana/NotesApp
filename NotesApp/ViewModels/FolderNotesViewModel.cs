using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NotesApp.Views;
using NotesApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NotesApp.Database;

namespace NotesApp.ViewModels
{
    public partial class FolderNotesViewModel : ObservableObject, IQueryAttributable
    {
        private readonly NotesDatabase _database;
        public ObservableCollection<Note> FilteredNotes { get; } = new();

        public ObservableCollection<Note> Notes { get; } = new();
        public string FolderName { get; set; }
        private int _folderId;

        [ObservableProperty]
        private Note? selectedNote;

        [ObservableProperty]
        private string searchText = string.Empty;

        public RelayCommand AddNoteCommand { get; }
        public RelayCommand HomeCommand { get; }
        public RelayCommand FolderCommand { get; }
        public IRelayCommand<Note> NoteSelectedCommand { get; }
        public IRelayCommand SearchCommand { get; }

        public FolderNotesViewModel(NotesDatabase database)
        {
            _database = database;
            AddNoteCommand = new RelayCommand(OnAddNote);
            HomeCommand = new RelayCommand(OnHome);
            FolderCommand = new RelayCommand(OnFolder);
            NoteSelectedCommand = new RelayCommand<Note>(OnNoteSelected);
            SearchCommand = new RelayCommand(OnSearch);
        }
        public async Task ReloadNotesIfPossible()
        {
            if (_folderId > 0)
                await LoadNotesAsync();
        }
        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            // Handle folderId (case-sensitive, always use "folderId")
            if (query.TryGetValue("FolderId", out var folderIdObj))
            {
                if (folderIdObj is int folderId)
                {
                    _folderId = folderId;
                }
                else if (folderIdObj is string folderIdStr && int.TryParse(folderIdStr, out var parsedId))
                {
                    _folderId = parsedId;
                }
                else
                {
                    _folderId = 0;
                }
                await LoadNotesAsync();
            }

            // Handle FolderName (optional, not required for filtering)
            if (query.TryGetValue("FolderName", out var folderNameObj))
            {
                FolderName = folderNameObj?.ToString() ?? string.Empty;
            }
        }

        private async Task LoadNotesAsync()
        {
            Notes.Clear();
            FilteredNotes.Clear();
            var notes = await _database.GetNotesByFolderAsync(_folderId);
            foreach (var note in notes)
            {
                Notes.Add(note);
                FilteredNotes.Add(note); // <-- Ensure this matches
            }
        }

        partial void OnSelectedNoteChanged(Note? value)
        {
            if (value != null)
            {
                var navParams = new Dictionary<string, object> { { "note", value } };
                Shell.Current.GoToAsync("CreateOrEditNotePage", true, navParams);
                SelectedNote = null;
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

        private async void OnAddNote()
        {
            await Shell.Current.GoToAsync($"{nameof(CreateOrEditNotePage)}?folderId={_folderId}");
        }

        private async void OnHome()
        {
            await Shell.Current.GoToAsync("///NotesPage");
        }

        private async void OnFolder()
        {
            await Shell.Current.GoToAsync("///FoldersPage");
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

    }
}
