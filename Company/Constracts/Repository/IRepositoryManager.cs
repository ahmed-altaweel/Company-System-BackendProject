namespace Company.Constracts.Repository
{
    public interface IRepositoryManager
    {
        ICompanyRepository company { get; }
        IEmployeeRepository employee { get; }

        void save();
        Task SaveAsync();
    }
}
