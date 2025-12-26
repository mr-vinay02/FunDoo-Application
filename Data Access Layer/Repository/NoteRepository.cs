using Data_Access_Layer.Data;
using Data_Access_Layer.Interface;
using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer
{
    public class NoteRepository : INoteRepository
    {
        private readonly ApplicationDbContext _context;

        public NoteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Note> GetAll()
        {
            return _context.notes
                .OrderByDescending(n => n.UpdatedAt)
                .ToList();
        }

        public IEnumerable<Note> GetByUserId(int userId)
        {
            return _context.notes
                .Where(n => n.UserId == userId && !n.IsTrash)
                .OrderByDescending(n => n.UpdatedAt)
                .ToList();
        }

        public Note GetById(int noteId, int userId)
        {
            return _context.notes
                .FirstOrDefault(n => n.NotesId == noteId && n.UserId == userId && !n.IsTrash);
        }

        public Note Add(Note note)
        {
            note.CreatedAt = DateTime.UtcNow;
            note.UpdatedAt = DateTime.UtcNow;
            _context.notes.Add(note);
            _context.SaveChanges();
            return note;
        }

        public Note Update(Note note)
        {
            note.UpdatedAt = DateTime.UtcNow;
            _context.notes.Update(note);
            _context.SaveChanges();
            return note;
        }

        public bool Delete(int noteId, int userId)
        {
            var note = _context.notes
                .FirstOrDefault(n => n.NotesId == noteId && n.UserId == userId);

            if (note == null) return false;

            note.IsTrash = true;
            note.UpdatedAt = DateTime.UtcNow;
            _context.SaveChanges();
            return true;
        }

        public bool Archive(int noteId, int userId)
        {
            var note = _context.notes
                .FirstOrDefault(n => n.NotesId == noteId && n.UserId == userId && !n.IsTrash);

            if (note == null) return false;

            note.IsArchive = true;
            note.UpdatedAt = DateTime.UtcNow;
            _context.SaveChanges();
            return true;
        }

        public bool Unarchive(int noteId, int userId)
        {
            var note = _context.notes
                .FirstOrDefault(n => n.NotesId == noteId && n.UserId == userId);

            if (note == null) return false;

            note.IsArchive = false;
            note.UpdatedAt = DateTime.UtcNow;
            _context.SaveChanges();
            return true;
        }

        public bool TogglePin(int noteId, int userId)
        {
            var note = _context.notes 
                .FirstOrDefault(n => n.NotesId == noteId && n.UserId == userId && !n.IsTrash);

            if (note == null) return false;

            note.IsPin = !note.IsPin;
            note.UpdatedAt = DateTime.UtcNow;
            _context.SaveChanges();
            return true;
        }
    }
}
