using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Interface
{
    public interface ILabelService
    {
        Task<Label> CreateLabel(string name, int userId);
        Task<IEnumerable<Label>> GetLabels(int userId);
        Task<bool> UpdateLabel(int labelId, string name, int userId);
        Task<bool> DeleteLabel(int labelId, int userId);

        Task<bool> AddLabelToNote(int labelId, int noteId, int userId);
        Task<bool> RemoveLabelFromNote(int labelId, int noteId, int userId);

        Task<IEnumerable<Note>> GetNotesByLabel(int labelId, int userId);
    }
}

