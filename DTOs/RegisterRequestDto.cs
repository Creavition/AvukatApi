using System.ComponentModel.DataAnnotations;
using AvukatApi.Models;

namespace AvukatApi.DTOs
{
    public class RegisterRequestDto
    {
        [Required(ErrorMessage = "Ad Soyad gerekli")]
        [StringLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email gerekli")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        [StringLength(150, ErrorMessage = "Email en fazla 150 karakter olabilir")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre gerekli")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6, en fazla 100 karakter olmalı")]
        public string Sifre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre onayı gerekli")]
        [Compare("Sifre", ErrorMessage = "Şifreler eşleşmiyor")]
        public string SifreTekrar { get; set; } = string.Empty;

        [Required(ErrorMessage = "Rol seçimi gerekli")]
        public int UserRoleId { get; set; }
    }
}
