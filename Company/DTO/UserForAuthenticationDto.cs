using System.ComponentModel.DataAnnotations;
namespace Company.DTO
{
    public record UserForAuthenticationDto
    {
        [Required(ErrorMessage="User name is required")]
        public string? UserName { get; init; }
        
        [Required(ErrorMessage ="Passwored is required")]
        public string ? Password { get; init; }

    }
}
