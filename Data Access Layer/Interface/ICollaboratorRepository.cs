using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Interface
{
    public interface ICollaboratorRepository
    {
        Collaborator AddCollaborator(int noteId, string email, int userId);
        IEnumerable<Collaborator> GetCollaborators(int noteId, int userId);
        bool RemoveCollaborator(int collaboratorId, int userId);
        bool RemoveCollaboratorByEmail(int noteId, string email, int userId);
        IEnumerable<Note> GetSharedNotes(int userId);
    }
}
