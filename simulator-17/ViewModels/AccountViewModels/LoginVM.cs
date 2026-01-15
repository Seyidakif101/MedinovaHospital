using System.ComponentModel.DataAnnotations;

namespace simulator_17.ViewModels.AccountViewModels
{
    public class LoginVM
    {
        [Required,EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, MaxLength(100),MinLength(6),DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
