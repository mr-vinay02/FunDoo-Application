using Azure.Core;
using BusinessLogicLayer.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ModelLayer.DTOs.Login;
using ModelLayer.DTOs.Register;

namespace FundooApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;
        private readonly IMailService mailService;

        public UserController(IUserService userService, IMailService mailService)
        {
            this.userService = userService;
            this.mailService = mailService; 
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

                mailService.Send(user.Email, "Welcome to Fundoo App! 🎉", "Your account has been created successfully, and you’re all set to start creating, organizing, and managing your notes with ease.");

                return Ok(new { message = "Registration successful", data = response });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }

        }
    }
}
