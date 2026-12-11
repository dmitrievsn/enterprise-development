using FitnessClub.Domain.Data;
using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Repositories;

namespace FitnessClub.Infrastructure.InMemory.Repositories;

/// <summary>
/// In-memory репозиторий тренеров
/// </summary>
public class TrainerRepository: ITrainerRepository
{
    /// <inheritdoc/>
    public Task<Trainer?> GetAsync(int id)
    {
        return Task.FromResult(FitnessClubData.Trainers.FirstOrDefault(trainer => trainer.Id == id));
    }
    /// <inheritdoc/>
    public Task<IReadOnlyList<Trainer>> GetAllAsync()
    {
        return Task.FromResult<IReadOnlyList<Trainer>>(FitnessClubData.Trainers);
    }
    /// <inheritdoc/>
    public Task AddAsync(Trainer entity)
    {
        var trainers = FitnessClubData.Trainers;
        entity.Id = trainers.Count == 0?1:trainers.Max(x => x.Id) + 1;
        trainers.Add(entity);
        return Task.CompletedTask;
    }
    /// <inheritdoc/>
    public Task UpdateAsync(Trainer entity)
    {
        var trainers = FitnessClubData.Trainers;
        var index = trainers.FindIndex(trainer => trainer.Id == entity.Id);
        if (index == -1)
        {
            throw new KeyNotFoundException($"Тренер с Id: {entity.Id} не найден");
        }
        trainers[index] = entity;
        return Task.CompletedTask;
    }
    /// <inheritdoc/>
    public Task DeleteAsync(Trainer entity)
    {
        FitnessClubData.Trainers.Remove(entity);
        return Task.CompletedTask;
    }
    /// <inheritdoc/>
    public async Task<bool> HasTrainersForSpecializationAsync(int specializationId)
    {
        return (await GetAllAsync()).Any(t => t.Specialization.Id == specializationId);
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Trainer>> GetBySpecializationAsync(int specializationId)
    {
        return (await GetAllAsync()).Where(t => t.Specialization.Id == specializationId).ToList();
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Trainer>> GetWithMinExperienceAsync(int minYears)
    {
        return (await GetAllAsync()).Where(t => t.WorkYears >= minYears).ToList();
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Trainer>> GetByIdsAsync(IReadOnlyCollection<int> ids)
    {
        return (await GetAllAsync()).Where(t => ids.Contains(t.Id)).ToList();
    }
}