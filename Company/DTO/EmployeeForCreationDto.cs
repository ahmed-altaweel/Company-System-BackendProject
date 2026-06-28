using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
namespace Company.DTO
{
    public record EmployeeForCreationDto ([Required(ErrorMessage = "Employee name is a required field.")]
[MaxLength(30, ErrorMessage = "Maximum length for the Name is 30 characters.")]
string Name,
[Required(ErrorMessage = "Age is a required field.")]
int Age,
[Required(ErrorMessage = "Position is a required field.")]
[MaxLength(20, ErrorMessage = "Maximum length for the Position is 2 characters.")]
string Position
);
   
}
