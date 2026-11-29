var builder = DistributedApplication.CreateBuilder(args);

var sqlPassword = builder.AddParameter("sql-password", secret: true);

var database = builder.AddSqlServer("sql", password: sqlPassword)
    .WithDataVolume()
    .AddDatabase("fitnessclub");

var nats = builder.AddNats("nats")
    .WithJetStream()
    .WithDataVolume();

builder.AddProject<Projects.FitnessClub_Api_Host>("fitnessclub-api-host")
    .WithReference(database)
    .WithReference(nats)
    .WaitFor(database)
    .WaitFor(nats);

builder.AddProject<Projects.FitnessClub_Generator_Nats>("fitnessclub-generator-nats")
    .WithReference(nats)
    .WaitFor(nats);
    
builder.Build().Run();
