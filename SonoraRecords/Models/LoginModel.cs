using System.ComponentModel.DataAnnotations;

namespace SonoraRecords.Models
{
    public class LoginModel
    {
        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class AdminLoginModel
    {
        [Display(Name = "Kullanıcı adı")]
        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        public string Username { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class SignUpModel
    {
        [Display(Name = "Ad soyad")]
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(80)]
        public string FullName { get; set; }

        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola zorunludur.")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Parola en az 6 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Parola tekrar")]
        [Compare("Password", ErrorMessage = "Parolalar aynı değil.")]
        [DataType(DataType.Password)]
        public string PasswordAgain { get; set; }
    }
}
