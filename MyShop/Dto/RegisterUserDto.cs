using System.ComponentModel.DataAnnotations;

namespace MyShop.Dto
{
    public class RegisterUserDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [Required]
        [MaxLength (6)]
        public string Password { get; set; }


    }
}
