using Company.Extentions;
namespace Company.Extentions
{
    public class EmployeeNotFoundException :NotFoundExceptions
    {
        public EmployeeNotFoundException(Guid EmployeeId)
            :base($"Employee with id: {EmployeeId} doesn't exist in the database") { }
    }
}
