using AutoMapper;
using BusinessLogicLayer.Interface;
using BusinessLogicLayer.JwtService;
using BusinessLogicLayer.Password;
using Data_Access_Layer.Data;
using Data_Access_Layer.Interface;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<UserService> logger;

        public UserService(
            IMapper mapper,
            IUserRepository userRepository,
            ApplicationDbContext context,
            IPasswordService passwordService,
            IJwtService jwtService,
            ILogger<UserService> logger)
        {
            this.mapper = mapper;
            this.userRepository = userRepository;
            this.context = context;
            this.passwordService = passwordService;
            this.jwtService = jwtService;
            this.logger = logger;
        }



        public LoginResponse LoginUser(LoginRequest login)
        {
            logger.LogInformation("Login attempt started for email: {Email}", login.Email);

            try
            {
                var user = context.users.FirstOrDefault(u => u.Email == login.Email);

                if (user == null)
                {
                    logger.LogWarning("Login failed: User not found for email {Email}", login.Email);
                    throw new Exception("User Not Found With this Email");
                }

                var hash = user.Password;

                if (!passwordService.VerifyPassword(user.Password, hash))
                {
                    logger.LogWarning("Login failed: Password mismatch for email {Email}", login.Email);
                    throw new Exception("UserName and Password Mismatch");
                }

                var token = jwtService.GenerateToken(user.UserId, user.Email);

                logger.LogInformation("Login successful for email: {Email}", login.Email);

                return new LoginResponse(
                    mapper.Map<UserResponse>(user),
                    token
                );
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred during login for email {Email}", login.Email);
                throw;
            }
        }


        public UserResponse RegisterUser(RegisterDTO register)
        {
            logger.LogInformation("User registration started for email: {Email}", register.Email);

            try
            {
                var user = mapper.Map<User>(register);
                user.Password = passwordService.HashPassword(user.Password);

                userRepository.addUser(user);

                logger.LogInformation("User registered successfully with email: {Email}", register.Email);

                return mapper.Map<UserResponse>(user);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred during user registration for email {Email}", register.Email);
                throw;
            }
        }


        public string ForgetPassword(ForgotPasswordRequest request)
        {
            logger.LogInformation("Forgot password requested for email: {Email}", request.Email);

            var user = context.users.FirstOrDefault(u => u.Email == request.Email);

            if (user == null)
            {
                logger.LogWarning("Forgot password requested for non-existing email: {Email}", request.Email);
                return "If email exists, reset link will be sent";
            }

            logger.LogInformation("Password reset token generated for email: {Email}", request.Email);

            return jwtService.GenerateToken(user.UserId, user.Email);
        }




        public bool ResetPassword(ResetPasswordRequest request, int userId)
        {
            logger.LogInformation("Reset password started for UserId: {UserId}", userId);

            var user = context.users.FirstOrDefault(u => u.UserId == userId);

            if (user == null)
            {
                logger.LogWarning("Reset password failed: User not found for UserId {UserId}", userId);
                return false;
            }

            user.Password = passwordService.HashPassword(request.NewPassword);

            logger.LogInformation("Password reset successful for UserId: {UserId}", userId);

            return true;
        }

    }
}