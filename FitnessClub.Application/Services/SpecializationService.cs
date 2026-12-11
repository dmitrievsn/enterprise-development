using FitnessClub.Application.Contracts;
using FitnessClub.Application.Contracts.Trainers;
using FitnessClub.Application.Contracts.Specializations;
using FitnessClub.Domain.Repositories;
using FitnessClub.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Application.Services;

/// <summary>
/// Cервис для работы со специализациями
/// </summary>
public class SpecializationService(IRepository<Specialization, int> specializationRepository,
    ITrainerRepository trainerRepository,
    ILogger<SpecializationService> logger): ISpecializationService
{
    /// <inheritdoc/>
    public async Task<SpecializationDto> CreateAsync(SpecializationCreateUpdateDto dto)
    {
        logger.LogInformation("Создание специализации: {Name}",dto.Name);
        var specialization = new Specialization
        {
            Id = 0,
            Name = dto.Name
        };
        await specializationRepository.AddAsync(specialization);
        var result = new SpecializationDto(specialization.Id,specialization.Name);
        logger.LogInformation("Id созданной cпециализации: {Id}",specialization.Id);
        return result;
    }
    /// <inheritdoc/>
    public async Task<SpecializationDto?> GetAsync(int id)
    {
        logger.LogInformation("Получение специализации c Id: {Id}",id);
        var specialization = await specializationRepository.GetAsync(id);
        if (specialization is null)
        {
            logger.LogWarning("Cпециализация c Id: {Id} не найдена",id);
            return null;
        }
        var result = new SpecializationDto(specialization.Id,specialization.Name);
        logger.LogInformation("Cпециализация c Id: {Id} найдена",id);
        return result;
    }
    /// <inheritdoc/>
    public async Task<IList<SpecializationDto>> GetAllAsync()
    {
        logger.LogInformation("Получение списка специализаций");
        var specializations = await specializationRepository.GetAllAsync();
        var result = specializations.Select(x=>new SpecializationDto(x.Id,x.Name))
            .ToList();
        logger.LogInformation("Получено специализаций: {Count}",result.Count);
        return result;
    }
    /// <inheritdoc/>
    public async Task<SpecializationDto> UpdateAsync(SpecializationCreateUpdateDto dto, int id)
    {
        logger.LogInformation("Обновление специализации с Id: {Id}",id);
        var specialization = await specializationRepository.GetAsync(id);
        if (specialization is null)
        {
            logger.LogWarning("Cпециализация c Id: {Id} не найдена",id);
            throw new KeyNotFoundException($"Специализация с Id: {id} не найдена");
        }
        specialization.Name = dto.Name;
        await specializationRepository.UpdateAsync(specialization);
        var result= new SpecializationDto(specialization.Id,specialization.Name);
        logger.LogInformation("Специализация с Id: {Id} обновлена",id);
        return result;
    }
    /// <inheritdoc/>
    public async Task<DeleteResult> DeleteAsync(int id)
    {
        logger.LogInformation("Удаление специализации с Id: {Id}", id);
        var specialization = await specializationRepository.GetAsync(id);
        if (specialization is null)
        {
            logger.LogWarning("Специализация с Id: {Id} не найдена", id);
            return DeleteResult.NotFound;
        }
        var hasTrainers = await trainerRepository.HasTrainersForSpecializationAsync(id);
        if (hasTrainers)
        {
            logger.LogWarning("Специализация с Id: {Id} не может быть удалена, она используется у тренеров", id);
            return DeleteResult.Conflict;
        }
        await specializationRepository.DeleteAsync(specialization);
        logger.LogInformation("Специализация с Id: {Id} удалена", id);
        return DeleteResult.Success;
    }
    /// <inheritdoc/>
    public async Task<IList<TrainerDto>> GetTrainersAsync(int id)
    {
        logger.LogInformation("Получение тренеров по специализации с Id: {Id}",id);
        var specialization = await specializationRepository.GetAsync(id);
        if (specialization is null)
        {
            logger.LogWarning("Специализация c Id: {Id} не найдена",id);
            throw new KeyNotFoundException($"Специализация с Id: {id} не найдена");
        }
        var result = (await trainerRepository.GetBySpecializationAsync(id))
            .Select(p =>new TrainerDto
            (
                p.Id,
                p.PassportNumber,
                p.LastName,
                p.FirstName,
                p.Patronymic,
                p.Gender,
                p.DateOfBirth,
                p.Specialization.Id,
                p.WorkYears))
            .ToList();
        logger.LogInformation("Получено тренеров по специализации с Id {Id}: {Count}",id,result.Count);
        return result;
    }
}