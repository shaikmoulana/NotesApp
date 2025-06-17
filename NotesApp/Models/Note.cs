using SQLite;

namespace NotesApp.Models;

public class Note
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedTime { get; set; }
    public byte[]? Image { get; set; }
}