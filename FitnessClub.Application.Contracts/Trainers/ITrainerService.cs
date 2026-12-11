using FitnessClub.Application.Contracts.PersonalTrainingSessions;

namespace FitnessClub.Application.Contracts.Trainers;

/// <summary>
/// Контракт для работы с тренерами
/// </summary>
public interface ITrainerService:
    IApplicationService<
    TrainerDto,
    TrainerCreateUpdateDto,
    int>
{
    /// <summary>
    /// Получает персональные тренировки тренера
    /// </summary>
    public Task<IList<PersonalTrainingSessionDto>> GetPersonalTrainingSessionsAsync(int id);
}