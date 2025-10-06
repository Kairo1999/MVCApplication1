using System.ComponentModel.DataAnnotations;

namespace MVCApplication.Models
{
    public class RegisterViewModel
    {
        //pro pregistraci uživatele údaje jsou povinné nebo neplatné formáty
        [Required(ErrorMessage = "Email je povinný.")]
        [EmailAddress(ErrorMessage = "Neplatný formát emailu.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Jméno je povinné.")]
        //reprezentuje hodnotu hesla
        [DataType(DataType.Password)]
        public string Heslo { get; set; }

        [Required(ErrorMessage = "Potvrzení hesla je povinné.")]
        [DataType(DataType.Password)]
        [Compare("Heslo", ErrorMessage = "Hesla se neshodují.")]
        public string PotvrzeniHesla { get; set; }
    }
}
