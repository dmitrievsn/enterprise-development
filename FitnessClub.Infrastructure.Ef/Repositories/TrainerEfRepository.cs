using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Infrastructure.Ef.Repositories;

/// <summary>
/// Репозиторий тренеров с хранением в БД
/// </summary>
public class TrainerEfRepository(FitnessClubDbContext context): ITrainerRepository
{
    /// <inheritdoc/>
    public async Task<Trainer?> GetAsync(int id)
    {
        return await context.Trainers.Include(t => t.Specialization).FirstOrDefaultAsync(t => t.Id == id);
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Trainer>> GetAllAsync()
    {
        return await context.Trainers.Include(t => t.Specialization).ToListAsync();
    }
    /// <inheritdoc/>
    public async Task AddAsync(Trainer entity)
    {
        context.Trainers.Add(entity);
        await context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public async Task UpdateAsync(Trainer entity)
    {
        await context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public async Task DeleteAsync(Trainer entity)
    {
        context.Trainers.Remove(entity);
        await context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public Task<bool> HasTrainersForSpecializationAsync(int specializationId)
    {
        return context.Trainers.AnyAsync(t => t.Specialization.Id == specializationId);
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Trainer>> GetBySpecializationAsync(int specializationId)
    {
        return await context.Trainers.AsNoTracking().Include(t => t.Specialization).Where(t => t.Specialization.Id == specializationId).ToListAsync();
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Trainer>> GetWithMinExperienceAsync(int minYears)
    {
        return await context.Trainers.AsNoTracking().Include(t => t.Specialization).Where(t => t.WorkYears >= minYears).ToListAsync();
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Trainer>> GetByIdsAsync(IReadOnlyCollection<int> ids)
    {
        return await context.Trainers.AsNoTracking().Include(t => t.Specialization).Where(t => ids.Contains(t.Id)).ToListAsync();
    }
}
