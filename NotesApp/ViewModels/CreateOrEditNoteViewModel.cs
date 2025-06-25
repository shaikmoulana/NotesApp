using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NotesApp.Models;
using NotesApp.Database;
using System.IO;
using Microsoft.Maui.Storage;

namespace NotesApp.ViewModels
{
    [QueryProperty(nameof(NoteId), "noteId")]
    public partial class CreateOrEditNoteViewModel : BaseViewModel, IQueryAttributable
    {
        private readonly NotesDatabase _database;

        [ObservableProperty]
        private Note note = new();

        partial void OnNoteChanged(Note value)
        {
            if (value != null)
            {
                value.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(Note.Content))
                    {
                        // Only push if the content is different from the last undo stack entry
                        if (_undoStack.Count == 0 || _undoStack.Peek() != value.Content)
                        {
                            _undoStack.Push(value.Content ?? string.Empty);
                            _redoStack.Clear();
                        }
                    }
                };
            }
        }

        [ObservableProperty]
        private ObservableCollection<byte[]> images = new();

        private readonly Stack<string> _undoStack = new();
        private readonly Stack<string> _redoStack = new();

        private int _editorCursorPosition;

        public int EditorCursorPosition
        {
            get => _editorCursorPosition;
            set => SetProperty(ref _editorCursorPosition, value);
        }

        public IAsyncRelayCommand SaveNoteCommand { get; }
        public IAsyncRelayCommand PickImagesCommand { get; }
        public IAsyncRelayCommand DeleteNoteCommand { get; }

        public IRelayCommand BackCommand { get; }
        public IRelayCommand UndoCommand { get; }
        public IRelayCommand RedoCommand { get; }
        public IRelayCommand InsertImageCommand { get; }
        public IRelayCommand AlarmCommand { get; }
        public IRelayCommand MoreCommand { get; }

        // For displaying inserted images
        public ObservableCollection<byte[]> InsertedImages { get; } = new();
        public bool HasInsertedImages => InsertedImages.Count > 0;

        public bool IsExistingNote => Note != null && Note.Id != 0;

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

        public CreateOrEditNoteViewModel(NotesDatabase database)
        {
            _database = database;
            SaveNoteCommand = new AsyncRelayCommand(SaveNoteAsync);
            PickImagesCommand = new AsyncRelayCommand(PickImagesAsync);
            Images = new ObservableCollection<byte[]>(Note.Images ?? new List<byte[]>());
            BackCommand = new RelayCommand(OnBack);
            UndoCommand = new RelayCommand(OnUndo);
            RedoCommand = new RelayCommand(OnRedo);
            InsertImageCommand = new RelayCommand(OnInsertImage);
            AlarmCommand = new RelayCommand(OnAlarm);
            MoreCommand = new RelayCommand(OnMore);
            DeleteNoteCommand = new AsyncRelayCommand(DeleteNoteAsync, () => IsExistingNote);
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
                Images = new ObservableCollection<byte[]>(Note.Images ?? new List<byte[]>());
                _undoStack.Clear();
                _redoStack.Clear();
                _undoStack.Push(Note.Content ?? string.Empty);
                return;
            }
            var loadedNote = await _database.GetNoteAsync(id);
            if (loadedNote != null)
            {
                Note = loadedNote;
                Images = new ObservableCollection<byte[]>(Note.Images ?? new List<byte[]>());
            }
            _undoStack.Clear();
            _redoStack.Clear();
            _undoStack.Push(Note.Content ?? string.Empty);
            OnPropertyChanged(nameof(Note));
            OnPropertyChanged(nameof(Images));
            DeleteNoteCommand.NotifyCanExecuteChanged();
        }

        private async Task SaveNoteAsync()
        {
            if (string.IsNullOrWhiteSpace(Note.Title) && string.IsNullOrWhiteSpace(Note.Content))
            {
                await Shell.Current.DisplayAlert("Validation", "Please enter a title or content.", "OK");
                return;
            }

            // Sync images to Note before saving
            Note.Images = Images.ToList();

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

            DeleteNoteCommand.NotifyCanExecuteChanged();
            await Shell.Current.GoToAsync("///NotesPage"); // Navigate back
        }

        private async Task DeleteNoteAsync()
        {
            if (Note == null || Note.Id == 0)
                return;

            bool confirm = await Shell.Current.DisplayAlert("Delete", "Are you sure you want to delete this note?", "Yes", "No");
            if (!confirm)
                return;

            await _database.DeleteNoteAsync(Note);
            await Shell.Current.GoToAsync("///NotesPage");
        }

        private async Task PickImagesAsync()
        {
            try
            {
                var results = await FilePicker.Default.PickMultipleAsync(new PickOptions
                {
                    PickerTitle = "Pick images",
                    FileTypes = FilePickerFileType.Images
                });

                if (results != null)
                {
                    foreach (var result in results)
                    {
                        using var stream = await result.OpenReadAsync();
                        using var ms = new MemoryStream();
                        await stream.CopyToAsync(ms);
                        Images.Add(ms.ToArray());
                    }
                    Note.Images = Images.ToList();
                    OnPropertyChanged(nameof(Images));
                }
            }
            catch (Exception)
            {
                // Optionally handle exceptions
            }
        }

        private bool CanDeleteNote()
        {
            return Note != null && Note.Id != 0;
        }

        // Call this when inserting an image at the cursor position
        public void InsertImageAtCursor(byte[] image)
        {
            var placeholder = $"[image:{Images.Count}]";
            var pos = EditorCursorPosition;
            if (pos >= 0 && pos <= (Note.Content?.Length ?? 0))
            {
                // Insert placeholder and newline at cursor
                Note.Content = Note.Content.Insert(pos, placeholder + Environment.NewLine);
                // Move cursor after the inserted placeholder and newline
                EditorCursorPosition = pos + placeholder.Length + Environment.NewLine.Length;
            }
            else
            {
                Note.Content += placeholder + Environment.NewLine;
                EditorCursorPosition = Note.Content.Length;
            }
            Images.Add(image);
            Note.Images = Images.ToList();
            OnPropertyChanged(nameof(Note));
            OnPropertyChanged(nameof(Images));
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("note", out var noteObj) && noteObj is Note n)
            {
                Note = n;
                Images = new ObservableCollection<byte[]>(Note.Images ?? new List<byte[]>());
            }
            else
            {
                Note = new Note();
                Images = new ObservableCollection<byte[]>(Note.Images ?? new List<byte[]>());
            }

            if (query.TryGetValue("noteId", out var idObj) && int.TryParse(idObj?.ToString(), out var id))
                NoteId = id;
        }

        private void OnBack()
        {
            // Implement back navigation logic
        }

        private void OnUndo()
        {
            if (_undoStack.Count > 1)
            {
                _redoStack.Push(_undoStack.Pop());
                Note.Content = _undoStack.Peek();
                OnPropertyChanged(nameof(Note));
            }
        }

        private void OnRedo()
        {
            if (_redoStack.Count > 0)
            {
                var redoContent = _redoStack.Pop();
                _undoStack.Push(redoContent);
                Note.Content = redoContent;
                OnPropertyChanged(nameof(Note));
            }
        }

        private async void OnInsertImage()
        {
            await PickImagesAsync();
        }

        private void OnAlarm() { }
        private void OnMore() { }

        // Helper for comparing byte arrays
        private class ByteArrayComparer : IEqualityComparer<byte[]>
        {
            public bool Equals(byte[]? x, byte[]? y)
            {
                if (x == null && y == null) return true;
                if (x == null || y == null) return false;
                return x.SequenceEqual(y);
            }
            public int GetHashCode(byte[] obj)
            {
                if (obj == null) return 0;
                unchecked
                {
                    int hash = 17;
                    foreach (var b in obj)
                        hash = hash * 31 + b;
                    return hash;
                }
            }
        }
    }
}
