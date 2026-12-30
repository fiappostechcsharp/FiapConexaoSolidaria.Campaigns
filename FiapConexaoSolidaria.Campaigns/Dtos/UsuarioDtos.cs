using FiapConexaoSolidaria.Campaigns.Dominio;

namespace FiapConexaoSolidaria.Campaigns.Dtos;

public sealed record CadastrarDoadorRequest(string NomeCompleto, string Email, string Cpf, string Senha);

public sealed record UsuarioResponse(Guid Id, string NomeCompleto, string Email, Perfil Perfil)
{
    public static UsuarioResponse De(Usuario usuario) =>
        new(usuario.Id, usuario.NomeCompleto, usuario.Email, usuario.Perfil);
}

public sealed record LoginRequest(string Email, string Senha);

public sealed record LoginResponse(string Token, DateTimeOffset ExpiraEm, UsuarioResponse Usuario);
