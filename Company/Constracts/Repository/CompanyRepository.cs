using Company.Context;
using Microsoft.EntityFrameworkCore;

namespace Company.Constracts.Repository
{
    public class CompanyRepository : RepositoryBase<Models.Company>, ICompanyRepository
    {
        public CompanyRepository(RepositoryContext repositoryContext) : base(repositoryContext) { }

        public IEnumerable<Models.Company> GetAllCompanies(bool trackChange) => FindAll(trackChange).OrderBy(c => c.Name).ToList();
        public Models.Company GetCompany(Guid id, bool trackChange) => FindByConditions(c => c.Id.Equals(id), trackChange).FirstOrDefault();
        public void CreateCompany(Models.Company company) => Create(company);
        public void DeleteCompany(Models.Company company) => Delete(company);


        public async Task<IEnumerable<Models.Company>> GetAllCompaniesAsync(bool trackChange)
        {
            return await FindAll(trackChange).OrderBy(c => c.Name).ToListAsync();
        }
        public async Task<Models.Company> GetCompanyAsync(Guid id, bool trackChange)
        {
            return await FindByConditions(c => c.Id.Equals(id), trackChange).FirstOrDefaultAsync();
        }
    }
}