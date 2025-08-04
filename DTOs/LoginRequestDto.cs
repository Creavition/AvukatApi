using System.ComponentModel.DataAnnotations;

namespace AvukatApi.DTOs
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "Email gerekli")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre gerekli")]
        public string Sifre { get; set; } = string.Empty;
    }
}
