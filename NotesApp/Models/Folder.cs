using System.Collections.ObjectModel;

namespace NotesApp.Models;
public class Folder
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ObservableCollection<Note> Notes { get; set; } = new();
}