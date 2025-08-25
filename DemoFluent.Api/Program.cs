using DemoFluent.Application.Features.Accounts.Commands;
using DemoFluent.Application.Validators;
using DemoFluent.Domain.Interfaces;
using DemoFluent.Infrastructure.Data.Persistence;
using DemoFluent.Infrastructure.Data.Repositories;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddMediatR(typeof(CreateAccountCommand).Assembly);

// Registro do FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateAccountCommandValidator>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("BankingDb"));

builder.Services.AddScoped<IAccountRepository, AccountRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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
