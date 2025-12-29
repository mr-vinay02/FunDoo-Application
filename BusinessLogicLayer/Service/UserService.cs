using AutoMapper;
using BusinessLogicLayer.Interface;
using BusinessLogicLayer.JwtService;
using BusinessLogicLayer.Password;
using Data_Access_Layer.Data;
using Data_Access_Layer.Interface;
using Microsoft.Extensions.Options;
using ModelLayer.DTOs.Login;
using ModelLayer.DTOs.Register;
using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Service
{
    public class UserService : IUserService
    {
        public readonly IMapper mapper;
        public readonly IUserRepository userRepository;
        public readonly ApplicationDbContext context;
        private readonly IPasswordService passwordService;
        private readonly IJwtService jwtService; 
        public UserService(IMapper mapper, IUserRepository userRepository, ApplicationDbContext context, IPasswordService passwordService, IJwtService jwtService)
        {
            this.mapper = mapper;
            this.userRepository = userRepository;
            this.context = context;
            this.passwordService = passwordService;
            this.jwtService = jwtService;
        }


        public LoginResponse LoginUser(LoginRequest login)
        {
            var User = context.users.FirstOrDefault(user => user.Email == login.Email);

            if (User == null)
            {
                throw new Exception("User Not Found With this Email");
            }

            var hash = passwordService.HashPassword(User.Password);

            if (passwordService.VerifyPassword(User.Password, hash))
                throw new Exception("UserName and Password Mismatch");

            var token = jwtService.GenerateToken(User.UserId , User.Email);

            return new LoginResponse (
                mapper.Map<UserResponse>(User),
                token
                );    
        }

        public UserResponse RegisterUser(RegisterDTO regiter)
        {
            var user = mapper.Map<User>(regiter);

            user.Password = passwordService.HashPassword(user.Password);

            userRepository.addUser(user);

            return mapper.Map<UserResponse>(user);
        }

        public string ForgetPassword(ForgotPasswordRequest request)
        {
            var user = context.users.FirstOrDefault(u => u.Email == request.Email);

            if (user == null)
                return "If email exists, reset link will be sent";

            return jwtService.GenerateToken(user.UserId , user.Email); 
        }

        

        public bool ResetPassword(ResetPasswordRequest request, int userId)
        {
            var user = context.users.FirstOrDefault(user => user.UserId == userId);

            if (user == null)
                return false;

            user.Password = passwordService.HashPassword(request.NewPassword);
            
            return true;    
        }
    }
}