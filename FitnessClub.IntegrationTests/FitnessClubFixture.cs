using Aspire.Hosting;
using Aspire.Hosting.Testing;

namespace FitnessClub.IntegrationTests;

/// <summary>
/// Управляет тестовой инфраструктурой Aspire для выполнения интеграционных тестов
/// </summary>
public class FitnessClubFixture : IAsyncLifetime
{
    private DistributedApplication? _app;
    public HttpClient Client { get; private set; } = null!;
    public string ConnectionString { get; private set; } = null!;
    public string BrokerConnectionString { get; private set; } = null!;
    /// <summary>
    /// Запускает тестовую инфраструктуру без постоянных томов и генератора данных, устанавливает параметры подключения
    /// </summary>
    public async ValueTask InitializeAsync()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.FitnessClub_AppHost>(
                ["UseVolumes=false", "StartGenerator=false", "DisableHttpsRedirection=true"],
                timeout.Token);
        builder.Configuration["Parameters:sql-password"] = $"Test!{Guid.NewGuid():N}1Aa";
        _app = await builder.BuildAsync(timeout.Token);
        await _app.StartAsync(timeout.Token);
        await _app.ResourceNotifications.WaitForResourceHealthyAsync("fitnessclub-api-host", timeout.Token);
        Client = _app.CreateHttpClient("fitnessclub-api-host", "http");
        ConnectionString = await _app.GetConnectionStringAsync("fitnessclub", timeout.Token)?? throw new InvalidOperationException("Не получена строка подключения к SQL Server");
        BrokerConnectionString = await _app.GetConnectionStringAsync("nats", timeout.Token)?? throw new InvalidOperationException("Не получена строка подключения к NATS");
    }
    /// <summary>
    /// Останавливает тестовую инфраструктуру и освобождает ресурсы
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        Client?.Dispose();
        if (_app is not null)
        {
            await _app.DisposeAsync();
        }
    }
}