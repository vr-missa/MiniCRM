using Microsoft.EntityFrameworkCore;
using Core.Application.Mappings;
using Core.Application.Features.Customers.Commands;
using Core.Application.Features.Customers.Queries;
using Core.Application.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using MediatR;
using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Configuration
var configuration = builder.Configuration;

// Register DbContext - default to file-based sqlite (change connection string as you like)
var conn = configuration.GetConnectionString("Default") ?? "Data Source=customers.db";
builder.Services.AddDbContext<CustomerDbContext>(options => options.UseSqlite(conn));

// Application services
builder.Services.AddAutoMapper(typeof(CustomerProfile).Assembly);
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetAllCustomersQuery).Assembly));

// FluentValidation
builder.Services.AddControllers()
    .AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<CreateCustomerCommandValidator>());

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Infrastructure registration
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

builder.Services.AddEndpointsApiExplorer();
var app = builder.Build();



// Ensure DB created (simple approach)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CustomerDbContext>();
    db.Database.EnsureCreated();
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");
app.MapControllers();

app.Run();
