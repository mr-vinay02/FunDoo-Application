using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer.Entities
{
    public class Label
    {
        public int LabelId { get; set; }

        public string LabelName { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public int UserId { get; set; }

        // Navigation properties 
        public User User { get; set; }

        // This collection replaces the direct link to a single Note
        // and enables the many-to-many relationship via NoteLabels
        public ICollection<NoteLabel> NoteLabels { get; set; } 
    }
}
