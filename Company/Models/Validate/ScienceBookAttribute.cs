using System.ComponentModel.DataAnnotations;
using Company.DTO;
namespace Company.Models.Validate
{
    public class ScienceBookAttribute : ValidationAttribute
    {
        public BookGenre Genre { get; set; }
        public string Error => $"The genre if the book must be {BookGenre.Science}";


        public ScienceBookAttribute(BookGenre g)
        {
            Genre = g;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var book = (Book)validationContext.ObjectInstance;
            if (!book.Genre.Equals(Genre))
            {
                return new ValidationResult(Error);
            }
            return ValidationResult.Success;
        }
    }
}
