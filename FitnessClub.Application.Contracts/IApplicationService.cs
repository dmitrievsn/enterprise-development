namespace FitnessClub.Application.Contracts;

/// <summary>
/// Базовый контракт для CRUD операций
/// </summary>
public interface IApplicationService<TDto, TCreateUpdateDto, TKey>
    where TDto : class
    where TCreateUpdateDto : class
    where TKey : struct
{
    /// <summary>
    /// Создаёт новый элемент
    /// </summary>
    public Task<TDto> CreateAsync(TCreateUpdateDto dto);
    /// <summary>
    /// Получает элемент по идентификатору
    /// </summary>
    public Task<TDto?> GetAsync(TKey id);
    /// <summary>
    /// Получает все элементы
    /// </summary>
    public Task<IList<TDto>> GetAllAsync();
    /// <summary>
    /// Обновляет элемент по идентификатору
    /// </summary>
    public Task<TDto> UpdateAsync(TCreateUpdateDto dto, TKey id);
    /// <summary>
    /// Удаляет элемент по идентификатору
    /// </summary>
    public Task<DeleteResult> DeleteAsync(TKey id);
}