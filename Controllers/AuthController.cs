using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AvukatApi.Services;
using AvukatApi.DTOs;
using AvukatApi.Models;
using AvukatApi.Data;
using Microsoft.EntityFrameworkCore;

namespace AvukatApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;
        private readonly AvukatDbContext _context;

        public AuthController(IAuthService authService, ILogger<AuthController> logger, AvukatDbContext context)
        {
            _authService = authService;
            _logger = logger;
            _context = context;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors)
                                                 .Select(e => e.ErrorMessage)
                                                 .ToList();
                    return BadRequest(new AuthResponseDto
                    {
                        Success = false
                    });
                }

                var result = await _authService.RegisterAsync(request);

                if (result.Success)
                {
                    _logger.LogInformation("Yeni kullanıcı kaydedildi: {Email}", request.Email);
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Register işleminde hata: {Email}", request.Email);
                return StatusCode(500, new AuthResponseDto
                {
                    Success = false
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors)
                                                 .Select(e => e.ErrorMessage)
                                                 .ToList();
                    return BadRequest(new AuthResponseDto
                    {
                        Success = false
                    });
                }

                var result = await _authService.LoginAsync(request);

                if (result.Success)
                {
                    _logger.LogInformation("Kullanıcı giriş yaptı: {Email}", request.Email);
                    return Ok(result);
                }

                return Unauthorized(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login işleminde hata: {Email}", request.Email);
                return StatusCode(500, new AuthResponseDto
                {
                    Success = false
                });
            }
        }


        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var userIdClaim = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized(new AuthResponseDto
                    {
                        Success = false
                    });
                }

                var user = await _authService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(new AuthResponseDto
                    {
                        Success = false
                    });
                }

                return Ok(new AuthResponseDto
                {
                    Success = true,
                    User = user
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Profile işleminde hata");
                return StatusCode(500, new AuthResponseDto
                {
                    Success = false
                });
            }
        }

        /// <summary>
        /// Kullanılabilir rolleri listele
        /// </summary>
        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles()
        {
            try
            {
                var roles = await _context.UserRoles
                    .Select(role => new
                    {
                        Value = role.Id,
                        Name = role.Name,
                        DisplayName = role.Description
                    })
                    .ToListAsync();

                return Ok(new
                {
                    Success = true,
                    Data = roles
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Roles işleminde hata");
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "Sunucu hatası oluştu"
                });
            }
        }
    }
}
