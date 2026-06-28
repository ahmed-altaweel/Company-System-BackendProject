using System.Linq.Expressions;
using Company.Context;
using Microsoft.EntityFrameworkCore;
namespace Company.Constracts
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {

        protected RepositoryContext repositoryContext;
        public RepositoryBase(RepositoryContext repoContext) => repositoryContext = repoContext;

        public IQueryable<T> FindAll(bool trackChanges) => !trackChanges ? repositoryContext.Set<T>()
            .AsNoTracking() : repositoryContext.Set<T>();

        public IQueryable<T> FindByConditions(Expression<Func<T, bool>> expression, bool trackChanges) =>
            !trackChanges ? repositoryContext.Set<T>().Where(expression).AsNoTracking() :
            repositoryContext.Set<T>().Where(expression);

        public void Create(T entity) => repositoryContext.Set<T>().Add(entity);
        public void Delete(T entity) => repositoryContext.Set<T>().Remove(entity);
        public void Update(T entity) => repositoryContext.Set<T>().Update(entity);
    }
}
