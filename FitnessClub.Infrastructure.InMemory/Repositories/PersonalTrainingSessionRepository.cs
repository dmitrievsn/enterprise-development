using FitnessClub.Domain.Data;
using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Repositories;

namespace FitnessClub.Infrastructure.InMemory.Repositories;

/// <summary>
/// In-memory репозиторий персональных тренировок
/// </summary>
public class PersonalTrainingSessionRepository: IPersonalTrainingSessionRepository
{
    /// <inheritdoc/>
    public Task<PersonalTrainingSession?> GetAsync(int id)
    {
        return Task.FromResult(FitnessClubData.PersonalTrainingSessions.FirstOrDefault(session => session.Id == id));
    }
    /// <inheritdoc/>
    public Task<IReadOnlyList<PersonalTrainingSession>> GetAllAsync()
    {
        return Task.FromResult<IReadOnlyList<PersonalTrainingSession>>(FitnessClubData.PersonalTrainingSessions);
    }
    /// <inheritdoc/>
    public Task AddAsync(PersonalTrainingSession entity)
    {
        var sessions = FitnessClubData.PersonalTrainingSessions;
        entity.Id = sessions.Count == 0 ? 1 : sessions.Max(x => x.Id) + 1;
        sessions.Add(entity);
        return Task.CompletedTask;
    }
    /// <inheritdoc/>
    public Task UpdateAsync(PersonalTrainingSession entity)
    {
        var sessions = FitnessClubData.PersonalTrainingSessions;
        var index = sessions.FindIndex(session => session.Id == entity.Id);
        if (index == -1)
        {
            throw new KeyNotFoundException($"Персональная тренировка с Id: {entity.Id} не найдена");
        }
        sessions[index] = entity;
        return Task.CompletedTask;
    }
    /// <inheritdoc/>
    public Task DeleteAsync(PersonalTrainingSession entity)
    {
        FitnessClubData.PersonalTrainingSessions.Remove(entity);
        return Task.CompletedTask;
    }
    /// <inheritdoc/>
    public async Task<bool> HasSessionsForClientAsync(int clientId)
    {
        return (await GetAllAsync()).Any(s => s.Client.Id == clientId);
    }
    /// <inheritdoc/>
    public async Task<bool> HasSessionsForTrainerAsync(int trainerId)
    {
        return (await GetAllAsync()).Any(s => s.Trainer.Id == trainerId);
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<PersonalTrainingSession>> GetByClientAsync(int clientId)
    {
        return (await GetAllAsync()).Where(s => s.Client.Id == clientId).ToList();
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<PersonalTrainingSession>> GetByTrainerAsync(int trainerId)
    {
        return (await GetAllAsync()).Where(s => s.Trainer.Id == trainerId).ToList();
    }
    /// <inheritdoc/>
    public async Task<bool> HallExistsAsync(string hallName)
    {
        return (await GetAllAsync()).Any(s => s.HallName == hallName);
    }
    /// <inheritdoc/>
    public async Task<bool> HasSessionInHallAsync(string hallName, DateTime checkTime)
    {
        return (await GetAllAsync()).Any(s =>s.HallName == hallName && s.TrainDay == checkTime);
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<PersonalTrainingSession>> GetByHallAndPeriodAsync(
        string hallName, DateTime start, DateTime end)
    {
        return (await GetAllAsync())
            .Where(s => s.HallName == hallName &&
                        s.TrainDay >= start &&
                        s.TrainDay < end)
            .ToList();
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<int>> GetTopFiveTrainerIdsAsync()
    {
        return (await GetAllAsync())
            .GroupBy(s => s.Trainer.Id)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Take(5)
            .Select(g => g.Key)
            .ToList();
    }
}