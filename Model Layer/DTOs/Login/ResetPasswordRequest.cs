using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer.DTOs.Login
{
    public class ResetPasswordRequest
    {
        public string NewPassword { get; set; }

        public string ConfirmPassword { get; set; }
    }
}
