using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using GestorBoletos.Infrastructure.Data;
using GestorBoletos.Domain.Interfaces;
using GestorBoletos.Infrastructure.Repositories;

namespace GestorBoletos.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IInvoiceRepository, InvoiceRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();


            return services;
        }
    }
}
