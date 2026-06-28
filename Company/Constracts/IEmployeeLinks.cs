using Company.DTO;
using Company.RequestFeauter;
namespace Company.Constracts
{
    public interface IEmployeeLinks
    {
        LinkResponse TryGenerateLinks(IEnumerable<EmployeeDTO> employeesDto, string fields, Guid companyId, HttpContext httpContext);
    }
}
