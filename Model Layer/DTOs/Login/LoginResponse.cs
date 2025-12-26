using ModelLayer.DTOs.Register;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer.DTOs.Login
{
    public class LoginResponse
    {
        public LoginResponse(UserResponse user, string token)
        {
            User = user;
            Token = token;
        }

        public UserResponse User { get; set; }
        public string Token { get; set; } 
        
    }
}
