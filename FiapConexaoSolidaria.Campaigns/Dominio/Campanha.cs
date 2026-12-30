namespace FiapConexaoSolidaria.Campaigns.Dominio;

public sealed class Campanha
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public required string Titulo { get; set; }
    public required string Descricao { get; set; }
    public required DateTimeOffset DataInicio { get; set; }
    public required DateTimeOffset DataFim { get; set; }
    public required decimal MetaFinanceira { get; set; }
    public required StatusCampanha Status { get; set; }
    public DateTimeOffset CriadaEm { get; init; } = DateTimeOffset.UtcNow;

    // Encerrada é tanto a concluída quanto a que passou da data de fim sem mudar de status.
    public bool AceitaDoacao(DateTimeOffset agora) => Status == StatusCampanha.Ativa && DataFim > agora;
}
