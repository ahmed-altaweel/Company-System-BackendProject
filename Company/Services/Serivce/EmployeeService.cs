using Company.Constracts.Repository;
using Company.Logger;
using Company.DTO;
using Company.RequestFeauter;
using Company.Models;
using AutoMapper;
using System.Reflection;
using System.Dynamic;
using Company.Constracts;
using Company.Extentions;
namespace Company.Services.Serivce
{
    public class EmployeeService: IEmployeeService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly ILoggerManager _logger;
        private readonly IMapper _mapper;
        private readonly IEmployeeLinks _employeeLinks;
        public EmployeeService(IRepositoryManager repositoryManager, ILoggerManager logger,IMapper mapper,IEmployeeLinks
            dataShaper)
        {
            _repositoryManager = repositoryManager;
            _logger = logger;   
            _mapper = mapper;
            _employeeLinks = dataShaper;
        }

        public IEnumerable<EmployeeDTO> GetEmployees(Guid CompanyId,bool trackChange)
        {
            var company = _repositoryManager.company.GetCompany(CompanyId,trackChange);
            if (company is null)
                throw new CompanyNotFoundException(CompanyId);
            var EmployeesFromDb = _repositoryManager.employee.GetEmployees(CompanyId,trackChange);
            var employeesDTO = _mapper.Map<IEnumerable<EmployeeDTO>>(EmployeesFromDb);
            return employeesDTO;
        }

        public EmployeeDTO GetEmployee(Guid CompanyId ,Guid EmployeeId,bool trackChange)
        {
            var company = _repositoryManager.company.GetCompany(CompanyId, trackChange);
            if (company is null)
                throw new CompanyNotFoundException(CompanyId);

            var employee = _repositoryManager.employee.GetEmployee(CompanyId, EmployeeId, trackChange);
            if (employee is null)
                throw new EmployeeNotFoundException(EmployeeId);

            return _mapper.Map<EmployeeDTO>(employee);
        }
        public EmployeeDTO CreateEmployee(Guid CompanyId, EmployeeForCreationDto employee)
        {
            var company = _repositoryManager.company.GetCompany(CompanyId, false);
            if (company is null)
                throw new CompanyNotFoundException(CompanyId);
          var  emp = _mapper.Map<Employee>(employee);
            emp.CompanyId = CompanyId;
            _repositoryManager.employee.CreateEmployee(emp);
            _repositoryManager.save();
            return _mapper.Map<EmployeeDTO>(emp);
            
        }
       

        public void DeleteEmployee(Guid CompanyId,Guid id,bool trackChange)
        {
            var company = _repositoryManager.company.GetCompany(CompanyId, trackChange);
            if (company is null)
                throw new CompanyNotFoundException(CompanyId);
            var employeeForCompany = _repositoryManager.employee.GetEmployee(CompanyId, id,
            trackChange);
            if (employeeForCompany is null)
                throw new EmployeeNotFoundException(id);
            _repositoryManager.employee.DeleteEmployee(employeeForCompany);
            _repositoryManager.save();


        }

        public (EmployeeForUpdateDto employeeToPatch,Employee employeeEntity) GetEmployeeForPatch(Guid CompanyId,Guid id ,bool companyTrackChange,bool empTrackChange)
        {
            var company = _repositoryManager.company.GetCompany(CompanyId, companyTrackChange);
            if (company is null)
                throw new CompanyNotFoundException(CompanyId);
            var employeeEntity = _repositoryManager.employee.GetEmployee(CompanyId, id, empTrackChange);
            if (employeeEntity is null)
                throw new EmployeeNotFoundException(id);
            var employeeToPatch = _mapper.Map<EmployeeForUpdateDto>(employeeEntity);
            return (employeeToPatch, employeeEntity);
        }

        public void SaveChangesForPatch(EmployeeForUpdateDto empToPatch, Employee emp)
        {
            _mapper.Map(empToPatch, emp);
            _repositoryManager.save();
        }

        public async Task<IEnumerable<EmployeeDTO>> GetEmployeesAsync(Guid CompanyId,EmployeeParameters employeeParameters,bool trackChange)
        {
            var company = _repositoryManager.company.GetCompany(CompanyId, trackChange);
            if (company is null)
                throw new CompanyNotFoundException(CompanyId);
            var employee = await _repositoryManager.employee.GetEmployeesAsync(CompanyId, employeeParameters, trackChange);
            var employeemapper= _mapper.Map<IEnumerable<EmployeeDTO>>(employee);
            return employeemapper;
        }

        public async Task<(LinkResponse linkResponse , MetaData metaData)>GetEmployeesAsyncPaged(Guid companyId, LinkParameters linksParameters, bool trackChanges)
        {

            if (!linksParameters.EmployeeParameters.ValidAgeRange)
                throw new MaxAgeRangeBadRequestExceptions();
            var company = await _repositoryManager.company.GetCompanyAsync(companyId, trackChanges);
            if (company is null)
                throw new CompanyNotFoundException(companyId);

            var employeesWithMetaData = await _repositoryManager.employee
            .GetEmployeesAsyncPaged(companyId, linksParameters.EmployeeParameters, trackChanges);
            var employeesDto =
            _mapper.Map<IEnumerable<EmployeeDTO>>(employeesWithMetaData);
            var links = _employeeLinks.TryGenerateLinks(employeesDto, linksParameters.EmployeeParameters.Fields, companyId, linksParameters.Context);
            return (links, employeesWithMetaData.MetaData);
        }



    }
}
