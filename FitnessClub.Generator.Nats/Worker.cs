using Bogus;
using FitnessClub.Application.Contracts.PersonalTrainingSessions;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using NATS.Net;

namespace FitnessClub.Generator.Nats;

public class Worker(ILogger<Worker> logger, INatsClient nats) : BackgroundService
{
    private readonly Faker<PersonalTrainingSessionCreateUpdateDto> Faker = new Faker<PersonalTrainingSessionCreateUpdateDto>()
            .CustomInstantiator(f => new PersonalTrainingSessionCreateUpdateDto(
                f.Random.Int(1, 10),
                f.Random.Int(1, 10),
                f.Date.Soon(30),
                f.PickRandom("Зал 1", "Зал 2", "Зал 3"),
                f.Random.Bool()));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var jetStream = nats.CreateJetStreamContext();
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await jetStream.CreateOrUpdateStreamAsync(
                    new StreamConfig("FITNESSCLUB", ["fitnessclub.sessions"]),
                    stoppingToken);
                break;
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Не удалось подключиться к JetStream");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
        while (!stoppingToken.IsCancellationRequested)
        {
            var sessions = Faker.Generate(5);
            foreach (var session in sessions)
            {
                var messageId = Guid.NewGuid().ToString("N");
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var ack = await jetStream.PublishAsync(
                            "fitnessclub.sessions",
                            session,
                            opts: new NatsJSPubOpts { MsgId = messageId },
                            cancellationToken: stoppingToken);
                        ack.EnsureSuccess();
                        logger.LogInformation("Отправлена тренировка: {Session}", session);
                        break;
                    }
                    catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                    {
                        logger.LogWarning(exception, "Не удалось отправить тренировку");
                        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    }
                }
            }
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
