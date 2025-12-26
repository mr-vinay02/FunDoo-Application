using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer.DTOs.NotesDto
{
    public class CreateNoteRequest
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(5000, ErrorMessage = "Description cannot exceed 5000 characters")]
        public string Description { get; set; } = string.Empty;

        public DateTime? Reminder { get; set; }

        [Required(ErrorMessage = "Color is required")]
        [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Color must be a valid hex code (e.g., #FFFFFF)")]
        public string Colour { get; set; } = "#FFFFFF";

        [Url(ErrorMessage = "Image must be a valid URL")]
        public string? Image { get; set; }
    }
}
