using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OrderService.Infrastructure;
using Shared.Infrastructure;
using Shared.Infrastructure.Repository;
using UserService.API;
using UserService.API.Middleware;
using UserService.Application;
using UserService.Application.Services;
using UserService.Domain;
using UserService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//Registration MSSQL
builder.Services.AddDbContext<UserServiceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), optionsBuilder =>
    {
        optionsBuilder.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null);
    })
);

/*
builder.Services.AddHealthChecks()
    .AddCheck<ReadinessCheck>("readiness")
    .AddSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), name: "sql");
*/
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<UserServiceDbContext>();
builder.Services.AddScoped<IUserService, UserService.Application.Services.UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
var jwtSection = builder.Configuration.GetSection("Jwt");
builder.Services.AddSingleton<IUserTokenGenerator>(new UserTokenGenerator(jwtSection.GetValue<string>("Secret")!, jwtSection.GetValue<int>("ExpiryMinutes")));
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddSingleton<ReadinessState>();
builder.Services.AddRabbitMqPublisher<OutboxEventRepository>();

var app = builder.Build();
//TODO: implement health check
/*
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Name == "readiness" || check.Name == "sql"
});
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});
*/

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseMiddleware<ExceptionMiddleware>();

app.MapControllers();

app.Services.MigrateDatabase<UserServiceDbContext, Program>();
app.Run();