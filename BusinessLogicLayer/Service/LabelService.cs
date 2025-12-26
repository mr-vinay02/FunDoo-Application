using BusinessLogicLayer.Interface;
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

        private readonly ILabelService _labelService;

        public LabelService(ILabelService labelService)
        {
            _labelService = labelService;
        }

        public Task<Label> CreateLabel(string name, int userId)
        {
            // Business rules here if needed
            return _labelService.CreateLabel(name, userId);
        }

        public Task<IEnumerable<Label>> GetLabels(int userId)
        {
            return _labelService.GetLabels(userId);
        }

        public Task<bool> UpdateLabel(int labelId, string name, int userId)
        {
            return _labelService.UpdateLabel(labelId, name, userId);
        }

        public Task<bool> DeleteLabel(int labelId, int userId)
        {
            return _labelService.DeleteLabel(labelId, userId);
        }

        public Task<bool> AddLabelToNote(int labelId, int noteId, int userId)
        {
            return _labelService.AddLabelToNote(labelId, noteId, userId);
        }

        public Task<bool> RemoveLabelFromNote(int labelId, int noteId, int userId)
        {
            return _labelService.RemoveLabelFromNote(labelId, noteId, userId);
        }

        public Task<IEnumerable<Note>> GetNotesByLabel(int labelId, int userId)
        {
            return _labelService.GetNotesByLabel(labelId, userId);
        }
    }
}
