using FluentValidation;
using Lab1Api.Data;
using Lab1Api.Repositories;
using Lab1Api.Validators;
using Microsoft.EntityFrameworkCore;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Disable implicit [Required] on non-nullable reference types so FluentValidation handles all rules.
builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure SQLite database via Entity Framework Core.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=gamecatalog.db";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// Register repositories in IoC container.
builder.Services.AddRepositories();

// Register FluentValidation validators and automatic MVC validation.
builder.Services.AddValidatorsFromAssemblyContaining<GameInputDtoValidator>();
builder.Services.AddFluentValidationAutoValidation();

var app = builder.Build();

// Create SQLite database file and seed initial records on first startup.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (await dbContext.Database.EnsureCreatedAsync())
    {
        await DbInitializer.SeedAsync(dbContext);
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();