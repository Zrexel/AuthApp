using System.ComponentModel.DataAnnotations;

namespace AuthorizationApp.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Не вказано логін")]
        public string Login { get; set; }

        [Required(ErrorMessage = "Не вказано пароль")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}