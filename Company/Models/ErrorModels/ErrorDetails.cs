using System.Text.Json;
namespace Company.Models.ErrorModels
{
    public class ErrorDetails
    {
        public int statusCode { get; set; }
        public string ? Message { get; set; }
        public override string ToString() => JsonSerializer.Serialize(this);
    }
}
