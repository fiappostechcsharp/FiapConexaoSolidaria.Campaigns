using FiapConexaoSolidaria.Campaigns.Dtos;
using FiapConexaoSolidaria.Campaigns.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace FiapConexaoSolidaria.Campaigns.Controllers;

[ApiController]
[Route("api/usuarios")]
public sealed class UsuariosController(UsuarioService usuarios) : ControllerBase
{
    /// <summary>Cadastro público de doador.</summary>
    [HttpPost]
    [ProducesResponseType<UsuarioResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cadastrar(CadastrarDoadorRequest request, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await usuarios.CadastrarDoadorAsync(request, ct));

    /// <summary>Login de doador ou gestor; devolve o token JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<LoginResponse> Login(LoginRequest request, CancellationToken ct) =>
        await usuarios.LoginAsync(request, ct);
}
