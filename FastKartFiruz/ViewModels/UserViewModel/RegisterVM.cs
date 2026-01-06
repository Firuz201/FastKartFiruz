using System.ComponentModel.DataAnnotations;

namespace FastKartFiruz.ViewModels.UserViewModel
{
    public class RegisterVM
    {
        [Required, MaxLength(256), MinLength(6)]
        public string FullName { get; set; }
        [Required, MaxLength(256), MinLength(6)]
        public string UserName { get; set; }
        [Required, EmailAddress]
        public string EmailAddress { get; set; }
        [Required, MaxLength(256), MinLength(6), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
