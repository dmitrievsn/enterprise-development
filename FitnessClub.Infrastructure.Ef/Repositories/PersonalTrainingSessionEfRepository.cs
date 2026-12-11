using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Infrastructure.Ef.Repositories;

/// <summary>
/// Репозиторий персональных тренировок с хранением в БД
/// </summary>
public class PersonalTrainingSessionEfRepository(FitnessClubDbContext context): IPersonalTrainingSessionRepository
{
    /// <inheritdoc/>
    public async Task<PersonalTrainingSession?> GetAsync(int id)
    {
        return await context.PersonalTrainingSessions.Include(s => s.Client).Include(s => s.Trainer).FirstOrDefaultAsync(session => session.Id == id);
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<PersonalTrainingSession>> GetAllAsync()
    {
        return await context.PersonalTrainingSessions.Include(s => s.Client).Include(s => s.Trainer).ToListAsync();
    }
    /// <inheritdoc/>
    public async Task AddAsync(PersonalTrainingSession entity)
    {
        context.PersonalTrainingSessions.Add(entity);
        await context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public async Task UpdateAsync(PersonalTrainingSession entity)
    {
        await context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public async Task DeleteAsync(PersonalTrainingSession entity)
    {
        context.PersonalTrainingSessions.Remove(entity);
        await context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public Task<bool> HasSessionsForClientAsync(int clientId)
    {
        return context.PersonalTrainingSessions.AnyAsync(s => s.Client.Id == clientId);
    }
    /// <inheritdoc/>
    public Task<bool> HasSessionsForTrainerAsync(int trainerId)
    {
        return context.PersonalTrainingSessions.AnyAsync(s => s.Trainer.Id == trainerId);
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<PersonalTrainingSession>> GetByClientAsync(int clientId)
    {
        return await context.PersonalTrainingSessions.AsNoTracking().Include(s => s.Client).Include(s => s.Trainer).Where(s => s.Client.Id == clientId).ToListAsync();
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<PersonalTrainingSession>> GetByTrainerAsync(int trainerId)
    {
        return await context.PersonalTrainingSessions.AsNoTracking().Include(s => s.Client).Include(s => s.Trainer).Where(s => s.Trainer.Id == trainerId).ToListAsync();
    }
    /// <inheritdoc/>
    public Task<bool> HallExistsAsync(string hallName)
    {
        return context.PersonalTrainingSessions.AnyAsync(s => s.HallName == hallName);
    }
    /// <inheritdoc/>
    public Task<bool> HasSessionInHallAsync(string hallName, DateTime checkTime)
    {
        return context.PersonalTrainingSessions.AnyAsync(s => s.HallName == hallName && s.TrainDay == checkTime);
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<PersonalTrainingSession>> GetByHallAndPeriodAsync(string hallName, DateTime start, DateTime end)
    {
        return await context.PersonalTrainingSessions.AsNoTracking().Include(s => s.Client).Include(s => s.Trainer)
            .Where(s => s.HallName == hallName && s.TrainDay >= start && s.TrainDay < end)
            .ToListAsync();
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<int>> GetTopFiveTrainerIdsAsync()
    {
        return await context.PersonalTrainingSessions
            .GroupBy(s => s.Trainer.Id)
            .Select(g => new { TrainerId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.TrainerId)
            .Take(5)
            .Select(x => x.TrainerId)
            .ToListAsync();
    }
}
