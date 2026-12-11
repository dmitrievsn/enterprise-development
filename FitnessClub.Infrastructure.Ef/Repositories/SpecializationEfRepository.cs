using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Infrastructure.Ef.Repositories;

/// <summary>
/// Репозиторий специализаций с хранением в БД
/// </summary>
public class SpecializationEfRepository(FitnessClubDbContext context): IRepository<Specialization, int>
{
    /// <inheritdoc/>
    public async Task<Specialization?> GetAsync(int id)
    {
        return await context.Specializations.FindAsync(id);
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Specialization>> GetAllAsync()
    {
        return await context.Specializations.ToListAsync();
    }
    /// <inheritdoc/>
    public async Task AddAsync(Specialization entity)
    {
        context.Specializations.Add(entity);
        await context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public async Task UpdateAsync(Specialization entity)
    {
        await context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public async Task DeleteAsync(Specialization entity)
    {
        context.Specializations.Remove(entity);
        await context.SaveChangesAsync();
    }
}
