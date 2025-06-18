using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NotesApp.Models;
using NotesApp.Database;
using System.IO;

namespace NotesApp.ViewModels
{
    [QueryProperty(nameof(NoteId), "noteId")]
    public partial class CreateOrEditNoteViewModel : BaseViewModel, IQueryAttributable
    {
        private readonly NotesDatabase _database;
        public IAsyncRelayCommand PickImageCommand { get; }

        [ObservableProperty]
        private Note note = new();

        // Fix: Ensure the backing field and property are correctly defined
        private int _noteId;

        public int NoteId
        {
            get => _noteId;
            set
            {
                SetProperty(ref _noteId, value);
                OnNoteIdChanged(value);
            }
        }

        private void OnNoteIdChanged(int value)
        {
            LoadNoteAsync(value);
        }

        private async void LoadNoteAsync(int id)
        {
            if (id == 0)
            {
                Note = new Note();
                return;
            }
            var loadedNote = await _database.GetNoteAsync(id);
            if (loadedNote != null)
                Note = loadedNote;
            OnPropertyChanged(nameof(Note));
        }

        public CreateOrEditNoteViewModel(NotesDatabase database)
        {
            _database = database;
            SaveNoteCommand = new AsyncRelayCommand(SaveNoteAsync);
            PickImageCommand = new AsyncRelayCommand(PickImageAsync);
        }

        public IAsyncRelayCommand SaveNoteCommand { get; }

        private async Task SaveNoteAsync()
        {
            if (string.IsNullOrWhiteSpace(Note.Title) && string.IsNullOrWhiteSpace(Note.Content))
            {
                await Shell.Current.DisplayAlert("Validation", "Please enter a title or content.", "OK");
                return;
            }

            if (Note.Id == 0)
            {
                Note.CreatedTime = DateTime.Now;
                await _database.SaveNoteAsync(Note);
                await Shell.Current.DisplayAlert("Success", "Note added!", "OK");
            }
            else
            {
                await _database.UpdateNoteAsync(Note);
                await Shell.Current.DisplayAlert("Success", "Note updated!", "OK");
            }

            await Shell.Current.GoToAsync("///NotesPage"); // Navigate back
        }

        private async Task PickImageAsync()
        {
            try
            {
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Pick an image",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null)
                {
                    using var stream = await result.OpenReadAsync();
                    using var ms = new MemoryStream();
                    await stream.CopyToAsync(ms);
                    Note.Image = ms.ToArray();
                    OnPropertyChanged(nameof(Note));
                }
            }
            catch (Exception ex)
            {
                // Optionally handle exceptions
            }
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("note", out var noteObj) && noteObj is Note n)
                Note = n;
            else
                Note = new Note();
        }
    }
}
