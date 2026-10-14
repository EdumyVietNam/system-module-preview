using Presentation.Model;
using System.Linq.Expressions;

namespace Presentation.Repository
{
    public interface IRepository<T> where T : class
    {
        void Add(T entity);
        void AddRange(IEnumerable<T> entities);
        void Update(T entity);
        void Update(IEnumerable<T> entities);
        void Delete(T entity);
        void Delete(Expression<Func<T, bool>> where);
        T GetById(int id);
        T Get(Expression<Func<T, bool>> where,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null);
        TDestination Get<TDestination>(
            Expression<Func<T, bool>> where,
            Expression<Func<T, TDestination>> selector,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null);
        IEnumerable<T> GetAll(Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null);
        /// <summary>Builds a deferred query. Execute it before the owning DbContext is disposed.</summary>
        IQueryable<T> GetMany(
            Expression<Func<T, bool>> where,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null);
        IQueryable<TDestination> GetMany<TDestination>(
            Expression<Func<T, bool>> where,
            Expression<Func<T, TDestination>> selector,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null);
        IQueryable<T> AsQueryable();
        void SaveChanges();
    }
}
