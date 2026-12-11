using FitnessClub.Domain.Entities;

namespace FitnessClub.Domain.Repositories;

/// <summary>
/// Контракт репозитория персональных тренировок
/// </summary>
public interface IPersonalTrainingSessionRepository : IRepository<PersonalTrainingSession, int>
{
    /// <summary>
    /// Проверяет наличие тренировок у клиента
    /// </summary>
    public Task<bool> HasSessionsForClientAsync(int clientId);
    /// <summary>
    /// Проверяет наличие тренировок у тренера
    /// </summary>
    public Task<bool> HasSessionsForTrainerAsync(int trainerId);
    /// <summary>
    /// Получает тренировки клиента
    /// </summary>
    public Task<IReadOnlyList<PersonalTrainingSession>> GetByClientAsync(int clientId);
    /// <summary>
    /// Получает тренировки тренера
    /// </summary>
    public Task<IReadOnlyList<PersonalTrainingSession>> GetByTrainerAsync(int trainerId);
    /// <summary>
    /// Проверяет наличие тренировок в указанном зале
    /// </summary>
    public Task<bool> HallExistsAsync(string hallName);
    /// <summary>
    /// Проверяет занятость зала в указанное время
    /// </summary>
    public Task<bool> HasSessionInHallAsync(string hallName, DateTime checkTime);
    /// <summary>
    /// Получает тренировки зала за указанный период
    /// </summary>
    public Task<IReadOnlyList<PersonalTrainingSession>> GetByHallAndPeriodAsync(string hallName, DateTime start, DateTime end);
    /// <summary>
    /// Получает идентификаторы пяти наиболее популярных тренеров
    /// </summary>
    public Task<IReadOnlyList<int>> GetTopFiveTrainerIdsAsync();
}