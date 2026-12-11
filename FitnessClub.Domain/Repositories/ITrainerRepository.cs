using FitnessClub.Domain.Entities;

namespace FitnessClub.Domain.Repositories;

/// <summary>
/// Контракт репозитория тренеров
/// </summary>
public interface ITrainerRepository : IRepository<Trainer, int>
{
    /// <summary>
    /// Проверяет наличие тренеров выбранной специализации
    /// </summary>
    public Task<bool> HasTrainersForSpecializationAsync(int specializationId);
    /// <summary>
    /// Получает тренеров выбранной специализации
    /// </summary>
    public Task<IReadOnlyList<Trainer>> GetBySpecializationAsync(int specializationId);
    /// <summary>
    /// Получает тренеров с указанным минимальным стажем
    /// </summary>
    public Task<IReadOnlyList<Trainer>> GetWithMinExperienceAsync(int minYears);
    /// <summary>
    /// Получает тренеров по списку идентификаторов
    /// </summary>
    public Task<IReadOnlyList<Trainer>> GetByIdsAsync(IReadOnlyCollection<int> ids);
}
