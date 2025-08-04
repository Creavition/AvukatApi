using Microsoft.EntityFrameworkCore;
using AvukatApi.Data;
using AvukatApi.Models;
using AvukatApi.DTOs;

namespace AvukatApi.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
        Task<UserDto?> GetUserByIdAsync(int userId);
        Task<List<UserListDto>> GetAllUsersAsync();
        Task<UserManagementResponseDto> UpdateUserRoleAsync(int requestingUserId, UpdateUserRoleRequestDto request);
        Task<UserManagementResponseDto> DeleteUserAsync(int requestingUserId, int userIdToDelete);
        Task<bool> CanUpdateRoleAsync(int requestingUserId, int targetUserId, int newRoleId);
        Task<bool> CanDeleteUserAsync(int requestingUserId, int targetUserId);
    }

    public class AuthService : IAuthService
    {
        private readonly AvukatDbContext _context;
        private readonly IJwtService _jwtService;

        public AuthService(AvukatDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            try
            {
                // Email kontrolü
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

                if (existingUser != null)
                {
                    return new AuthResponseDto
                    {
                        Success = false
                    };
                }

                // Şifre hash'leme
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Sifre);

                // Yeni kullanıcı oluşturma
                var user = new User
                {
                    AdSoyad = request.AdSoyad.Trim(),
                    Email = request.Email.ToLower().Trim(),
                    PasswordHash = passwordHash,
                    UserRoleId = request.UserRoleId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // UserRole bilgisini almak için reload edelim
                await _context.Entry(user)
                    .Reference(u => u.UserRole)
                    .LoadAsync();

                // JWT token oluşturma
                var token = _jwtService.GenerateToken(user);

                // Kullanıcı DTO'su oluşturma
                var userDto = new UserDto
                {
                    Id = user.Id,
                    AdSoyad = user.AdSoyad,
                    Email = user.Email,
                    UserRoleId = user.UserRoleId,
                    RoleName = user.UserRole?.Name ?? "Bilinmeyen Rol",
                    CreatedAt = user.CreatedAt
                };

                return new AuthResponseDto
                {
                    Success = true,
                    Token = token,
                    User = userDto
                };
            }
            catch (Exception)
            {
                return new AuthResponseDto
                {
                    Success = false
                };
            }
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            try
            {
                // Kullanıcı kontrolü
                var user = await _context.Users
                    .Include(u => u.UserRole)
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower() && u.IsActive);

                if (user == null)
                {
                    return new AuthResponseDto
                    {
                        Success = false
                    };
                }

                // Şifre kontrolü
                if (!BCrypt.Net.BCrypt.Verify(request.Sifre, user.PasswordHash))
                {
                    return new AuthResponseDto
                    {
                        Success = false
                    };
                }

                // JWT token oluşturma
                var token = _jwtService.GenerateToken(user);

                // Kullanıcı DTO'su oluşturma
                var userDto = new UserDto
                {
                    Id = user.Id,
                    AdSoyad = user.AdSoyad,
                    Email = user.Email,
                    UserRoleId = user.UserRoleId,
                    RoleName = user.UserRole?.Name ?? "Bilinmeyen Rol",
                    CreatedAt = user.CreatedAt
                };

                // Son giriş zamanını güncelleme
                user.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return new AuthResponseDto
                {
                    Success = true,
                    Token = token,
                    User = userDto
                };
            }
            catch (Exception)
            {
                return new AuthResponseDto
                {
                    Success = false
                };
            }
        }

        public async Task<UserDto?> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.UserRole)
                .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                AdSoyad = user.AdSoyad,
                Email = user.Email,
                UserRoleId = user.UserRoleId,
                RoleName = user.UserRole?.Name ?? "Bilinmeyen Rol",
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<List<UserListDto>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Include(u => u.UserRole)
                .Where(u => u.IsActive)
                .Select(u => new UserListDto
                {
                    Id = u.Id,
                    AdSoyad = u.AdSoyad,
                    Email = u.Email,
                    UserRoleId = u.UserRoleId,
                    RoleName = u.UserRole.Name,
                    CreatedAt = u.CreatedAt,
                    IsActive = u.IsActive
                })
                .ToListAsync();

            return users;
        }

        public async Task<UserManagementResponseDto> UpdateUserRoleAsync(int requestingUserId, UpdateUserRoleRequestDto request)
        {
            try
            {
                // İzin kontrolü
                var canUpdate = await CanUpdateRoleAsync(requestingUserId, request.UserId, request.NewRoleId);
                if (!canUpdate)
                {
                    return new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Yetkiniz yok. Bu kullanıcının rolünü değiştirme yetkiniz bulunmamaktadır."
                    };
                }

                // Hedef kullanıcıyı bul
                var targetUser = await _context.Users
                    .Include(u => u.UserRole)
                    .FirstOrDefaultAsync(u => u.Id == request.UserId && u.IsActive);

                if (targetUser == null)
                {
                    return new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Kullanıcı bulunamadı."
                    };
                }

                // Yeni rolün var olduğunu kontrol et
                var newRole = await _context.UserRoles.FindAsync(request.NewRoleId);
                if (newRole == null)
                {
                    return new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Geçersiz rol."
                    };
                }

                // Rolü güncelle
                targetUser.UserRoleId = request.NewRoleId;
                targetUser.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Güncellenmiş kullanıcı bilgilerini döndür
                await _context.Entry(targetUser).Reference(u => u.UserRole).LoadAsync();
                var updatedUser = new UserListDto
                {
                    Id = targetUser.Id,
                    AdSoyad = targetUser.AdSoyad,
                    Email = targetUser.Email,
                    UserRoleId = targetUser.UserRoleId,
                    RoleName = targetUser.UserRole.Name,
                    CreatedAt = targetUser.CreatedAt,
                    IsActive = targetUser.IsActive
                };

                return new UserManagementResponseDto
                {
                    Success = true,
                    Message = "Kullanıcı rolü başarıyla güncellendi.",
                    Data = updatedUser
                };
            }
            catch (Exception)
            {
                return new UserManagementResponseDto
                {
                    Success = false,
                    Message = "Rol güncelleme sırasında bir hata oluştu."
                };
            }
        }

        public async Task<UserManagementResponseDto> DeleteUserAsync(int requestingUserId, int userIdToDelete)
        {
            try
            {
                // İzin kontrolü
                var canDelete = await CanDeleteUserAsync(requestingUserId, userIdToDelete);
                if (!canDelete)
                {
                    return new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Yetkiniz yok. Bu kullanıcıyı silme yetkiniz bulunmamaktadır. Sadece Müdür rolü kullanıcıları silebilir."
                    };
                }

                // Hedef kullanıcıyı bul
                var targetUser = await _context.Users
                    .Include(u => u.UserRole)
                    .FirstOrDefaultAsync(u => u.Id == userIdToDelete && u.IsActive);

                if (targetUser == null)
                {
                    return new UserManagementResponseDto
                    {
                        Success = false,
                        Message = "Kullanıcı bulunamadı."
                    };
                }

                // Kullanıcıyı pasif hale getir (soft delete)
                targetUser.IsActive = false;
                targetUser.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return new UserManagementResponseDto
                {
                    Success = true,
                    Message = "Kullanıcı başarıyla silindi."
                };
            }
            catch (Exception)
            {
                return new UserManagementResponseDto
                {
                    Success = false,
                    Message = "Kullanıcı silme sırasında bir hata oluştu."
                };
            }
        }

        public async Task<bool> CanUpdateRoleAsync(int requestingUserId, int targetUserId, int newRoleId)
        {
            var requestingUser = await _context.Users
                .Include(u => u.UserRole)
                .FirstOrDefaultAsync(u => u.Id == requestingUserId && u.IsActive);

            var targetUser = await _context.Users
                .Include(u => u.UserRole)
                .FirstOrDefaultAsync(u => u.Id == targetUserId && u.IsActive);

            if (requestingUser == null || targetUser == null)
                return false;

            // KURAL 1: Müdür dışındaki hiçbir rol kendi rolünü değiştiremez
            // Sadece müdür kendi rolünü değiştirebilir, diğer roller değiştiremez
            if (requestingUserId == targetUserId)
            {
                // Sadece müdür kendi rolünü değiştirebilir
                return requestingUser.UserRoleId == (int)UserRoleType.Mudur;
            }

            // KURAL 2: Müdür rolü olan kullanıcılar diğer herkesi yönetebilir
            if (requestingUser.UserRoleId == (int)UserRoleType.Mudur)
            {
                // Müdür başka bir müdürün rolünü değiştiremez (sadece silebilir)
                if (targetUser.UserRoleId == (int)UserRoleType.Mudur)
                    return false;

                return true;
            }

            // KURAL 3: Avukat rolü olan kullanıcılar
            if (requestingUser.UserRoleId == (int)UserRoleType.Avukat)
            {
                // Müdür rolündeki kullanıcıların rolünü değiştiremez
                if (targetUser.UserRoleId == (int)UserRoleType.Mudur)
                    return false;

                // Hedef rol müdür olamaz
                if (newRoleId == (int)UserRoleType.Mudur)
                    return false;

                return true;
            }

            // KURAL 4: Diğer roller (StajyerAvukat, OfisAsistani, MuhasebePersoneli, SadeceGoruntuleme)
            // başkalarının rolünü değiştiremez
            return false;
        }

        public async Task<bool> CanDeleteUserAsync(int requestingUserId, int targetUserId)
        {
            var requestingUser = await _context.Users
                .Include(u => u.UserRole)
                .FirstOrDefaultAsync(u => u.Id == requestingUserId && u.IsActive);

            var targetUser = await _context.Users
                .Include(u => u.UserRole)
                .FirstOrDefaultAsync(u => u.Id == targetUserId && u.IsActive);

            if (requestingUser == null || targetUser == null)
                return false;

            // Kendi hesabını silemez
            if (requestingUserId == targetUserId)
                return false;

            // Sadece müdür rolü (6) diğer kullanıcıları silebilir
            if (requestingUser.UserRoleId == (int)UserRoleType.Mudur)
            {
                return true; // Müdür herkesi silebilir (başka müdürler dahil)
            }

            // Diğer roller kullanıcı silemez
            return false;
        }
    }
}
