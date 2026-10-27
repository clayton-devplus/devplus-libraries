using Devplus.Messaging.Configuration;
using Devplus.Messaging.Interfaces;
using Devplus.Messaging.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using System.Net.Security;

namespace Devplus.Messaging;

public static class MessagingServiceCollectionExtensions
{
    public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration, bool RegisterConsumers = true)
    {
        var rabbitMqSection = configuration.GetSection("RabbitMq");
        var rabbitMqConfig = rabbitMqSection.Get<RabbitMqConfig>() ?? new RabbitMqConfig();

        var factory = new ConnectionFactory
        {
            HostName = rabbitMqConfig.Host,
            Port = rabbitMqConfig.Port,
            UserName = rabbitMqConfig.UserName,
            Password = rabbitMqConfig.Password,
            VirtualHost = rabbitMqConfig.VHost
        };

        if (rabbitMqConfig.UseTls)
        {
            // Sem porta explícita, usa a porta padrão amqps (5671) em vez de 5672.
            if (!rabbitMqSection.GetSection(nameof(RabbitMqConfig.Port)).Exists())
                factory.Port = AmqpTcpEndpoint.DefaultAmqpSslPort;

            factory.Ssl.Enabled = true;
            // O client exige ServerName para o handshake TLS; usa o próprio Host.
            factory.Ssl.ServerName = rabbitMqConfig.Host;

            // Aceita certificado de CA interna/auto-assinado ou com nome diferente do Host.
            if (rabbitMqConfig.TlsIgnoreCertificateErrors)
                factory.Ssl.AcceptablePolicyErrors = SslPolicyErrors.RemoteCertificateChainErrors
                                                   | SslPolicyErrors.RemoteCertificateNameMismatch
                                                   | SslPolicyErrors.RemoteCertificateNotAvailable;
        }


        services.AddSingleton<IConnectionFactory>(factory);
        services.AddSingleton(sp => factory.CreateConnection());
        services.AddSingleton(rabbitMqConfig);

        services.AddScoped<IMessagingPublisher, RabbitMqPublisher>();
        services.AddScoped<IMessagingRedrive, RabbitMqRedriveService>();

        if (RegisterConsumers)
            services.AddHostedService<RabbitMqHostedService>();

        // Aplica filtro de log para suprimir logs da lib de mensageria conforme configuração
        services.AddLogging(builder =>
        {
            builder.AddFilter("Devplus.Messaging", rabbitMqConfig.MinimumLogLevel);
        });

        return services;
    }
}
