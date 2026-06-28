namespace Company.Constracts
{
    public interface ICompanyRepository
    {
        IEnumerable<Models.Company> GetAllCompanies(bool trackChange);
        Models.Company GetCompany(Guid id, bool trackChange);
        void CreateCompany(Models.Company company);
        void DeleteCompany(Models.Company company);


        Task<IEnumerable<Models.Company>> GetAllCompaniesAsync(bool trackChange);
        Task<Models.Company> GetCompanyAsync(Guid id, bool trackChange);
        
        
    }
}
