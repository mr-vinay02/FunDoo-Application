using ModelLayer.DTOs.NotesDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Interface
{
    public interface INotesService
    {
        // Get notes
        Task<IEnumerable<NoteResponse>> GetAllNotes();
        Task<IEnumerable<NoteResponse>> GetUserNotes(int userId);
        NoteResponse GetNoteById(int noteId, int userId);
        Task<NoteResponse> CreateNote(CreateNoteRequest request, int userId);
        NoteResponse UpdateNote(int noteId, UpdateNoteRequest request, int userId);
        bool DeleteNote(int noteId, int userId);
        bool ArchiveNote(int noteId, int userId);
        bool UnarchiveNote(int noteId, int userId);
        bool TogglePinNote(int noteId, int userId);
    }
}
