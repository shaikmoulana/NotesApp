using NotesApp.Models;
using NotesApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace NotesApp.ViewModels
{
    public class NotesViewModel : INotifyPropertyChanged
    {
        private readonly ApiNotesService _apiNotesService;

        public ObservableCollection<Note> Notes { get; set; } = new();

        public ICommand LoadNotesCommand { get; }
        public ICommand NavigateToCreateNoteCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public NotesViewModel(ApiNotesService apiNotesService)
        {
            _apiNotesService = apiNotesService;
            LoadNotesCommand = new Command(async () => await LoadNotes());
            NavigateToCreateNoteCommand = new Command(async () => await NavigateToCreateNote());
        }

        private async Task LoadNotes()
        {
            var notes = await _apiNotesService.GetNotesAsync();
            Notes.Clear();
            foreach (var note in notes)
                Notes.Add(note);
        }

        private async Task NavigateToCreateNote()
        {
            await Shell.Current.GoToAsync(nameof(Views.CreateNotePage));
        }

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}