using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Accounting.Api.Contract.Requests;
using Accounting.Api.Contract.Responses;
using Accounting.Domain.Contract.Commands;
using Start.Infrastructure;
using System;
using System.Threading.Tasks;
using Accounting.Domain.Managers;

namespace Accounting.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : BaseController
    {
        private readonly IAuthManager _authManager;
        private readonly IMapper _mapper;

        public AuthController(IAuthManager authManager, IMapper mapper)
        {
            _authManager = authManager;
            _mapper = mapper;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Username))
            {
                return BadRequest("Username is required.");
            }

            if (string.IsNullOrEmpty(request.Password))
            {
                return BadRequest("Password is required.");
            }

            try
            {
                var user = await _authManager.LoginAsync(request.Username, request.Password);

                if (user == null)
                {
                    return Unauthorized("Invalid username or password.");
                }

                // Generate JWT token (simplified - you should use your JWT service)
                var response = new AuthResponse
                {
                    Token = GenerateToken(user.Id, user.Username, user.Role.ToString()),
                    User = _mapper.Map<UserResponse>(user),
                    ExpiresIn = 3600 // 1 hour in seconds
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrEmpty(request.Username) ||
                string.IsNullOrEmpty(request.Email) ||
                string.IsNullOrEmpty(request.Password))
            {
                return BadRequest("Username, Email, and Password are required.");
            }

            try
            {
                var command = new RegisterUserCommand
                {
                    Username = request.Username,
                    Email = request.Email,
                    Password = request.Password,
                    CompanyName = request.CompanyName,
                    JibPib = request.JibPib
                };

                var userId = await _authManager.RegisterAsync(command);
                var user = await _authManager.GetUserByIdAsync(userId);

                if (user == null)
                {
                    return StatusCode(500, "Failed to create user.");
                }

                var response = new AuthResponse
                {
                    Token = GenerateToken(user.Id, user.Username, user.Role.ToString()),
                    User = _mapper.Map<UserResponse>(user),
                    ExpiresIn = 3600
                };

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUser(int userId)
        {
            try
            {
                var user = await _authManager.GetUserByIdAsync(userId);

                if (user == null)
                {
                    return NotFound($"User with ID {userId} not found.");
                }

                var response = _mapper.Map<UserResponse>(user);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Simple JWT token generation (you can use a proper JWT service)
        private string GenerateToken(int userId, string username, string role)
        {
            // This is a simplified version - in production use proper JWT service
            // For now, return a mock token
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(
                $"{userId}:{username}:{role}:{DateTime.UtcNow.AddHours(1).Ticks}"
            ));
        }
    }
}
