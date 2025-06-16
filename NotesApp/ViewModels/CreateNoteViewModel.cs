using NotesApp.Models;
using NotesApp.Services;
using System.ComponentModel;
using System.Windows.Input;
using System.IO;
using Microsoft.Maui.Storage;
using System.Threading.Tasks;

public class CreateNoteViewModel : INotifyPropertyChanged
{
    private readonly ApiNotesService _apiNotesService;

    public event PropertyChangedEventHandler? PropertyChanged;

    public Note NewNote { get; set; } = new Note();

    public ICommand SaveNoteCommand { get; }
    public ICommand SelectImageCommand { get; }

    public CreateNoteViewModel(ApiNotesService apiNotesService)
    {
        _apiNotesService = apiNotesService;
        SaveNoteCommand = new Command(async () => await SaveNote());
        SelectImageCommand = new Command(async () => await SelectImage());
    }

    private async Task SaveNote()
    {
        NewNote.CreatedAt = DateTime.UtcNow;
        await _apiNotesService.AddNoteAsync(NewNote);
        // Optionally, navigate back or show a success message
        await Shell.Current.GoToAsync("..");
    }

    private async Task SelectImage()
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Select an image",
            FileTypes = FilePickerFileType.Images
        });

        if (result != null)
        {
            using var stream = await result.OpenReadAsync();
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            NewNote.Image = ms.ToArray();
            OnPropertyChanged(nameof(NewNote));
        }
    }

    protected void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}