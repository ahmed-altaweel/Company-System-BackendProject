using Company.Context;
namespace Company.Constracts.Repository
{
    public sealed class RepositoryManager : IRepositoryManager
    {
        private readonly RepositoryContext _repositoryContext;
        private readonly Lazy<CompanyRepository> _companyRepository;
        private readonly Lazy<EmployeeRepository> _employeeRepository;

        public RepositoryManager(RepositoryContext repoContext)
        {
            _repositoryContext = repoContext;
            _companyRepository = new Lazy<CompanyRepository>(() => new CompanyRepository(repoContext));
            _employeeRepository = new Lazy<EmployeeRepository>(() => new EmployeeRepository(repoContext));
        }

        public ICompanyRepository company => _companyRepository.Value;
        public IEmployeeRepository employee => _employeeRepository.Value;
        public void save() => _repositoryContext.SaveChanges();
        public async Task SaveAsync() => await _repositoryContext.SaveChangesAsync();
    }
}
