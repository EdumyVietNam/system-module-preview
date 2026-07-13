using CommonLibrary.Interfaces;
using Presentation.Context.CoreDBModelContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace CommonLibrary.Implements
{
    /// <summary>
    /// Kiểm tra xem một bản ghi đã được tham chiếu bởi nhiều bản ghi khác
    /// Nếu có thì trả về true
    /// Nếu không thì trả về false
    /// </summary>
    public class ReferenceChecker : IReferenceChecker
    {
        private readonly ApplicationDbContext _context;

        public ReferenceChecker(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsReferencedAsync<TEntity>(object id)
            where TEntity : class
        {
            var entityType = _context.Model
                .FindEntityType(typeof(TEntity));

            if (entityType == null)
                throw new InvalidOperationException(
                    $"Entity {typeof(TEntity).Name} không tồn tại trong DbContext"
                );

            var tableName = entityType.GetTableName();

            var foreignKeys = _context.Model
                .GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys())
                .Where(fk =>
                    fk.PrincipalEntityType.GetTableName() == tableName
                );

            foreach (var fk in foreignKeys)
            {
                var dependentTable = fk.DeclaringEntityType.GetTableName();
                var dependentProperty = fk.Properties.First().Name;

                var sql = $@"
                SELECT EXISTS (
                    SELECT 1
                    FROM `{dependentTable}`
                    WHERE `{dependentProperty}` = {{0}}
                    LIMIT 1
                )";

                var exists = await _context.Database
                    .SqlQueryRaw<bool>(sql, id)
                    .FirstAsync();

                if (exists)
                    return true;
            }

            return false;
        }
    }
}