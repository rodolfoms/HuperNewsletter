using HuperNewsletter.Ai;
using HuperNewsletter.Api.Workers;
using HuperNewsletter.Core;
using HuperNewsletter.Infra;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServices();
builder.Services.AddRepositories();
builder.Services.AddAgents();

builder.Services.AddHostedService<HuperNewsletterWorker>();

var app = builder.Build();
Configuration.RootPath = app.Environment.ContentRootPath;

app.MapGet("/", () => "Hello World!");

app.Run();