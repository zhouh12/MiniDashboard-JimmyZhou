using MiniDashboard.Api.Endpoints;
using MiniDashboard.Infrastructure;
using MiniDashboard.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCoreServices();
builder.Services.AddInfrastructureServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapBookEndpoints();

app.MapGet("/", () => Results.Redirect("/swagger"));
app.Run();

public partial class Program { }
