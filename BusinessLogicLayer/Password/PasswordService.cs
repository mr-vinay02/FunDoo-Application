using Data_Access_Layer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Password
{
    public class PasswordService : IPasswordService
    {

        private readonly ApplicationDbContext context;

        public PasswordService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password).Equals(hash);
        }
    }
}
