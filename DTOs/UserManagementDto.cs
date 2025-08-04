namespace AvukatApi.DTOs
{
    public class UpdateUserRoleRequestDto
    {
        public int UserId { get; set; }
        public int NewRoleId { get; set; }
    }

    public class UserListDto
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int UserRoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }

    public class UserManagementResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
    }

    public class DeleteUserRequestDto
    {
        public int UserId { get; set; }
    }
}
