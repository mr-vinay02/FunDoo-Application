using ModelLayer.DTOs.Login;
using ModelLayer.DTOs.Register;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Interface
{
    public interface IUserService
    {
        public LoginResponse LoginUser(LoginRequest login);
        public UserResponse RegisterUser(RegisterDTO regiter);
    }
}
