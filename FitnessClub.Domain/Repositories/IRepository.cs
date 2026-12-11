namespace FitnessClub.Domain.Repositories;

/// <summary>
/// Базовый контракт репозитория для работы с сущностями
/// </summary>
public interface IRepository<TEntity, TKey>
    where TEntity : class
    where TKey : struct
{
    /// <summary>
    /// Получает сущность по идентификатору
    /// </summary>
    public Task<TEntity?> GetAsync(TKey id);
    /// <summary>
    /// Получает все сущности
    /// </summary>
    public Task<IReadOnlyList<TEntity>> GetAllAsync();
    /// <summary>
    /// Добавляет сущность
    /// </summary>
    public Task AddAsync(TEntity entity);
    /// <summary>
    /// Обновляет сущность
    /// </summary>
    public Task UpdateAsync(TEntity entity);
    /// <summary>
    /// Удаляет сущность
    /// </summary>
    public Task DeleteAsync(TEntity entity);
}