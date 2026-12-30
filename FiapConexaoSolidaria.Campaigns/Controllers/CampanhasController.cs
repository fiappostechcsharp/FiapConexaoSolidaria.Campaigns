using FiapConexaoSolidaria.Campaigns.Dominio;
using FiapConexaoSolidaria.Campaigns.Dtos;
using FiapConexaoSolidaria.Campaigns.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FiapConexaoSolidaria.Campaigns.Controllers;

[ApiController]
[Route("api/campanhas")]
[Authorize(Roles = nameof(Perfil.GestorONG))]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public sealed class CampanhasController(CampanhaService campanhas) : ControllerBase
{
    /// <summary>Lista todas as campanhas, em qualquer status (gestor).</summary>
    [HttpGet]
    public async Task<IReadOnlyList<CampanhaResponse>> Listar(CancellationToken ct) =>
        await campanhas.ListarAsync(ct);

    /// <summary>Consulta uma campanha (gestor).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<CampanhaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<CampanhaResponse> Obter(Guid id, CancellationToken ct) =>
        await campanhas.ObterAsync(id, ct);

    /// <summary>Cria uma campanha (gestor).</summary>
    [HttpPost]
    [ProducesResponseType<CampanhaResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar(SalvarCampanhaRequest request, CancellationToken ct)
    {
        var campanha = await campanhas.CriarAsync(request, ct);
        return CreatedAtAction(nameof(Obter), new { id = campanha.Id }, campanha);
    }

    /// <summary>Edita uma campanha, inclusive o status (gestor).</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<CampanhaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<CampanhaResponse> Editar(Guid id, SalvarCampanhaRequest request, CancellationToken ct) =>
        await campanhas.EditarAsync(id, request, ct);
}
