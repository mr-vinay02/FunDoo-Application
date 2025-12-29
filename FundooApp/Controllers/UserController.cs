using Azure.Core;
using BusinessLogicLayer.Interface;
using BusinessLogicLayer.RabbitMQService;
using BusinessLogicLayer.RabbitMQService.BusinessLogicLayer.RabbitMQService;
using Data_Access_Layer.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModelLayer.DTOs.Login;
using ModelLayer.DTOs.Register;
using ModelLayer.Entities;
using System.Security.Claims;

namespace FundooApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;
        private readonly IRabbitMQProducer producer;
        private readonly RabbitMQConsumer consumer;
        private readonly ApplicationDbContext context;


        public UserController(IUserService userService, IRabbitMQProducer Service , ApplicationDbContext context)
        {
            this.userService = userService;
            this.producer = Service;
            this.context = context;
        }

        /// <summary>
        /// User Login
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public ActionResult<LoginResponse> LoginUser([FromBody] LoginRequest user)
        {
            try
            {
                var response = userService.LoginUser(user);
                producer.SendMessage(response);
                

                return Ok(new { message = "Login successful", data = response });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });

            }
        }

        /// <summary>
        /// Registers a new user with the provided registration details.
        /// </summary>
        [HttpPost("register")]
        public ActionResult<UserResponse> RegisterUser([FromBody] RegisterDTO user)
        {
            try
            {
                var response = userService.RegisterUser(user);

                EmailEntity emailModel = new EmailEntity()
                {
                    To = user.Email,
                    Subject = "Welcome to Fundoo Application!",
                    Body = $"Hi {user.FirstName},\n\nYour registration was successful. " +
                   "Please login to start managing your notes."
                };

                // Send message to RabbitMQ queue
                producer.SendMessage(emailModel);// [web:56]


                return Ok(new { message = "Registration successful", data = response });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }

        }

        /// <summary>
        /// Initiates the password reset process for a user based on the provided request data. 
        /// </summary>
        /// <param name="request">An object containing the user's email address . Cannot be null.</param>
        /// <returns>An IActionResult indicating the result of the password reset initiation request. Returns a success response
        /// if the process is started, or an error response if the request is invalid.</returns>
        [HttpPost("forget-password")]
        public IActionResult ForgetPassword(ForgotPasswordRequest request)
        {
            var token = userService.ForgetPassword(request);
            EmailEntity emailModel = new EmailEntity()
            {
                To = request.Email,
                Subject = "Reset Password",
                Body = token
            };

            // Send message to RabbitMQ queue
            producer.SendMessage(emailModel);


            return Ok("Reset link sent to email");
        }


        /// <summary>
        /// Resets a user's password using the provided password reset token and new password.
        /// </summary>
        /// <param name="request">An object containing the password reset token and the new password to set for the user. The token must be
        /// valid and not expired.</param>
        /// <returns>An IActionResult indicating the result of the password reset operation. Returns a success response if the
        /// password was reset; otherwise, returns a bad request response if the token is invalid or expired.</returns>
        [Authorize]
        [HttpPost("reset-password")]
        public IActionResult ResetPassword(ResetPasswordRequest request)
        {

            var userIdClaim = User.FindFirst(ClaimTypes.Sid)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Invalid user token");
            }


            // 2. Check if it exists before parsing
            if (null == userId)
            {
                return Unauthorized("User ID claim is missing.");
            }

            if (userService.ResetPassword(request, userId))
                return Ok("Password Reset Successfully");

            return BadRequest();

        }
    }
}
