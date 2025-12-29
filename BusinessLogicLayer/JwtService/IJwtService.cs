using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.JwtService
{
    public interface IJwtService
    {
        public string GenerateToken(int userId, string email);

        public bool ValidateJwtToken(string token);
    }
}