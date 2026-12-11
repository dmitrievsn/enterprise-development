using FitnessClub.Application.Contracts;
using FitnessClub.Application.Contracts.Clients;
using FitnessClub.Application.Contracts.PersonalTrainingSessions;
using FitnessClub.Application.Contracts.Trainers;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClub.Api.Host.Controllers;

/// <summary>
/// Контроллер для аналитических запросов
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AnalyticsController(
    IAnalyticsService service,
    ILogger<AnalyticsController> logger): ControllerBase
{
    /// <summary>
    /// Получает информацию о всех тренерах, стаж работы которых не менее 5 лет
    /// </summary>
    [HttpGet("experienced-trainers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<TrainerDto>>> GetTrainersWithFiveOrMoreYearsOfExperienceAsync()
    {
        try
        {
            logger.LogInformation("Получение тренеров со стажем не менее 5 лет");
            var result = await service.GetTrainersWithFiveOrMoreYearsOfExperienceAsync();
            logger.LogInformation("Получено тренеров со стажем не менее 5 лет: {Count}",result.Count);
            return Ok(result);
        }
        catch (Exception exception)
        {
            logger.LogError(exception,"Ошибка при получении тренеров со стажем не менее 5 лет");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
    /// <summary>
    /// Проверяет, является ли зал доступным для записи в данный момент
    /// </summary>
    [HttpGet("hall-availability")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> CheckHallAvailabilityAsync(
        [FromQuery] string hallName,
        [FromQuery] DateTime checkTime)
    {
        try
        {
            logger.LogInformation("Проверка, является ли зал {HallName} доступным для записи в {CheckTime}",hallName,checkTime);
            var result = await service.CheckHallAvailabilityAsync(hallName,checkTime);
            logger.LogInformation("Доступность зала {HallName} на {CheckTime}: {IsAvailable}",hallName,checkTime,result);
            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            logger.LogWarning(exception,"Некорректные данные при проверке доступности зала");
            return BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception,"Ошибка при проверке доступности зала {HallName} на {CheckTime}",hallName,checkTime);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
    /// <summary>
    /// Выводит информацию о клиентах, у которых просрочен абонемент, упорядочена по ФИО
    /// </summary>
    [HttpGet("expired-subscriptions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<ClientDto>>> GetClientsWithExpiredSubscriptionAsync()
    {
        try
        {
            logger.LogInformation("Получение клиентов с просроченным абонементом");
            var result = await service.GetClientsWithExpiredSubscriptionAsync();
            logger.LogInformation("Получено клиентов с просроченным абонементом: {Count}",result.Count);
            return Ok(result);
        }
        catch (Exception exception)
        {
            logger.LogError(exception,"Ошибка при получении клиентов с просроченным абонементом");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
    /// <summary>
    /// Выводит информацию о занятиях за текущий месяц, проходящих в выбранном зале
    /// </summary>
    [HttpGet("current-month-sessions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<PersonalTrainingSessionDto>>> GetSessionsForCurrentMonthInSelectedHallAsync(
        [FromQuery] string hallName)
    {
        if (string.IsNullOrWhiteSpace(hallName))
            return BadRequest("Название зала не может быть пустым");
        try
        {
            logger.LogInformation("Получение информации о занятиях за текущий месяц, проходящих в зале {HallName}",hallName);
            var result = await service.GetSessionsForCurrentMonthInSelectedHallAsync(hallName);
            logger.LogInformation("Получено занятий за текущий месяц в зале {HallName}: {Count}",hallName,result.Count);
            return Ok(result);
        }
        catch (Exception exception)
        {
            logger.LogError(exception,"Ошибка при получении занятий за текущий месяц в зале {HallName}",hallName);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
    /// <summary>
    /// Выводит топ 5 наиболее популярных тренеров
    /// </summary>
    [HttpGet("top-trainers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<TrainerDto>>> GetTopFivePopularTrainersAsync()
    {
        try
        {
            logger.LogInformation("Получение топ 5 наиболее популярных тренеров");
            var result = await service.GetTopFivePopularTrainersAsync();
            logger.LogInformation("Получено популярных тренеров: {Count}",result.Count);
            return Ok(result);
        }
        catch (Exception exception)
        {
            logger.LogError(exception,"Ошибка при получении топ 5 наиболее популярных тренеров");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
}
