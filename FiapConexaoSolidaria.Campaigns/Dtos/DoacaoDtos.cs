namespace FiapConexaoSolidaria.Campaigns.Dtos;

public sealed record DoarRequest(Guid IdCampanha, decimal ValorDoacao);

public sealed record DoacaoResponse(Guid IdDoacao, Guid IdCampanha, decimal ValorDoacao, DateTimeOffset DataDoacao);
