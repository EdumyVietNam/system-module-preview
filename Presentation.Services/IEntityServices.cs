using Presentation.Model;
using System.Linq.Expressions;

namespace Presentation.Services
{
    public interface IEntityServices<T> where T : class
    {
        void Add(T entity);
        void AddRange(IEnumerable<T> entities);
        void Update(T entity);
        void Update(IEnumerable<T> entity);
        void Delete(T entity);
        T GetById(int id);
        T Get(Expression<Func<T, bool>> where);
        /// <summary>Builds a deferred query. Execute it before the owning DbContext is disposed.</summary>
        IQueryable<T> GetMany(
            Expression<Func<T, bool>> where,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null);
        IEnumerable<T> GetAll();

        Task<bool> IsDuplicateCode(string code, int? id = null);
        void SaveChanges();
    }
}
