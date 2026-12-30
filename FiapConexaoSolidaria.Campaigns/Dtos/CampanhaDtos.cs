using FiapConexaoSolidaria.Campaigns.Dominio;

namespace FiapConexaoSolidaria.Campaigns.Dtos;

public sealed record SalvarCampanhaRequest(
    string Titulo,
    string Descricao,
    DateTimeOffset? DataInicio,
    DateTimeOffset? DataFim,
    decimal MetaFinanceira,
    StatusCampanha? Status);

public sealed record CampanhaResponse(
    Guid Id,
    string Titulo,
    string Descricao,
    DateTimeOffset DataInicio,
    DateTimeOffset DataFim,
    decimal MetaFinanceira,
    StatusCampanha Status)
{
    public static CampanhaResponse De(Campanha campanha) => new(
        campanha.Id,
        campanha.Titulo,
        campanha.Descricao,
        campanha.DataInicio,
        campanha.DataFim,
        campanha.MetaFinanceira,
        campanha.Status);
}
