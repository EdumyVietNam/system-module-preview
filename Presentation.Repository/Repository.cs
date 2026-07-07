using Microsoft.EntityFrameworkCore;
using Presentation.Context.CoreDBModelContext;
using System.Linq.Expressions;

namespace Presentation.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>();
        }

        public void Add(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            _dbSet.Add(entity);
        }

        public void AddRange(IEnumerable<T> entities)
        {
            var entityList = ValidateEntityCollection(entities, nameof(entities));
            _dbSet.AddRange(entityList);
        }

        public void Update(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            _dbSet.Update(entity);
        }

        public void Update(IEnumerable<T> entities)
        {
            var entityList = ValidateEntityCollection(entities, nameof(entities));
            _dbSet.UpdateRange(entityList);
        }

        public void Delete(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            _dbSet.Remove(entity);
        }

        public void Delete(Expression<Func<T, bool>> where)
        {
            ArgumentNullException.ThrowIfNull(where);
            var entities = _dbSet.Where(where).ToList();
            if (entities.Count == 0) return;
            _dbSet.RemoveRange(entities);
        }

        public T GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Id must be greater than zero.");
            EnsureSingleIntegerPrimaryKey();
            return _dbSet.Find(id)!;
        }

        public T Get(Expression<Func<T, bool>> where,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
        {
            ArgumentNullException.ThrowIfNull(where);
            var query = ApplyOrder(_dbSet.Where(where), orderBy);
            return query.FirstOrDefault()!;
        }

        public TDestination Get<TDestination>(
            Expression<Func<T, bool>> where,
            Expression<Func<T, TDestination>> selector,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
        {
            ArgumentNullException.ThrowIfNull(where);
            ArgumentNullException.ThrowIfNull(selector);
            var query = ApplyOrder(_dbSet.Where(where), orderBy);
            return query.Select(selector).FirstOrDefault()!;
        }

        public IEnumerable<T> GetAll(
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
        {
            var query = ApplyOrder(_dbSet, orderBy);
            return query.ToList();
        }

        public IEnumerable<T> GetMany(
            Expression<Func<T, bool>> where,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
        {
            ArgumentNullException.ThrowIfNull(where);
            var query = ApplyOrder(_dbSet.Where(where), orderBy);
            return query.ToList();
        }

        public IEnumerable<TDestination> GetMany<TDestination>(
            Expression<Func<T, bool>> where,
            Expression<Func<T, TDestination>> selector,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
        {
            ArgumentNullException.ThrowIfNull(where);
            ArgumentNullException.ThrowIfNull(selector);
            var query = ApplyOrder(_dbSet.Where(where), orderBy);
            return query.Select(selector).ToList();
        }

        public IEnumerable<TDestination> GetMany<TDestination>(
            Expression<Func<T, bool>> where,
            Func<T, TDestination> selector)
        {
            ArgumentNullException.ThrowIfNull(where);
            ArgumentNullException.ThrowIfNull(selector);
            return _dbSet.Where(where).AsEnumerable().Select(selector).ToList();
        }

        public IQueryable<T> AsQueryable() => _dbSet.AsQueryable();

        public void SaveChanges() => _context.SaveChanges();

        private static IQueryable<TQuery> ApplyOrder<TQuery>(
            IQueryable<TQuery> query,
            Func<IQueryable<TQuery>, IOrderedQueryable<TQuery>>? orderBy)
            => orderBy is null ? query : orderBy(query);

        private static List<T> ValidateEntityCollection(IEnumerable<T> entities, string parameterName)
        {
            ArgumentNullException.ThrowIfNull(entities);
            var entityList = entities.ToList();
            if (entityList.Any(entity => entity is null))
                throw new ArgumentException("Entity collection cannot contain null items.", parameterName);
            return entityList;
        }

        private void EnsureSingleIntegerPrimaryKey()
        {
            var entityType = _context.Model.FindEntityType(typeof(T))
                ?? throw new InvalidOperationException($"{typeof(T).Name} is not part of the current DbContext model.");
            var primaryKey = entityType.FindPrimaryKey();
            if (primaryKey is null || primaryKey.Properties.Count != 1)
                throw new InvalidOperationException($"{typeof(T).Name} must have exactly one primary key to use {nameof(GetById)}.");
            var keyProperty = primaryKey.Properties[0];
            if (keyProperty.ClrType != typeof(int))
                throw new InvalidOperationException($"{typeof(T).Name}.{keyProperty.Name} must be an int primary key to use {nameof(GetById)}.");
        }
    }
}
