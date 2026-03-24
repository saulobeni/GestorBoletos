using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateCustomerUseCase>();
        services.AddScoped<GetCustomerUseCase>();
        services.AddScoped<CreateInvoiceUseCase>();
        services.AddScoped<PayInvoiceUseCase>();
        services.AddScoped<CreatePaymentUseCase>();

        return services;
    }
}
