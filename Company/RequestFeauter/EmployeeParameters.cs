
namespace Company.RequestFeauter
{
    public class EmployeeParameters : RequestParameters
    {
        public EmployeeParameters() => OrderBy = "name";
        public uint MinAge { get; set; } = 0;
        public uint MaxAge { get; set; } = 100;

        public bool ValidAgeRange => MaxAge > MinAge;
        public string? SearchTerm { get; set; }
        public string? Fields { get; set; }
    }
}
