// Provisório até o pacote do Contracts (#3): o MassTransit roteia por namespace + nome,
// então os dois precisam ser idênticos aos de lá.
namespace FiapConexaoSolidaria.Contracts;

public sealed record DoacaoRecebidaEvent
{
    public Guid IdDoacao { get; init; }
    public Guid IdCampanha { get; init; }
    public Guid IdDoador { get; init; }
    public decimal ValorDoacao { get; init; }
    public DateTimeOffset DataDoacao { get; init; }
}
