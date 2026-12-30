using FiapConexaoSolidaria.Campaigns.Dados;
using FiapConexaoSolidaria.Campaigns.Dominio;
using FiapConexaoSolidaria.Campaigns.Dtos;
using FiapConexaoSolidaria.Campaigns.Erros;
using Microsoft.EntityFrameworkCore;

namespace FiapConexaoSolidaria.Campaigns.Servicos;

public sealed class CampanhaService(CampanhasDbContext db, TimeProvider relogio)
{
    public async Task<IReadOnlyList<CampanhaResponse>> ListarAsync(CancellationToken ct)
    {
        var campanhas = await db.Campanhas.AsNoTracking().OrderByDescending(c => c.CriadaEm).ToListAsync(ct);
        return campanhas.Select(CampanhaResponse.De).ToList();
    }

    public async Task<CampanhaResponse> ObterAsync(Guid id, CancellationToken ct) =>
        CampanhaResponse.De(await BuscarAsync(id, ct));

    public async Task<CampanhaResponse> CriarAsync(SalvarCampanhaRequest request, CancellationToken ct)
    {
        RecusarDataFimNoPassado(request.DataFim!.Value);

        var campanha = new Campanha
        {
            Titulo = request.Titulo.Trim(),
            Descricao = request.Descricao.Trim(),
            DataInicio = request.DataInicio!.Value.ToUniversalTime(),
            DataFim = request.DataFim.Value.ToUniversalTime(),
            MetaFinanceira = request.MetaFinanceira,
            Status = request.Status!.Value
        };

        db.Campanhas.Add(campanha);
        await db.SaveChangesAsync(ct);
        return CampanhaResponse.De(campanha);
    }

    public async Task<CampanhaResponse> EditarAsync(Guid id, SalvarCampanhaRequest request, CancellationToken ct)
    {
        var campanha = await BuscarAsync(id, ct);
        var dataFim = request.DataFim!.Value.ToUniversalTime();

        // Manter a data original é permitido, senão não daria para concluir uma campanha vencida.
        if (dataFim != campanha.DataFim)
        {
            RecusarDataFimNoPassado(dataFim);
        }

        campanha.Titulo = request.Titulo.Trim();
        campanha.Descricao = request.Descricao.Trim();
        campanha.DataInicio = request.DataInicio!.Value.ToUniversalTime();
        campanha.DataFim = dataFim;
        campanha.MetaFinanceira = request.MetaFinanceira;
        campanha.Status = request.Status!.Value;

        await db.SaveChangesAsync(ct);
        return CampanhaResponse.De(campanha);
    }

    private async Task<Campanha> BuscarAsync(Guid id, CancellationToken ct) =>
        await db.Campanhas.SingleOrDefaultAsync(c => c.Id == id, ct)
        ?? throw new RegraDeNegocioException(StatusCodes.Status404NotFound, "Campanha não encontrada.");

    private void RecusarDataFimNoPassado(DateTimeOffset dataFim)
    {
        if (dataFim <= relogio.GetUtcNow())
        {
            throw new RegraDeNegocioException(
                StatusCodes.Status400BadRequest, "A data de fim da campanha não pode estar no passado.");
        }
    }
}
