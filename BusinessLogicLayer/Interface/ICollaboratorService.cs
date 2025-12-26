using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Interface
{
    public interface ICollaboratorService
    {
        Task<Collaborator> AddCollaboratorAsync(int noteId, string email, int userId);
        Task<IEnumerable<Collaborator>> GetCollaboratorsAsync(int noteId, int userId);
        Task<bool> RemoveCollaboratorAsync(int collaboratorId, int userId);
        Task<bool> RemoveCollaboratorByEmailAsync(int noteId, string email, int userId);
        Task<IEnumerable<Note>> GetSharedNotesAsync(int userId);
    }
}
