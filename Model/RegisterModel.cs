using System.ComponentModel.DataAnnotations;

namespace Backend_Kasir.Model
{
    public class RegisterModel
    {
        public required string Username { get; set; }
        [EmailAddress]
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required string NamaLengkap { get; set; }
        [MinLength(11), MaxLength(15)]
        public required string NoHp { get; set; }
    }
}
