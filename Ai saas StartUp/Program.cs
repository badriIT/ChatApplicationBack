using Ai_saas_StartUp.Common.Extinsions;
using Ai_saas_StartUp.Data;
using Ai_saas_StartUp.Hubs;
using Ai_saas_StartUp.Models;
using Ai_saas_StartUp.Modules.Auth;
using Ai_saas_StartUp.Modules.Helpers;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DataContext>(options =>
    options.UseNpgsql(
        "Host=ep-cool-rain-a89jdt6l-pooler.eastus2.azure.neon.tech;" +
        "Database=neondb;" +
        "Username=neondb_owner;" +
        "Password=npg_M3LKP5DUIjtc;" +
        "SSL Mode=VerifyFull;" +
        "Trust Server Certificate=false;"
    )
);




builder.Services.AddAppAuthentication(builder.Configuration);

builder.Services.AddWholeWrapper();


var app = builder.Build();

app.UseCors("AllowAll");

app.MapHub<ChatHub>("/chatHub");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
