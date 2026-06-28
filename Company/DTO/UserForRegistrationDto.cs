using System.ComponentModel.DataAnnotations;

namespace Company.DTO
{
    public record UserForRegistrationDto
    {
        public string ? FirstName { get;init; }
        public string ? LastName { get; init; }
        [Required(ErrorMessage="UserName is Required")]
        public string? UserName { get; init; }
        [Required(ErrorMessage ="Password is Required")]
        public string? Password { get; init; }
        public string? Email { get; init; }
        public string PhoneNumber { get; init; }
        public ICollection<string> Roles { get; init; }
    }
}
