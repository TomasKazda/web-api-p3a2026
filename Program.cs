using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using WebApi1.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(opt => opt.AddDocumentTransformer((d, x, y) =>
{
    d.Servers = [new OpenApiServer
    {
        Url = "/api"
    }];
    return Task.CompletedTask;
}));

builder.Services.AddSingleton<DbSimulate>(); //následně stejná práce jako s dbContext

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapGroup("/api").MapControllers();

app.Run();
