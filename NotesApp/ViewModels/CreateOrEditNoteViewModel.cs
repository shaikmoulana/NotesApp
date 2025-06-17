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
    public partial class CreateOrEditNoteViewModel : BaseViewModel, IQueryAttributable
    {
        private readonly NotesDatabase _database;
        public IAsyncRelayCommand PickImageCommand { get; }

        [ObservableProperty]
        private Note note = new();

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

        // Add method to pick image and set Note.Image as byte[]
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
