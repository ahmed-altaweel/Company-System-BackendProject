using Company.DTO;
namespace Company.Services
{
    public interface ICompanyService
    {
        IEnumerable<CompanyDTO> GetAllCompanies(bool trackChanges);
        CompanyDTO GetCompany(Guid id, bool trackChange);
        CompanyDTO CreateCompany(CompanyForCreationDto company);
        void DeleteCompany(Guid companyId, bool trackChanges);
        
        Task<IEnumerable<CompanyDTO>> GetAllCompaniesAsync(bool trackChanges);
        Task<CompanyDTO> GetCompanyAsync(Guid id, bool trackChange);
        Task<CompanyDTO> CreateCompanyAsync(CompanyForCreationDto company);
        Task DeleteCompanyAsync(Guid CompanyID, bool trackChanges);

    }
}
