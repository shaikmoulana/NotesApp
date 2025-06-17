using NotesApp.Models;
using SQLite;

namespace NotesApp.Database;

public class NotesDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public NotesDatabase(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<Note>().Wait();
    }

    public Task<List<Note>> GetNotesAsync() => _database.Table<Note>().OrderByDescending(n => n.CreatedTime).ToListAsync();
    public Task<Note?> GetNoteAsync(int id) => _database.Table<Note>().Where(n => n.Id == id).FirstOrDefaultAsync();
    public Task<int> SaveNoteAsync(Note note) => _database.InsertAsync(note);
    public Task<int> UpdateNoteAsync(Note note) => _database.UpdateAsync(note);
    public Task<int> DeleteNoteAsync(Note note) => _database.DeleteAsync(note);
}
