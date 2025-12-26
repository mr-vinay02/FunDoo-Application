using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.JwtService
{
    public class JwtService : IJwtService
    {

        private readonly IConfiguration  config;
        public JwtService(IConfiguration config) {
            this.config = config;
        }
        public string GenerateToken(int userId, string email)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Sid , userId.ToString()),
                new Claim(ClaimTypes.Email , email)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"])
                );

            var credits = new SigningCredentials(key , SecurityAlgorithms.HmacSha256);


            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credits
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
