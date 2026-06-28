using Company.Services;
using Company.DTO;
using AutoMapper;
using Company.Constracts.Repository;
using Company.Logger;
using Company.Extentions;
namespace Company.Services.Serivce
{
    internal sealed class CompanyService: ICompanyService
    {
        public readonly IRepositoryManager _repositoryManager;
        private readonly ILoggerManager _logger;
        private readonly IMapper _mapper;

        public CompanyService(IRepositoryManager repositoryManager,ILoggerManager logger,IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _logger = logger;
            _mapper = mapper;
        }

        public IEnumerable<CompanyDTO> GetAllCompanies(bool trackChange)
        {
            
                var companies = _repositoryManager.company.GetAllCompanies(trackChange);

                var companiesDTO = _mapper.Map<IEnumerable<CompanyDTO>>(companies);
              return companiesDTO; 
        }
      //  public IRepositoryManager GetRepository() { return _repositoryManager; }

        public CompanyDTO GetCompany(Guid id,bool trackChange)
        {
            var company = _repositoryManager.company.GetCompany(id, trackChange);
            if (company == null)
            {
                throw new CompanyNotFoundException(id);
            }
            var companyDto = _mapper.Map<CompanyDTO>(company);
            return companyDto;
        }

        public CompanyDTO CreateCompany(CompanyForCreationDto companyDto)
        {
            var companyEntity = _mapper.Map<Models.Company>(companyDto);
            _repositoryManager.company.CreateCompany(companyEntity);
            _repositoryManager.save();
            var companyToReturn = _mapper.Map<CompanyDTO>(companyEntity);
            return companyToReturn;
        }
        public void DeleteCompany(Guid companyId, bool trackChanges)
        {
            var company = _repositoryManager.company.GetCompany(companyId, trackChanges);
            if (company is null)
                throw new CompanyNotFoundException(companyId);
            _repositoryManager.company.DeleteCompany(company);
            _repositoryManager.save();
        }
        private async Task<Models.Company> GetCompanyAndCheckIfItExists(Guid id, bool trackChanges)
        {
            var company = await _repositoryManager.company.GetCompanyAsync(id, trackChanges);
            if (company is null)
                throw new CompanyNotFoundException(id);
            return company;
        }

        public async Task<IEnumerable<CompanyDTO>> GetAllCompaniesAsync(bool trackChange)
        {
            var companies = await _repositoryManager.company.GetAllCompaniesAsync(trackChange);
            var companyMapper = _mapper.Map<IEnumerable<CompanyDTO>>(companies);
            return companyMapper;

        }

        public async Task<CompanyDTO> GetCompanyAsync(Guid companyId,bool trackChange)
        {
            var company = await GetCompanyAndCheckIfItExists(companyId, trackChange);
            var companyMapper = _mapper.Map<CompanyDTO>(company);
            return companyMapper; ;
        }
        public async Task<CompanyDTO> CreateCompanyAsync(CompanyForCreationDto companyForCreation)
        {
            var companyEntity = _mapper.Map<Models.Company>(companyForCreation);
            _repositoryManager.company.CreateCompany(companyEntity);
            await _repositoryManager.SaveAsync();
            return _mapper.Map<CompanyDTO>(companyEntity);
        }


        public async Task DeleteCompanyAsync(Guid id ,bool trackChange)
        {
            var company = await GetCompanyAndCheckIfItExists(id, trackChange);

            _repositoryManager.company.DeleteCompany(company);
            await _repositoryManager.SaveAsync();

        }

    }
}
