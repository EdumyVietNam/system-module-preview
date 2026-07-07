using Presentation.Common.Constants;
using Presentation.Repository;
using System.Linq.Expressions;
using System.Reflection;

namespace Presentation.Services
{
    public class EntityServices<T> : IEntityServices<T> where T : class
    {
        private readonly IRepository<T> _repository;

        public EntityServices(IRepository<T> repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public virtual void Add(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            _repository.Add(entity);
        }

        public virtual void AddRange(IEnumerable<T> entities)
        {
            var entityList = ValidateEntityCollection(entities, nameof(entities));

            _repository.AddRange(entityList);
        }

        public virtual void Update(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            _repository.Update(entity);
        }

        public virtual void Update(IEnumerable<T> entity)
        {
            var entityList = ValidateEntityCollection(entity, nameof(entity));

            _repository.Update(entityList);
        }

        public virtual void Delete(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            _repository.Delete(entity);
        }

        public virtual T GetById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Id must be greater than zero.");
            }

            return _repository.GetById(id);
        }

        public virtual T Get(Expression<Func<T, bool>> where)
        {
            ArgumentNullException.ThrowIfNull(where);

            return _repository.Get(where);
        }

        public virtual IEnumerable<T> GetMany(
            Expression<Func<T, bool>> where,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
        {
            ArgumentNullException.ThrowIfNull(where);

            return orderBy is null
                ? _repository.GetMany(where)
                : _repository.GetMany(where, orderBy);
        }

        public virtual IEnumerable<T> GetAll()
        {
            return _repository.GetAll();
        }

        public virtual Task<bool> IsDuplicateCode(string code, int? id = null)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return Task.FromResult(false);
            }

            var codeProperty = GetPublicInstanceProperty("Code");
            if (codeProperty is null || codeProperty.PropertyType != typeof(string))
            {
                return Task.FromResult(false);
            }

            var parameter = Expression.Parameter(typeof(T), "entity");
            var predicate = BuildCodePredicate(parameter, codeProperty, code.Trim());
            predicate = ApplyIdExclusion(parameter, predicate, id);
            predicate = ApplyDeletedStatusExclusion(parameter, predicate);

            var lambda = Expression.Lambda<Func<T, bool>>(predicate, parameter);

            return Task.FromResult(_repository.AsQueryable().Any(lambda));
        }

        public virtual void SaveChanges()
        {
            _repository.SaveChanges();
        }

        private static List<T> ValidateEntityCollection(IEnumerable<T> entities, string parameterName)
        {
            ArgumentNullException.ThrowIfNull(entities);

            var entityList = entities.ToList();
            if (entityList.Count == 0)
            {
                throw new ArgumentException("Entity collection cannot be empty.", parameterName);
            }

            if (entityList.Any(entity => entity is null))
            {
                throw new ArgumentException("Entity collection cannot contain null items.", parameterName);
            }

            return entityList;
        }

        private static PropertyInfo? GetPublicInstanceProperty(string propertyName)
        {
            return typeof(T).GetProperty(
                propertyName,
                BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
        }

        private static Expression BuildCodePredicate(
            ParameterExpression parameter,
            PropertyInfo codeProperty,
            string normalizedCode)
        {
            var propertyAccess = Expression.Property(parameter, codeProperty);
            var notNull = Expression.NotEqual(propertyAccess, Expression.Constant(null, typeof(string)));

            var toLowerMethod = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)
                ?? throw new InvalidOperationException("Could not resolve string.ToLower method.");

            var left = Expression.Call(propertyAccess, toLowerMethod);
            var right = Expression.Constant(normalizedCode.ToLower());
            var equal = Expression.Equal(left, right);

            return Expression.AndAlso(notNull, equal);
        }

        private static Expression ApplyIdExclusion(
            ParameterExpression parameter,
            Expression predicate,
            int? id)
        {
            if (!id.HasValue)
            {
                return predicate;
            }

            var idProperty = GetPublicInstanceProperty("Id");
            if (idProperty is null)
            {
                return predicate;
            }

            var idType = Nullable.GetUnderlyingType(idProperty.PropertyType) ?? idProperty.PropertyType;
            if (idType != typeof(int))
            {
                return predicate;
            }

            var idAccess = Expression.Property(parameter, idProperty);
            var idConstant = Expression.Constant(id.Value, idProperty.PropertyType);
            var notCurrentEntity = Expression.NotEqual(idAccess, idConstant);

            return Expression.AndAlso(predicate, notCurrentEntity);
        }

        private static Expression ApplyDeletedStatusExclusion(
            ParameterExpression parameter,
            Expression predicate)
        {
            var statusProperty = GetPublicInstanceProperty("Status");
            if (statusProperty is null)
            {
                return predicate;
            }

            var statusType = Nullable.GetUnderlyingType(statusProperty.PropertyType) ?? statusProperty.PropertyType;
            if (statusType != typeof(GeneralStatus))
            {
                return predicate;
            }

            var statusAccess = Expression.Property(parameter, statusProperty);
            var deletedValue = Expression.Constant(GeneralStatus.Deleted, statusProperty.PropertyType);
            var notDeleted = Expression.NotEqual(statusAccess, deletedValue);

            return Expression.AndAlso(predicate, notDeleted);
        }
    }
}
