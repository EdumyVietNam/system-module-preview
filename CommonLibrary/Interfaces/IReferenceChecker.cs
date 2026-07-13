namespace CommonLibrary.Interfaces
{
    /// <summary>
    /// Check if the entity is referenced by other entities
    /// </summary>
    public interface IReferenceChecker
    {
        Task<bool> IsReferencedAsync<TEntity>(object id)
            where TEntity : class;
    }
}