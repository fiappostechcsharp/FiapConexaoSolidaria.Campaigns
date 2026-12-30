using System.Security.Claims;
using FiapConexaoSolidaria.Campaigns.Dominio;
using FiapConexaoSolidaria.Campaigns.Dtos;
using FiapConexaoSolidaria.Campaigns.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FiapConexaoSolidaria.Campaigns.Controllers;

[ApiController]
[Route("api/doacoes")]
[Authorize(Roles = nameof(Perfil.Doador))]
public sealed class DoacoesController(DoacaoService doacoes) : ControllerBase
{
    /// <summary>Recebe a intenção de doação; o total é atualizado depois, pelo Worker.</summary>
    [HttpPost]
    [ProducesResponseType<DoacaoResponse>(StatusCodes.Status202Accepted)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Doar(DoarRequest request, CancellationToken ct)
    {
        var idDoador = Guid.Parse(User.FindFirstValue(ClaimsDoToken.Id)!);
        return Accepted(await doacoes.DoarAsync(idDoador, request, ct));
    }
}
