using FitnessClub.Domain.Entities;
using FitnessClub.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Infrastructure.Ef.Repositories;

/// <summary>
/// Репозиторий клиентов с хранением в БД
/// </summary>
public class ClientEfRepository(FitnessClubDbContext context): IClientRepository
{
    /// <inheritdoc/>
    public async Task<Client?> GetAsync(int id)
    {
        return await context.Clients.FindAsync(id);
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Client>> GetAllAsync()
    {
        return await context.Clients.ToListAsync();
    }
    /// <inheritdoc/>
    public async Task AddAsync(Client entity)
    {
        context.Clients.Add(entity);
        await context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public async Task UpdateAsync(Client entity)
    {
        await context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public async Task DeleteAsync(Client entity)
    {
        context.Clients.Remove(entity);
        await context.SaveChangesAsync();
    }
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Client>> GetExpiredSubscriptionsAsync(DateOnly today)
    {
        return await context.Clients
            .AsNoTracking()
            .Where(client => client.EndSub < today)
            .OrderBy(client => client.LastName)
            .ThenBy(client => client.FirstName)
            .ThenBy(client => client.Patronymic)
            .ToListAsync();
}
}
