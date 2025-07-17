using NotesApp.Models;
using SQLite;
using System.Diagnostics;

namespace NotesApp.Database;

public class NotesDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public NotesDatabase(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitializeAsync()
    {
        try
        {
            await _database.CreateTableAsync<Note>();
            await _database.CreateTableAsync<Folder>();
        }
        catch (Exception ex)
        {
            Debug.WriteLine("DB Initialization Error: " + ex.Message);
            throw;
        }
    }

    public Task<List<Note>> GetNotesAsync() => _database.Table<Note>().OrderByDescending(n => n.CreatedTime).ToListAsync();
    public Task<Note?> GetNoteAsync(int id) => _database.Table<Note>().Where(n => n.Id == id).FirstOrDefaultAsync();
    public Task<int> SaveNoteAsync(Note note) => _database.InsertAsync(note);
    public Task<int> UpdateNoteAsync(Note note) => _database.UpdateAsync(note);
    public Task<int> DeleteNoteAsync(Note note) => _database.DeleteAsync(note);

    public Task<int> AddFolderAsync(Folder folder) =>
        _database.InsertAsync(folder);

    public Task<List<Folder>> GetFoldersAsync() =>
        _database.Table<Folder>().ToListAsync();

    public Task<List<Note>> GetNotesByFolderAsync(int folderId) =>
        _database.Table<Note>().Where(n => n.FolderId == folderId).ToListAsync();

    public async Task DeleteFolderAndNotesAsync(int folderId)
    {
        // Delete notes in the folder
        var notes = await GetNotesByFolderAsync(folderId);
        foreach (var note in notes)
            await DeleteNoteAsync(note);

        // Delete the folder itself
        var folder = await _database.Table<Folder>().Where(f => f.Id == folderId).FirstOrDefaultAsync();
        if (folder != null)
            await _database.DeleteAsync(folder);
    }
}
