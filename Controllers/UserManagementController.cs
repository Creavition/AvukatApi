using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AvukatApi.Services;
using AvukatApi.DTOs;

namespace AvukatApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserManagementController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<UserManagementController> _logger;

        public UserManagementController(IAuthService authService, ILogger<UserManagementController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var userIdClaim = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int requestingUserId))
                {
                    return Unauthorized(new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Geçersiz kullanıcı bilgisi."
                    });
                }

                // Kullanıcının yetkisini kontrol et (sadece Müdür ve Avukat görebilir)
                var requestingUser = await _authService.GetUserByIdAsync(requestingUserId);
                if (requestingUser == null ||
                    (requestingUser.UserRoleId != 1 && requestingUser.UserRoleId != 6)) // Avukat veya Müdür değilse
                {
                    return StatusCode(403, new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Yetkiniz yok. Sadece Müdür ve Avukat rolleri tüm kullanıcıları görebilir."
                    });
                }

                var users = await _authService.GetAllUsersAsync();

                return Ok(new UserManagementResponseDto
                {
                    Success = true,
                    Message = "Kullanıcılar başarıyla getirildi.",
                    Data = users
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı listesi getirilirken hata oluştu");
                return StatusCode(500, new UserManagementResponseDto
                {
                    Success = false,
                    Message = "Sunucu hatası oluştu."
                });
            }
        }


        [HttpPut("updateRole")]
        public async Task<IActionResult> UpdateUserRole([FromBody] UpdateUserRoleRequestDto request)
        {
            try
            {
                var userIdClaim = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int requestingUserId))
                {
                    return Unauthorized(new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Geçersiz kullanıcı bilgisi."
                    });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Geçersiz istek verileri."
                    });
                }

                var result = await _authService.UpdateUserRoleAsync(requestingUserId, request);

                if (result.Success)
                {
                    _logger.LogInformation("Kullanıcı rolü güncellendi. Requesting User: {RequestingUserId}, Target User: {TargetUserId}, New Role: {NewRoleId}",
                        requestingUserId, request.UserId, request.NewRoleId);
                    return Ok(result);
                }

                // Eğer yetki sorunu varsa özel mesaj döndür
                if (result.Message.Contains("yetkiniz yok") || result.Message.Contains("yetki"))
                {
                    return StatusCode(403, new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Yetkiniz yok. " + result.Message
                    });
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı rolü güncellenirken hata oluştu");
                return StatusCode(500, new UserManagementResponseDto
                {
                    Success = false,
                    Message = "Sunucu hatası oluştu."
                });
            }
        }


        [HttpDelete("deleteUser/{userId}")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            try
            {
                var userIdClaim = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int requestingUserId))
                {
                    return Unauthorized(new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Geçersiz kullanıcı bilgisi."
                    });
                }

                var result = await _authService.DeleteUserAsync(requestingUserId, userId);

                if (result.Success)
                {
                    _logger.LogInformation("Kullanıcı silindi. Requesting User: {RequestingUserId}, Deleted User: {DeletedUserId}",
                        requestingUserId, userId);
                    return Ok(result);
                }

                // Eğer yetki sorunu varsa özel mesaj döndür
                if (result.Message.Contains("yetkiniz yok") || result.Message.Contains("yetki"))
                {
                    return StatusCode(403, new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Yetkiniz yok. " + result.Message
                    });
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı silinirken hata oluştu");
                return StatusCode(500, new UserManagementResponseDto
                {
                    Success = false,
                    Message = "Sunucu hatası oluştu."
                });
            }
        }


        [HttpGet("can-update-role/{targetUserId}/{newRoleId}")]
        public async Task<IActionResult> CanUpdateRole(int targetUserId, int newRoleId)
        {
            try
            {
                var userIdClaim = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int requestingUserId))
                {
                    return Unauthorized(new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Geçersiz kullanıcı bilgisi."
                    });
                }

                var canUpdate = await _authService.CanUpdateRoleAsync(requestingUserId, targetUserId, newRoleId);

                return Ok(new UserManagementResponseDto
                {
                    Success = true,
                    Data = new { CanUpdate = canUpdate }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yetki kontrolü yapılırken hata oluştu");
                return StatusCode(500, new UserManagementResponseDto
                {
                    Success = false,
                    Message = "Sunucu hatası oluştu."
                });
            }
        }

        /// <summary>
        /// Kullanıcının belirli bir kullanıcıyı silip silemeyeceğini kontrol eder
        /// </summary>
        [HttpGet("can-delete-user/{targetUserId}")]
        public async Task<IActionResult> CanDeleteUser(int targetUserId)
        {
            try
            {
                var userIdClaim = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int requestingUserId))
                {
                    return Unauthorized(new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Geçersiz kullanıcı bilgisi."
                    });
                }

                var canDelete = await _authService.CanDeleteUserAsync(requestingUserId, targetUserId);

                return Ok(new UserManagementResponseDto
                {
                    Success = true,
                    Data = new { CanDelete = canDelete }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yetki kontrolü yapılırken hata oluştu");
                return StatusCode(500, new UserManagementResponseDto
                {
                    Success = false,
                    Message = "Sunucu hatası oluştu."
                });
            }
        }
    }
}
