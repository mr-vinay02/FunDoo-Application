using Data_Access_Layer.Data;
using Data_Access_Layer.Interface;
using Microsoft.EntityFrameworkCore;
using ModelLayer.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Data_Access_Layer.Repository
{
    public class CollaboratorRepository : ICollaboratorRepository
    {
        private readonly ApplicationDbContext _context;

        public CollaboratorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Collaborator AddCollaborator(int noteId, string email, int userId)
        {
            // 1. Check if the note exists AND belongs to the logged-in user
            var note = _context.notes
                .FirstOrDefault(n => n.NotesId == noteId);
            Console.WriteLine(note);

            if (note == null)
                return null; // This is why you get "Note not found"

            // 2. Check if the person being added (by email) exists in the system (Optional but recommended)
            var collaboratorUser = _context.users.FirstOrDefault(u => u.Email == email);
            if (collaboratorUser == null)
                return null; // Return null if the email doesn't belong to a registered user

            // 3. Check for duplicates
            var exists = _context.Collaborators
                .Any(c => c.NoteId == noteId && c.UserId == collaboratorUser.UserId);

            if (exists)
                return null;

            // 4. Create the entry
            var collaborator = new Collaborator
            {
                NoteId = noteId,
                Email = email,
                UserId = collaboratorUser.UserId // Use the ID of the person being invited
            };

            _context.Collaborators.Add(collaborator);
            _context.SaveChanges();
            return collaborator;
        }


        public IEnumerable<Collaborator> GetCollaborators(int noteId, int userId)
        {
            return _context.Collaborators
                .Where(c => c.NoteId == noteId &&
                            c.Note.UserId == userId)
                .Include(c => c.Note)
                .ToList();
        }

        public bool RemoveCollaborator(int collaboratorId, int userId)
        {
            var collaborator = _context.Collaborators
                .Include(c => c.Note)
                .FirstOrDefault(c => c.CollaboratorId == collaboratorId &&
                                     c.Note.UserId == userId);

            if (collaborator == null)
                return false;

            _context.Collaborators.Remove(collaborator);
            _context.SaveChanges();
            return true;
        }

        public bool RemoveCollaboratorByEmail(int noteId, string email, int userId)
        {
            var collaborator = _context.Collaborators
                .Include(c => c.Note)
                .FirstOrDefault(c => c.NoteId == noteId &&
                                     c.Email == email &&
                                     c.Note.UserId == userId);

            if (collaborator == null)
                return false;

            _context.Collaborators.Remove(collaborator);
            _context.SaveChanges();
            return true;
        }

        public IEnumerable<Note> GetSharedNotes(int userId)
        {
            var user = _context.users
                .FirstOrDefault(u => u.UserId == userId);

            var userEmail = user?.Email;

            return _context.Collaborators
                .Where(c => c.Email == userEmail)
                .Select(c => c.Note)
                .Include(n => n.User)
                .Include(n => n.Collaborators)
                .ToList();
        }
    }
}
