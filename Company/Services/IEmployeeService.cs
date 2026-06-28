using Company.DTO;
using Company.Models;
using Company.RequestFeauter;
using Company.Constracts.Repository;
using System.Dynamic;
namespace Company.Services
{
    public interface IEmployeeService
    {
        IEnumerable<EmployeeDTO> GetEmployees(Guid CompanyId, bool trackChange);
        EmployeeDTO GetEmployee(Guid CompanyId, Guid EmployeeId, bool trackChange);
        EmployeeDTO CreateEmployee(Guid CompanyId, EmployeeForCreationDto employee);

        void DeleteEmployee(Guid CompanyId, Guid id, bool trackChange);
        (EmployeeForUpdateDto employeeToPatch, Employee employeeEntity) GetEmployeeForPatch(Guid CompanyId, Guid id, bool compTrackCange, bool empTrackChange);
        void SaveChangesForPatch(EmployeeForUpdateDto employeeToPatch, Employee employeeEntity);
        Task<IEnumerable<EmployeeDTO>> GetEmployeesAsync(Guid companyId,
                        EmployeeParameters employeeParameters, bool trackChanges);

        Task<(LinkResponse linkResponse, MetaData metaData)> GetEmployeesAsyncPaged(Guid
companyId, LinkParameters employeeParameters, bool trackChanges);


    }
}
