using Data_Access_Layer.Data;
using Data_Access_Layer.Interface;
using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Repository
{
    public class LabelRepository : ILabelRepository
    {
        private readonly ApplicationDbContext _context;

        public LabelRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public Label CreateLabel(string name, int userId)
        {
            var label = new Label
            {
                LabelName = name,
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Labels.Add(label);
            _context.SaveChanges();
            return label;
        }

        public IEnumerable<Label> GetLabels(int userId)
        {
            return _context.Labels
                .Where(l => l.UserId == userId)
                .ToList();
        }

        public bool UpdateLabel(int labelId, string name, int userId)
        {
            var label = _context.Labels
                .FirstOrDefault(l => l.LabelId == labelId && l.UserId == userId);

            if (label == null)
                return false;

            label.LabelName = name;
            label.UpdatedAt = DateTime.UtcNow;

            _context.SaveChanges();
            return true;
        }

        public bool DeleteLabel(int labelId, int userId)
        {
            var label = _context.Labels
                .FirstOrDefault(l => l.LabelId == labelId && l.UserId == userId);

            if (label == null)
                return false;

            _context.Labels.Remove(label);
            _context.SaveChanges();
            return true;
        }

        public bool AddLabelToNote(int labelId, int noteId, int userId)
        {
            // Ensure note belongs to user
            var note = _context.notes
                .FirstOrDefault(n => n.NotesId == noteId && n.UserId == userId);
            if (note == null)
                return false;

            // Ensure label belongs to user
            var label = _context.Labels
                .FirstOrDefault(l => l.LabelId == labelId && l.UserId == userId);
            if (label == null)
                return false;

            // Avoid duplicates
            var exists = _context.NoteLabels
                .Any(nl => nl.NoteId == noteId && nl.LabelId == labelId);
            if (exists)
                return true;

            _context.NoteLabels.Add(new NoteLabel
            {
                NoteId = noteId,
                LabelId = labelId
            });

            _context.SaveChanges();
            return true;
        }

        public bool RemoveLabelFromNote(int labelId, int noteId, int userId)
        {
            // Ensure note belongs to user
            var note = _context.notes
                .FirstOrDefault(n => n.NotesId == noteId && n.UserId == userId);
            if (note == null)
                return false;

            var link = _context.NoteLabels
                .FirstOrDefault(nl => nl.NoteId == noteId && nl.LabelId == labelId);
            if (link == null)
                return false;

            _context.NoteLabels.Remove(link);
            _context.SaveChanges();
            return true;
        }

        public IEnumerable<Note> GetNotesByLabel(int labelId, int userId)
        {
            return _context.NoteLabels
                .Where(nl => nl.LabelId == labelId && nl.Note.UserId == userId)
                .Select(nl => nl.Note)
                .ToList();
        }
    }
}
