using GestorBoletos.Domain.Interfaces;
using GestorBoletos.Infrastructure.Repositories;
using GestorBoletos.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ICustomerRepository, CustomersRepository>();
builder.Services.AddScoped<CustomerService>();