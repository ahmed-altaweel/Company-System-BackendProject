using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace Company.Models
{
    public class Company
    {
        [Column("CompanyId")]
        public Guid Id { get; set; }

        [Required(ErrorMessage="Company Name is a required")]
        [MaxLength(60,ErrorMessage ="The Lenght is more than 60")]
        public string? Name { get; set; }

        [Required(ErrorMessage ="The Company Address is required")]
        [MaxLength (60,ErrorMessage ="The Compay Address is more the 60 charactera")]
        public string? Address { get; set; }
        public string ? Country { get; set; }

        public ICollection<Employee>? Employees { get; set; }



    }
}
