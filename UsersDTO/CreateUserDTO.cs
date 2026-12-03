using System.ComponentModel.DataAnnotations;

namespace LernWebBro.UsersDTO
{
    public record CreateUserDTO
    (
        [Required]
        [MinLength(2)]
        [MaxLength(20)]
        string Name,
        [Range(1, 120)]
        int Age,
        [Required]
        [EmailAddress]
        string Email,
        [Required]
        [MinLength(8)]
        [MaxLength(35)]
        string Password
    );
}
