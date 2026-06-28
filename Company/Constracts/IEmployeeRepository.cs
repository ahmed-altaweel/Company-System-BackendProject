using Company.Models;
using Company.RequestFeauter;
namespace Company.Constracts
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> GetEmployees(Guid CompanyId, bool trackChange);
        Task<IEnumerable<Employee>> GetEmployeesAsync(Guid companyId, EmployeeParameters employeeParameters, bool trackChange);
        Employee GetEmployee(Guid CompanyId, Guid EmployeeID, bool trackChange);
        Task<PagedList<Employee>> GetEmployeesAsyncPaged(Guid companyId,
EmployeeParameters employeeParameters, bool trackChanges);
        void CreateEmployee( Employee employee);
        void DeleteEmployee(Employee employee);
    }
}
