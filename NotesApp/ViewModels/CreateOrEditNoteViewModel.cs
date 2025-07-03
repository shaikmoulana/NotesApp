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
using Microsoft.Maui.Media;
using Plugin.LocalNotification;
using Plugin.LocalNotification.AndroidOption;

namespace NotesApp.ViewModels
{
    [QueryProperty(nameof(NoteId), "noteId")]
    [QueryProperty(nameof(FolderId), "folderId")]
    public partial class CreateOrEditNoteViewModel : BaseViewModel, IQueryAttributable
    {
        private readonly NotesDatabase _database;

        private int? _folderId;

        [ObservableProperty]
        private string folderId;

        partial void OnFolderIdChanged(string value)
        {
            if (int.TryParse(value, out var id))
                _folderId = id;
            else
                _folderId = null;
        }

        [ObservableProperty]
        private Note note = new();

        partial void OnNoteChanged(Note value)
        {
            if (value != null)
            {
                value.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(Note.Content) || e.PropertyName == nameof(Note.Title))
                    {
                        PushCurrentStateToUndoStack();
                    }
                };
            }
        }

        [ObservableProperty]
        private ObservableCollection<byte[]> images = new();

        [ObservableProperty]
        private bool isReminderPickerVisible;

        [ObservableProperty]
        private DateTime selectedReminderDate = DateTime.Today;

        [ObservableProperty]
        private TimeSpan selectedReminderTime = DateTime.Now.TimeOfDay;

        private readonly Stack<NoteState> _undoStack = new();
        private readonly Stack<NoteState> _redoStack = new();

        private int _editorCursorPosition;

        public int EditorCursorPosition
        {
            get => _editorCursorPosition;
            set => SetProperty(ref _editorCursorPosition, value);
        }

        public IAsyncRelayCommand SaveNoteCommand { get; }
        public IAsyncRelayCommand PickImagesCommand { get; }
        public IAsyncRelayCommand DeleteNoteCommand { get; }
        public IAsyncRelayCommand ShareNoteCommand { get; }
        public IAsyncRelayCommand SetReminderCommand { get; }

        public IRelayCommand BackCommand { get; }
        public IRelayCommand UndoCommand { get; }
        public IRelayCommand RedoCommand { get; }
        public IRelayCommand InsertImageCommand { get; }
        public IRelayCommand AlarmCommand { get; }
        public IRelayCommand MoreCommand { get; }
        public IRelayCommand ConfirmReminderCommand { get; }
        public IRelayCommand CancelReminderCommand { get; }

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
            ConfirmReminderCommand = new RelayCommand(OnConfirmReminder);
            CancelReminderCommand = new RelayCommand(() => IsReminderPickerVisible = false);
            DeleteNoteCommand = new AsyncRelayCommand(DeleteNoteAsync, () => IsExistingNote);
            ShareNoteCommand = new AsyncRelayCommand(ShareNoteAsync);
            Images.CollectionChanged += (s, e) => PushCurrentStateToUndoStack();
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
                _undoStack.Push(new NoteState
                {
                    Title = Note.Title,
                    Content = Note.Content ?? string.Empty,
                    Images = Note.Images?.ToList() ?? new List<byte[]>()
                });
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
            PushCurrentStateToUndoStack();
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

            // Ensure FolderId is set
            Note.FolderId = _folderId;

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
                        // Optional: Add a small delay to reduce pressure
                        await Task.Delay(50);
                    }
                    Note.Images = Images.ToList();
                    OnPropertyChanged(nameof(Images));
                }
            }
            catch (Exception ex)
            {
                // Optionally handle exceptions
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private async Task CapturePhotoAsync()
        {
            try
            {
                FileResult photo = await MediaPicker.Default.CapturePhotoAsync();
                if (photo != null)
                {
                    using var stream = await photo.OpenReadAsync();
                    using var ms = new MemoryStream();
                    await stream.CopyToAsync(ms);
                    Images.Add(ms.ToArray());
                    Note.Images = Images.ToList();
                    OnPropertyChanged(nameof(Images));
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private async Task ShareNoteAsync()
        {
            var textToShare = $"{Note.Title}\n\n{Note.Content}";
            if (Images.Count > 0)
            {
                // Share the first image and text (for simplicity)
                var imageBytes = Images[0];
                var fileName = "note_image.jpg";
                var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);
                File.WriteAllBytes(filePath, imageBytes);

                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = Note.Title,
                    File = new ShareFile(filePath),
                });
            }
            else
            {
                await Share.Default.RequestAsync(new ShareTextRequest
                {
                    Title = Note.Title,
                    Text = textToShare
                });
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
            var insertBlock = $"{placeholder}{Environment.NewLine}";
            var pos = EditorCursorPosition;
            var content = Note.Content ?? string.Empty;

            if (pos < 0 || pos > content.Length)
                pos = content.Length;

            // Insert the image marker at the cursor location
            Note.Content = content.Insert(pos, insertBlock);

            // Advance the cursor to just after the inserted block
            EditorCursorPosition = pos + insertBlock.Length;

            Images.Add(image);
            Note.Images = Images.ToList();

            OnPropertyChanged(nameof(Note));
            OnPropertyChanged(nameof(Images));
            OnPropertyChanged(nameof(EditorCursorPosition)); // Trigger editor update
        }

        private void PushCurrentStateToUndoStack()
        {
            var currentState = new NoteState
            {
                Title = Note.Title ?? string.Empty,
                Content = Note.Content ?? string.Empty,
                Images = Images.Select(img => img.ToArray()).ToList()
            };

            if (_undoStack.Count == 0 || !IsStateEqual(_undoStack.Peek(), currentState))
            {
                _undoStack.Push(currentState);
                _redoStack.Clear();
            }
        }

        private void RestoreState(NoteState state)
        {
            Note.Title = state.Title;
            Note.Content = state.Content;
            Images = new ObservableCollection<byte[]>(state.Images.Select(img => img.ToArray()));
            Note.Images = Images.ToList();
            OnPropertyChanged(nameof(Note));
            OnPropertyChanged(nameof(Images));
        }

        private bool IsStateEqual(NoteState a, NoteState b)
        {
            if (a.Title != b.Title || a.Content != b.Content) return false;
            if (a.Images.Count != b.Images.Count) return false;
            for (int i = 0; i < a.Images.Count; i++)
            {
                if (!a.Images[i].SequenceEqual(b.Images[i])) return false;
            }
            return true;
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

            if (query.TryGetValue("folderId", out var folderIdObj) && folderIdObj is string folderIdStr)
                FolderId = folderIdStr;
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
                RestoreState(_undoStack.Peek());
            }
        }

        private void OnRedo()
        {
            if (_redoStack.Count > 0)
            {
                var redoState = _redoStack.Pop();
                _undoStack.Push(redoState);
                RestoreState(redoState);
            }
        }

        private async void OnInsertImage()
        {
            string action = await Shell.Current.DisplayActionSheet(
                "Insert Image", "Cancel", null, "Camera", "Gallery");

            if (action == "Camera")
            {
                await CapturePhotoAsync();
            }
            else if (action == "Gallery")
            {
                await PickImagesAsync();
            }
            // else: Cancel, do nothing
        }

        private void OnAlarm()
        {
            IsReminderPickerVisible = true;
        }

        private void OnConfirmReminder()
        {
            var reminderDateTime = SelectedReminderDate.Date + SelectedReminderTime;
            SetReminder(reminderDateTime);
            IsReminderPickerVisible = false;
        }

        private void OnMore() { }

        public void SetReminder(DateTime reminderDateTime)
        {
            if (reminderDateTime > DateTime.Now)
            {
                Note.ReminderTime = reminderDateTime;
                var notification = new Plugin.LocalNotification.NotificationRequest
                {
                    NotificationId = Note.Id != 0 ? Note.Id : new Random().Next(10000, 99999),
                    Title = string.IsNullOrWhiteSpace(Note.Title) ? "Note Reminder" : Note.Title,
                    Description = Note.Content,
                    Schedule = new Plugin.LocalNotification.NotificationRequestSchedule
                    {
                        NotifyTime = reminderDateTime
                    }
                };
                Plugin.LocalNotification.LocalNotificationCenter.Current.Show(notification);
                Shell.Current.DisplayAlert("Reminder Set", $"You'll be notified at {reminderDateTime:g}", "OK");
            }
            else
            {
                Shell.Current.DisplayAlert("Invalid Time", "Please select a future time.", "OK");
            }
        }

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

        private class NoteState
        {
            public string Title { get; set; } = string.Empty;
            public string Content { get; set; } = string.Empty;
            public List<byte[]> Images { get; set; } = new();
        }
    }
}
