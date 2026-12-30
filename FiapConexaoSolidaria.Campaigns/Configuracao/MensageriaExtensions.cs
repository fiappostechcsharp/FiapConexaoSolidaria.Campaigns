using MassTransit;

namespace FiapConexaoSolidaria.Campaigns.Configuracao;

public static class MensageriaExtensions
{
    public static IServiceCollection AddMensageria(this IServiceCollection services, IConfiguration configuration)
    {
        var opcoes = configuration.GetSection(MensageriaOptions.Secao).Get<MensageriaOptions>() ?? new MensageriaOptions();

        services.Configure<MensageriaOptions>(configuration.GetSection(MensageriaOptions.Secao));
        services.AddMassTransit(bus =>
        {
            switch (opcoes.Transporte)
            {
                case TransporteMensageria.RabbitMq:
                    bus.UsingRabbitMq((_, cfg) => cfg.Host(
                        opcoes.RabbitMq.Host, opcoes.RabbitMq.Porta, opcoes.RabbitMq.VirtualHost, host =>
                        {
                            host.Username(opcoes.RabbitMq.Usuario);
                            host.Password(opcoes.RabbitMq.Senha);
                        }));
                    break;

                case TransporteMensageria.AmazonSqs:
                    bus.UsingAmazonSqs((_, cfg) => cfg.Host(opcoes.AmazonSqs.Regiao, _ => { }));
                    break;

                default:
                    throw new InvalidOperationException($"Mensageria:Transporte inválido: {opcoes.Transporte}.");
            }
        });

        return services;
    }
}
