using SQLite;

namespace NotesApp.Models;
public class Folder
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}