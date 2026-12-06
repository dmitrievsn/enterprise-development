using FitnessClub.Application.Contracts;
using FitnessClub.Application.Contracts.PersonalTrainingSessions;
using NATS.Client.Core;
using NATS.Client.JetStream.Models;
using NATS.Net;

namespace FitnessClub.Api.Host.Messaging;
/// <summary>
/// Получает сообщения из NATS и обрабатывает их
/// </summary>
/// <param name="nats">Подключение к nats</param>
/// <param name="scopeFactory">Создание областей зависимостей</param>
/// <param name="logger">Логгер</param>
public class NatsConsumer(INatsClient nats, IServiceScopeFactory scopeFactory, ILogger<NatsConsumer> logger) : BackgroundService
{
    /// <summary>
    /// Получает сообщения и сохраняет тренировки в БД
    /// </summary>
    /// <param name="stoppingToken">Токен отмены</param>
    /// <returns>Задача</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var jetStream = nats.CreateJetStreamContext();
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await jetStream.CreateOrUpdateStreamAsync(new StreamConfig("FITNESSCLUB", ["fitnessclub.sessions"]), stoppingToken);
                var consumer = await jetStream.CreateOrUpdateConsumerAsync(
                    "FITNESSCLUB",
                    new ConsumerConfig
                    {
                        Name = "fitnessclub-api",
                        DurableName = "fitnessclub-api",
                        FilterSubject = "fitnessclub.sessions",
                        AckPolicy = ConsumerConfigAckPolicy.Explicit,
                        AckWait = TimeSpan.FromSeconds(60)
                    },stoppingToken);
                logger.LogInformation("Consumer NATS запущен");
                await foreach (var message in consumer.ConsumeAsync<PersonalTrainingSessionCreateUpdateDto>(cancellationToken: stoppingToken))
                {
                    if (message.Error is not null || message.Data is null)
                    {
                        logger.LogError(message.Error, "Некорректное сообщение NATS");
                        await message.AckTerminateAsync(cancellationToken: stoppingToken);
                        continue;
                    }
                    try
                    {
                        await using var scope = scopeFactory.CreateAsyncScope();
                        var service = scope.ServiceProvider.GetRequiredService<IApplicationService<
                            PersonalTrainingSessionDto,
                            PersonalTrainingSessionCreateUpdateDto,
                            int>>();
                        var session = await service.Create(message.Data);
                        await message.AckAsync(cancellationToken: stoppingToken);
                        logger.LogInformation("Сохранена тренировка с Id: {Id}", session.Id);
                    }
                    catch (KeyNotFoundException exception)
                    {
                        logger.LogWarning(exception, "Клиент или тренер не найден");
                        await message.AckTerminateAsync(cancellationToken: stoppingToken);
                    }
                    catch (ArgumentException exception)
                    {
                        logger.LogWarning(exception, "Некорректные данные тренировки");
                        await message.AckTerminateAsync(cancellationToken: stoppingToken);
                    }
                    catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                    {
                        logger.LogError(exception, "Ошибка сохранения тренировки, сообщение будет доставлено повторно");
                    }
                }
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Ошибка подключения или получения сообщений NATS");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
