using Microsoft.EntityFrameworkCore;
using OrderService.API;
using OrderService.API.Middleware;
using OrderService.Application;
using OrderService.Application.Service;
using OrderService.Domain;
using OrderService.Infrastructure;
using Shared.Events;
using Shared.Infrastructure;
using Shared.Infrastructure.Bus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddDbContext<OrderServiceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), optionsBuilder =>
    {
        optionsBuilder.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null);
    })
);


//var jwtSecret = builder.Configuration["Jwt:Secret"]!;
builder.Services.AddAuthenticationValidation(builder.Configuration);
builder.Services.AddScoped<OrderServiceDbContext>();
builder.Services.AddScoped<IOrderService, OrderService.Application.Service.OrderService>();
builder.Services.AddScoped<IProductReferenceService, ProductReferenceService>();
builder.Services.AddScoped<IUserReferenceService, UserReferenceService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUserReferenceRepository, UserReferenceRepository>();
builder.Services.AddScoped<IProductReferenceRepository, ProductReferenceRepository>();
builder.Services.AddRabbitMqPublisher<OutboxEventRepository>();
builder.Services.AddHostedService<EventListenerWorker>();
builder.Services.AddScoped<IEventHandler<UserCreated>, UserCreatedHandler>();
builder.Services.AddScoped<IEventHandler<ProductCreated>, ProductCreatedHandler>();

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


app.UseMiddleware<ExceptionMiddleware>();
app.Services.MigrateDatabase<OrderServiceDbContext, Program>();

app.Run();