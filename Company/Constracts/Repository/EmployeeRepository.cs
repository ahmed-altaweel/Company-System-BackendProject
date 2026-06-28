using Company.Context;
using Company.Models;
using Company.RequestFeauter;
using Microsoft.EntityFrameworkCore;

namespace Company.Constracts.Repository
{
    public class EmployeeRepository : RepositoryBase<Models.Employee>, IEmployeeRepository
    {
        public EmployeeRepository(RepositoryContext repositoryContext) : base(repositoryContext) { }
        public IEnumerable<Employee> GetEmployees(Guid CompanyId, bool trackChange)
        {
            return FindByConditions(e => e.CompanyId.Equals(CompanyId), trackChange).OrderBy(e => e.Name).ToList();

        }

        public Employee GetEmployee(Guid CompanyId, Guid EmployeeId, bool tarckChange)
        {
            var employee = FindByConditions(e => e.CompanyId.Equals(CompanyId) && e.Id.Equals(EmployeeId), tarckChange).FirstOrDefault();
            return employee;
        }

        public void CreateEmployee(Employee employee)
        {
            Create(employee);
        }

        public void DeleteEmployee(Employee employee)
        {
            Delete(employee);
        }

        public async Task<IEnumerable<Employee>> GetEmployeesAsync(Guid CompnayId, EmployeeParameters employeeParameters, bool trackChange)
        {
            var employee = await FindByConditions(e => e.CompanyId.Equals(CompnayId), trackChange).OrderBy(e => e.Name).Skip((employeeParameters.PageNumber - 1) *
                employeeParameters.PageSize).Take(employeeParameters.PageSize).ToListAsync();
            return employee;
        }
        public async Task<PagedList<Employee>> GetEmployeesAsyncPaged(Guid companyId, EmployeeParameters employeeParameters, bool trackChanges)
        {
            var query = FindByConditions(e => e.CompanyId.Equals(companyId), trackChanges).FilterEmployees(employeeParameters.MinAge, employeeParameters.MaxAge)
                .Search(employeeParameters.SearchTerm).Sort(employeeParameters.OrderBy);
            var count = query.Count();
            var employees = query
           .Skip((employeeParameters.PageNumber - 1) * employeeParameters.PageSize).Take(employeeParameters.PageSize)
            .ToList();

            // var count = await FindByConditions(e => e.CompanyId.Equals(companyId), trackChanges).CountAsync();

            return PagedList<Employee>
            .ToPagedList(employees, count, employeeParameters.PageNumber,
           employeeParameters.PageSize);
        }

    }
}
