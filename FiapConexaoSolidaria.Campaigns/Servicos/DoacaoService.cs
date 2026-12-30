using FiapConexaoSolidaria.Campaigns.Configuracao;
using FiapConexaoSolidaria.Campaigns.Dados;
using FiapConexaoSolidaria.Campaigns.Dtos;
using FiapConexaoSolidaria.Campaigns.Erros;
using FiapConexaoSolidaria.Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FiapConexaoSolidaria.Campaigns.Servicos;

public sealed class DoacaoService(
    CampanhasDbContext db,
    IPublishEndpoint publicador,
    IOptions<MensageriaOptions> mensageria,
    TimeProvider relogio,
    ILogger<DoacaoService> logger)
{
    public async Task<DoacaoResponse> DoarAsync(Guid idDoador, DoarRequest request, CancellationToken ct)
    {
        var campanha = await db.Campanhas.AsNoTracking().SingleOrDefaultAsync(c => c.Id == request.IdCampanha, ct)
            ?? throw new RegraDeNegocioException(StatusCodes.Status404NotFound, "Campanha não encontrada.");

        var agora = relogio.GetUtcNow();
        if (!campanha.AceitaDoacao(agora))
        {
            throw new RegraDeNegocioException(
                StatusCodes.Status409Conflict, "A campanha está encerrada ou cancelada e não recebe doações.");
        }

        var evento = new DoacaoRecebidaEvent
        {
            IdDoacao = Guid.CreateVersion7(),
            IdCampanha = campanha.Id,
            IdDoador = idDoador,
            ValorDoacao = request.ValorDoacao,
            DataDoacao = agora
        };

        await PublicarAsync(evento, ct);
        logger.LogInformation("Doação {IdDoacao} publicada para a campanha {IdCampanha}.", evento.IdDoacao, evento.IdCampanha);

        return new DoacaoResponse(evento.IdDoacao, evento.IdCampanha, evento.ValorDoacao, evento.DataDoacao);
    }

    private async Task PublicarAsync(DoacaoRecebidaEvent evento, CancellationToken ct)
    {
        // Com o broker fora, o MassTransit esperaria a conexão voltar sem prazo.
        using var prazo = CancellationTokenSource.CreateLinkedTokenSource(ct);
        prazo.CancelAfter(TimeSpan.FromSeconds(mensageria.Value.TimeoutPublicacaoSegundos));

        try
        {
            await publicador.Publish(evento, contexto =>
            {
                // Sem fila ligada, o RabbitMQ descartaria a doação em silêncio.
                if (contexto.TryGetPayload<RabbitMqSendContext>(out var rabbitMq))
                {
                    rabbitMq.Mandatory = true;
                }
            }, prazo.Token);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            logger.LogError(ex, "Falha ao publicar a doação {IdDoacao}.", evento.IdDoacao);
            throw new RegraDeNegocioException(
                StatusCodes.Status503ServiceUnavailable, "Não foi possível registrar a doação agora. Tente novamente.", ex);
        }
    }
}
