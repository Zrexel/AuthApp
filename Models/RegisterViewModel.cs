using System.ComponentModel.DataAnnotations;

namespace AuthorizationApp.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Не вказано логін")]
        public string Login { get; set; }

        [Required(ErrorMessage = "Не вказано Email")]
        [EmailAddress(ErrorMessage = "Некоректний формат Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Не вказано пароль")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}