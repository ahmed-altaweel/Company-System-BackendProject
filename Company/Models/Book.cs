using System.ComponentModel.DataAnnotations;
using Company.Models.Validate;
using Company.DTO;
namespace Company.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Range(10, int.MaxValue)]
        public int Price { get; set; }

        [ScienceBook(BookGenre.Science)]
        public string ? Genre { get; set; }
    }
}
