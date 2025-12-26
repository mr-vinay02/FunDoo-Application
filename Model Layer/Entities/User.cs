using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer.Entities
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        
        public DateTime CreatedAt { get; set; }

        public DateTime ChangedAt { get; set; }

        // Navigation properties 

        public ICollection<Note> Notes { get; set; }

        public ICollection<Label> Labels { get; set; }

        public ICollection<Collaborator> Collaborators { get; set; }

        public ICollection<NoteLabel> NoteLabels { get; set; } 

    }
}
