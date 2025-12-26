using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ModelLayer.DTOs.NotesDto
{
    public class NoteResponse
    {
        public int NotesId { get; set; }

        public string Title { get; set; } = string.Empty;


        public string Description { get; set; } = string.Empty;

        public string Colour { get; set; } = "#FFFFFF";

        public DateTime CreatedAt { get; set; }

        public int UserId { get; set; }
    }
}
