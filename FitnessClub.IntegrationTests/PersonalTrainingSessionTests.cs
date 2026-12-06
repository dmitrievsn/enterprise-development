using System.Net;
using System.Net.Http.Json;
using FitnessClub.Application.Contracts.PersonalTrainingSessions;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using NATS.Net;

namespace FitnessClub.IntegrationTests;

/// <summary>
/// Интеграционные тесты создания персональных тренировок
/// </summary>
public class PersonalTrainingSessionTests(FitnessClubFixture fixture): IClassFixture<FitnessClubFixture>
{
    /// <summary>
    /// Проверяет создание и сохранение персональной тренировки через API
    /// </summary>
    [Fact]
    public async Task CreateSession_SavesToDatabase()
    {
        var ct = TestContext.Current.CancellationToken;
        var dto = new PersonalTrainingSessionCreateUpdateDto(1,2,new DateTime(2026, 12, 20, 12, 0, 0),"Зал 1",true);
        var response = await fixture.Client.PostAsJsonAsync("/api/PersonalTrainingSessions", dto, ct);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<PersonalTrainingSessionDto>(ct);
        Assert.NotNull(created);
        var saved = await fixture.Client.GetFromJsonAsync<PersonalTrainingSessionDto>($"/api/PersonalTrainingSessions/{created.Id}", ct);
        Assert.NotNull(saved);
        Assert.Equal(dto.ClientId, saved.ClientId);
        Assert.Equal(dto.TrainerId, saved.TrainerId);
        Assert.Equal(dto.TrainDay, saved.TrainDay);
        Assert.Equal(dto.HallName, saved.HallName);
        Assert.Equal(dto.IsTrial, saved.IsTrial);
    }
    /// <summary>
    /// Проверяет получение сообщения из NATS JetStream и сохранение персональной тренировки в базе данных
    /// </summary>
    [Fact]
    public async Task NatsMessage_CreatesSession()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var nats = new NatsClient(fixture.BrokerConnectionString);
        var jetStream = nats.CreateJetStreamContext();
        await jetStream.CreateOrUpdateStreamAsync(new StreamConfig("FITNESSCLUB", ["fitnessclub.sessions"]), ct);
        var dto = new PersonalTrainingSessionCreateUpdateDto(2, 3,new DateTime(2026, 12, 21, 14, 0, 0),$"Test-{Guid.NewGuid():N}",false);
        var ack = await jetStream.PublishAsync(
            "fitnessclub.sessions",
            dto,
            opts: new NatsJSPubOpts
            {
                MsgId = Guid.NewGuid().ToString("N")
            },
            cancellationToken: ct);
        ack.EnsureSuccess();
        for (var i = 0; i < 30; i++)
        {
            var sessions = await fixture.Client.GetFromJsonAsync<List<PersonalTrainingSessionDto>>("/api/PersonalTrainingSessions", ct);
            var saved = sessions?.FirstOrDefault(s => s.HallName == dto.HallName);
            if (saved is not null)
            {
                Assert.Equal(dto.ClientId, saved.ClientId);
                Assert.Equal(dto.TrainerId, saved.TrainerId);
                Assert.Equal(dto.TrainDay, saved.TrainDay);
                Assert.Equal(dto.IsTrial, saved.IsTrial);
                return;
            }
            await Task.Delay(1000, ct);
        }
        Assert.Fail("Тренировка из NATS не появилась в БД");
    }
    /// <summary>
    /// Проверяет отсутствие сохранённой тренировки при отправке сообщения с несуществующим клиентом
    /// </summary>
    [Fact]
    public async Task InvalidSession_IsNotSaved()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var nats = new NatsClient(fixture.BrokerConnectionString);
        var jetStream = nats.CreateJetStreamContext();
        await jetStream.CreateOrUpdateStreamAsync(new StreamConfig("FITNESSCLUB", ["fitnessclub.sessions"]), ct);
        var dto = new PersonalTrainingSessionCreateUpdateDto(int.MaxValue, 1,new DateTime(2026, 12, 22, 12, 0, 0),$"Invalid-{Guid.NewGuid():N}",false);
        var ack = await jetStream.PublishAsync("fitnessclub.sessions", dto, cancellationToken: ct);
        ack.EnsureSuccess();
        await Task.Delay(TimeSpan.FromSeconds(10), ct);
        var sessions = await fixture.Client.GetFromJsonAsync<List<PersonalTrainingSessionDto>>("/api/PersonalTrainingSessions", ct);
        Assert.NotNull(sessions);
        Assert.DoesNotContain(sessions, s => s.HallName == dto.HallName);
    }
}