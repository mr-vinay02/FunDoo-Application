using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Interface
{
    public interface ILabelRepository
    {
        Label CreateLabel(string name, int userId);
        IEnumerable<Label> GetLabels(int userId);
        bool UpdateLabel(int labelId, string name, int userId);
        bool DeleteLabel(int labelId, int userId);

        bool AddLabelToNote(int labelId, int noteId, int userId);
        bool RemoveLabelFromNote(int labelId, int noteId, int userId);

        IEnumerable<Note> GetNotesByLabel(int labelId, int userId);
    }
}
