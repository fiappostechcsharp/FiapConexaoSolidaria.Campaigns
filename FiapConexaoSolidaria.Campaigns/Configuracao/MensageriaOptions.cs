namespace FiapConexaoSolidaria.Campaigns.Configuracao;

public enum TransporteMensageria
{
    RabbitMq,
    AmazonSqs
}

public sealed class MensageriaOptions
{
    public const string Secao = "Mensageria";

    public TransporteMensageria Transporte { get; set; } = TransporteMensageria.RabbitMq;
    public int TimeoutPublicacaoSegundos { get; set; } = 10;
    public RabbitMqOptions RabbitMq { get; set; } = new();
    public AmazonSqsOptions AmazonSqs { get; set; } = new();
}

public sealed class RabbitMqOptions
{
    public string Host { get; set; } = "localhost";
    public ushort Porta { get; set; } = 5672;
    public string VirtualHost { get; set; } = "/";
    public string Usuario { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}

// Sem chaves aqui: as credenciais vêm da cadeia padrão da AWS (papel do pod).
public sealed class AmazonSqsOptions
{
    public string Regiao { get; set; } = "us-east-2";
}
