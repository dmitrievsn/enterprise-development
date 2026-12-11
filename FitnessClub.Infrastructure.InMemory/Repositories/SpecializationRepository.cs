using FitnessClub.Domain.Data;
using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Repositories;

namespace FitnessClub.Infrastructure.InMemory.Repositories;

/// <summary>
/// In-memory репозиторий специализаций
/// </summary>
public class SpecializationRepository: IRepository<Specialization, int>
{
    /// <inheritdoc/>
    public Task<Specialization?> GetAsync(int id)
    {
        return Task.FromResult(FitnessClubData.Specializations.FirstOrDefault(specialization => specialization.Id == id));
    }
    /// <inheritdoc/>
    public Task<IReadOnlyList<Specialization>> GetAllAsync()
    {
        return Task.FromResult<IReadOnlyList<Specialization>>(FitnessClubData.Specializations);
    }
    /// <inheritdoc/>
    public Task AddAsync(Specialization entity)
    {
        var specializations = FitnessClubData.Specializations;
        entity.Id = specializations.Count == 0?1:specializations.Max(x => x.Id) + 1;
        specializations.Add(entity);
        return Task.CompletedTask;
    }
    /// <inheritdoc/>
    public Task UpdateAsync(Specialization entity)
    {
        var specializations = FitnessClubData.Specializations;
        var index = specializations.FindIndex(specialization => specialization.Id == entity.Id);
        if (index == -1)
        {
            throw new KeyNotFoundException($"Специализация с Id: {entity.Id} не найдена");
        }
        specializations[index] = entity;
        return Task.CompletedTask;
    }
    /// <inheritdoc/>
    public Task DeleteAsync(Specialization entity)
    {
        FitnessClubData.Specializations.Remove(entity);
        return Task.CompletedTask;
    }
}
