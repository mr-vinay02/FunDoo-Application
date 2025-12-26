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
    public class LabelService : ILabelService
    {

        private readonly ILabelRepository _labelRepository;

        public LabelService(ILabelRepository labelRepository)
        {
            _labelRepository = labelRepository;
        }

        public async Task<Label> CreateLabel(string name, int userId)
        {
            // Business rules here if needed
            return _labelRepository.CreateLabel(name, userId);
        }

        public async Task<IEnumerable<Label>> GetLabels(int userId)
        {
            return  _labelRepository.GetLabels(userId);
        }

        public async Task<bool> UpdateLabel(int labelId, string name, int userId)
        {
            return _labelRepository.UpdateLabel(labelId, name, userId);
        }

        public async Task<bool> DeleteLabel(int labelId, int userId)
        {
            return _labelRepository.DeleteLabel(labelId, userId);
        }

        public async Task<bool> AddLabelToNote(int labelId, int noteId, int userId)
        {
            return _labelRepository.AddLabelToNote(labelId, noteId, userId);
        }

        public async Task<bool> RemoveLabelFromNote(int labelId, int noteId, int userId)
        {
            return _labelRepository.RemoveLabelFromNote(labelId, noteId, userId);
        }

        public async Task<IEnumerable<Note>> GetNotesByLabel(int labelId, int userId)
        {
            return _labelRepository.GetNotesByLabel(labelId, userId);
        }
    }
}
