using FitnessClub.Application.Contracts.Clients;
using FitnessClub.Application.Contracts.PersonalTrainingSessions;
using FitnessClub.Application.Contracts.Trainers;

namespace FitnessClub.Application.Contracts;

/// <summary>
/// Контракт для аналитических запросов
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Получает информацию о всех тренерах, стаж работы которых не менее 5 лет
    /// </summary>
    public Task<IList<TrainerDto>> GetTrainersWithFiveOrMoreYearsOfExperienceAsync();
    /// <summary>
    /// Проверяет, является ли зал доступным для записи в данный момент
    /// </summary>
    public Task<bool> CheckHallAvailabilityAsync(string hallName, DateTime checkTime);
    /// <summary>
    /// Выводит информацию о клиентах, у которых просрочен абонемент, упорядочена по ФИО
    /// </summary>
    public Task<IList<ClientDto>> GetClientsWithExpiredSubscriptionAsync();
    /// <summary>
    /// Выводит информацию о занятиях за текущий месяц, проходящих в выбранном зале
    /// </summary>
    public Task<IList<PersonalTrainingSessionDto>> GetSessionsForCurrentMonthInSelectedHallAsync(string hallName);
    /// <summary>
    /// Выводит топ 5 наиболее популярных тренеров
    /// </summary>
    public Task<IList<TrainerDto>> GetTopFivePopularTrainersAsync();
}