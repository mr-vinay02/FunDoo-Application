using ModelLayer.DTOs.NotesDto;
using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Interface
{
    public interface INoteRepository
    {
        // Get all notes (admin use)
        IEnumerable<Note> GetAll();

        // Get notes by specific user
        IEnumerable<Note> GetByUserId(int userId);

        // Get single note by ID (with user check)
        Note GetById(int noteId, int userId);

        // Create new note
        Note Add(Note note);

        // Update existing note
        Note Update(Note note);

        // Delete/Trash note
        bool Delete(int noteId, int userId);

        // Archive note
        bool Archive(int noteId, int userId);

        // Unarchive note
        bool Unarchive(int noteId, int userId);

        // Toggle pin
        bool TogglePin(int noteId, int userId);
    }
}
