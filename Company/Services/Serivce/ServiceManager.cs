using Company.Constracts.Repository;
using Company.Logger;
using Company.Mapping;
using Company.Constracts;
using Company.DTO;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Company.Models;

namespace Company.Services.Serivce
{
    public sealed class ServiceManager: IServiceManager
    {
        private readonly Lazy<ICompanyService> _icompanyService;
        private readonly Lazy<IEmployeeService> _iemployeeService;
        private readonly Lazy<IAuthenticationService> _authenticationService;
        

        public ServiceManager(IRepositoryManager repositoryManager,ILoggerManager logger, IMapper mapper
            ,IEmployeeLinks dataShaper,UserManager<User> userManager,IConfiguration configuration)
        {
            _icompanyService = new Lazy<ICompanyService>(() => new CompanyService(repositoryManager, logger,mapper));
            _iemployeeService = new Lazy<IEmployeeService>(() => new EmployeeService(repositoryManager, logger,mapper,dataShaper));
            _authenticationService = new Lazy<IAuthenticationService>(() => new AuthenticationService(logger, mapper, userManager, configuration));
        }

        public ICompanyService CompanyService =>  _icompanyService.Value;
        public IEmployeeService EmployeeService => _iemployeeService.Value;
        public IAuthenticationService AuthenticationService => _authenticationService.Value;
    }
}
