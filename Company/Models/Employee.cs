using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace Company.Models
{
    public class Employee
    {

        [Column("EmployeeId")]
        public Guid Id { get; set; }

        [Required(ErrorMessage="The Employee name is required")]
        [MaxLength(60,ErrorMessage ="the employee name is more than 60 characters")]
        public string ? Name { get; set; }

        [Required(ErrorMessage = "Age is a required field.")]
          public int? Age { get; set; }
        [Required(ErrorMessage = "Position is a required field.")]
        [MaxLength(20, ErrorMessage = "Maximum length for the Position is 20 characters.")]
        public string? Position { get; set; }

        [ForeignKey(nameof(Company))]
        public Guid CompanyId { get; set; }

        public Company? Company { get; set; }


    }
}
