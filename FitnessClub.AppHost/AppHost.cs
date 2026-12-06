using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var sqlPassword = builder.AddParameter("sql-password", secret: true);

var sql = builder.AddSqlServer("sql", password: sqlPassword);

var database = sql.AddDatabase("fitnessclub");

var nats = builder.AddNats("nats")
    .WithJetStream();

if (builder.Configuration.GetValue("UseVolumes", true))
{
    sql.WithDataVolume();
    nats.WithDataVolume();
}

builder.AddProject<Projects.FitnessClub_Api_Host>("fitnessclub-api-host")
    .WithReference(database)
    .WithReference(nats)
    .WaitFor(database)
    .WaitFor(nats)
    .WithEnvironment("DisableHttpsRedirection",builder.Configuration.GetValue("DisableHttpsRedirection", false).ToString())
    .WithHttpHealthCheck("/health", endpointName: "http");

if (builder.Configuration.GetValue("StartGenerator", true))
{
    builder.AddProject<Projects.FitnessClub_Generator_Nats>("fitnessclub-generator-nats")
        .WithReference(nats)
        .WaitFor(nats);
}
    
builder.Build().Run();
