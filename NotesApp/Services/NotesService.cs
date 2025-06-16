using Microsoft.EntityFrameworkCore;
using NotesApp.Database;
using NotesApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotesApp.Services
{
    public class NotesService
    {
        public async Task<List<Note>> GetNotesAsync()
        {
            using var db = new NotesDbContext();
            return await db.MauiTblNotes.ToListAsync();
        }

        public async Task AddNoteAsync(Note note)
        {
            using var db = new NotesDbContext();
            db.MauiTblNotes.Add(note);
            await db.SaveChangesAsync();
        }

        public async Task DeleteNoteAsync(int noteId)
        {
            using var db = new NotesDbContext();
            var note = await db.MauiTblNotes.FindAsync(noteId);
            if (note != null)
            {
                db.MauiTblNotes.Remove(note);
                await db.SaveChangesAsync();
            }
        }
    }
}
