using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer.Entities
{
    public class Note
    {
        public int NotesId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        
        public DateTime? Reminder { get; set; }

        
        public string Colour { get; set; } = "#FFFFFF";

        
        public string Image { get; set; }

        
        public bool IsArchive { get; set; }
        public bool IsPin { get; set; }
        public bool IsTrash { get; set; }

        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [ForeignKey("User")]
        [Required]
        public int UserId { get; set; }

        // Navigation properties 

        public User User { get; set; }

        public ICollection<Label> Labels { get; set; }

        public ICollection<Collaborator> Collaborators { get; set; }

        public ICollection<NoteLabel> NoteLabels { get; set; } 
    }
}
