using System.Security.Claims;
using System.Text;
using FiapConexaoSolidaria.Campaigns.Configuracao;
using FiapConexaoSolidaria.Campaigns.Dados;
using FiapConexaoSolidaria.Campaigns.Dominio;
using FiapConexaoSolidaria.Campaigns.Dtos;
using FiapConexaoSolidaria.Campaigns.Erros;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Npgsql;

namespace FiapConexaoSolidaria.Campaigns.Servicos;

public sealed class UsuarioService(CampanhasDbContext db, IOptions<JwtOptions> jwt)
{
    public async Task<UsuarioResponse> CadastrarDoadorAsync(CadastrarDoadorRequest request, CancellationToken ct)
    {
        Cpf.TentarNormalizar(request.Cpf, out var cpf);

        var usuario = new Usuario
        {
            NomeCompleto = request.NomeCompleto.Trim(),
            Email = Usuario.NormalizarEmail(request.Email),
            Cpf = cpf,
            SenhaHash = SenhaHasher.Gerar(request.Senha),
            Perfil = Perfil.Doador
        };

        db.Usuarios.Add(usuario);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // O índice único decide: consultar antes deixaria passar dois cadastros simultâneos.
            throw new RegraDeNegocioException(StatusCodes.Status409Conflict, "E-mail já cadastrado.", ex);
        }

        return UsuarioResponse.De(usuario);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var email = Usuario.NormalizarEmail(request.Email);
        var usuario = await db.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.Email == email, ct);

        if (!SenhaHasher.Conferir(request.Senha, usuario?.SenhaHash) || usuario is null)
        {
            throw new RegraDeNegocioException(StatusCodes.Status401Unauthorized, "E-mail ou senha inválidos.");
        }

        var expiraEm = DateTimeOffset.UtcNow.AddMinutes(jwt.Value.ExpiracaoMinutos);
        return new LoginResponse(GerarToken(usuario, expiraEm), expiraEm, UsuarioResponse.De(usuario));
    }

    private string GerarToken(Usuario usuario, DateTimeOffset expiraEm) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Value.Issuer,
            Audience = jwt.Value.Audience,
            Expires = expiraEm.UtcDateTime,
            Subject = new ClaimsIdentity(
            [
                new Claim(ClaimsDoToken.Id, usuario.Id.ToString()),
                new Claim(ClaimsDoToken.Email, usuario.Email),
                new Claim(ClaimsDoToken.Nome, usuario.NomeCompleto),
                new Claim(ClaimsDoToken.Perfil, usuario.Perfil.ToString())
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.SecretKey)),
                SecurityAlgorithms.HmacSha256)
        });
}
