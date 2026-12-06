using FitnessClub.Generator.Nats;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();

builder.AddNatsClient("nats");

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();