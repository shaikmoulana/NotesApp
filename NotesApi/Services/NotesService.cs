using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.Models;

namespace NotesApi.Services
{
    public class NotesService
    {
        private readonly NotesDbContext _context;

        public NotesService(NotesDbContext context)
        {
            _context = context;
        }

        public async Task<List<Note>> GetAllAsync() => await _context.MauiTblNotes.ToListAsync();

        public async Task<Note?> GetByIdAsync(int id) => await _context.MauiTblNotes.FindAsync(id);

        public async Task<Note> AddAsync(Note note)
        {
            note.CreatedAt = DateTime.UtcNow;
            _context.MauiTblNotes.Add(note);
            await _context.SaveChangesAsync();
            return note;
        }

        public async Task<bool> UpdateAsync(int id, Note note)
        {
            var existing = await _context.MauiTblNotes.FindAsync(id);
            if (existing == null) return false;
            existing.Title = note.Title;
            existing.Content = note.Content;
            existing.Image = note.Image;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var note = await _context.MauiTblNotes.FindAsync(id);
            if (note == null) return false;
            _context.MauiTblNotes.Remove(note);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
