using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer.DTOs.Register
{
    public class RegisterDTO
    {
        [Required (ErrorMessage = "First Name Required")]
        [MaxLength(30)]
        [MinLength(3)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name Required")]
        [MaxLength(30)]
        [MinLength(3)]
        public string LastName { get; set; }

        [Required (ErrorMessage = "Email is Required")]
        [EmailAddress]
        public string Email { get; set; }

        [MinLength(8)]
        [Required (ErrorMessage = "Password is Required")]
        public string Password { get; set; }
    }
}
