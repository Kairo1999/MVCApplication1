using System.ComponentModel.DataAnnotations;

namespace MVCApplication.Models
{
    public class LoginViewModel
    {
        [Required]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Heslo { get; set; }
    }
}
