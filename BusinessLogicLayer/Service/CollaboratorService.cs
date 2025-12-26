using BusinessLogicLayer.Interface;
using Data_Access_Layer.Interface;
using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Service
{
    public class CollaboratorService : ICollaboratorService
    {
        private readonly ICollaboratorRepository _repository;

        public CollaboratorService(ICollaboratorRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> RemoveCollaboratorAsync(int collaboratorId, int userId)
        {
            var result = _repository.RemoveCollaborator(collaboratorId, userId);
            return await Task.FromResult(result);
        }

        public async Task<Collaborator> AddCollaboratorAsync(int noteId, string email, int userId)
        {
            var collaborator = _repository.AddCollaborator(noteId, email, userId);
            return await Task.FromResult(collaborator);
        }

        public async Task<IEnumerable<Collaborator>> GetCollaboratorsAsync(int noteId, int userId)
        {
            var collaborators = _repository.GetCollaborators(noteId, userId);
            return await Task.FromResult(collaborators);
        }

        public async Task<bool> RemoveCollaboratorByEmailAsync(int noteId, string email, int userId)
        {
            var result = _repository.RemoveCollaboratorByEmail(noteId, email, userId);
            return await Task.FromResult(result);
        }

        public async Task<IEnumerable<Note>> GetSharedNotesAsync(int userId)
        {
            var notes = _repository.GetSharedNotes(userId);
            return await Task.FromResult(notes);
        }
    }
}
