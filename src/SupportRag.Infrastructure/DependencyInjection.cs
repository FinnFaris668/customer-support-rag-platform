using SupportRag.Application.Abstractions;
using SupportRag.Infrastructure.AzureAi;
using SupportRag.Infrastructure.Options;
using SupportRag.Infrastructure.Payments;
using SupportRag.Infrastructure.Workday;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SupportRag.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<WorkdayOptions>(configuration.GetSection(WorkdayOptions.SectionName));
        services.Configure<AzureAiOptions>(configuration.GetSection(AzureAiOptions.SectionName));
        services.Configure<PaymentsOptions>(configuration.GetSection(PaymentsOptions.SectionName));

        services.AddSingleton<IWorkdayClient, MockWorkdayClient>();
        services.AddSingleton<IAzureAiClient, LocalAzureAiClient>();
        services.AddSingleton<IPaymentGateway>(sp =>
                {
                    var opts = configuration.GetSection(PaymentsOptions.SectionName).Get<PaymentsOptions>() ?? new PaymentsOptions();
                    if (string.Equals(opts.Mode, "StripeTest", StringComparison.OrdinalIgnoreCase))
                    {
                        return new StripeTestPaymentGateway(Microsoft.Extensions.Options.Options.Create(opts));
                    }
                    return new MockPaymentGateway();
                });


        services.AddSingleton<SupportRag.Infrastructure.Support.InMemoryTicketStore>();
        services.AddSingleton<SupportRag.Infrastructure.Support.SupportAgentService>();

        return services;
    }
}
