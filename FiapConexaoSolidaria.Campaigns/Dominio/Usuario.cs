namespace FiapConexaoSolidaria.Campaigns.Dominio;

public sealed class Usuario
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public required string NomeCompleto { get; init; }
    public required string Email { get; init; }

    // Nulo só para o gestor inicial, que não é doador.
    public string? Cpf { get; init; }

    public required string SenhaHash { get; init; }
    public required Perfil Perfil { get; init; }
    public DateTimeOffset CriadoEm { get; init; } = DateTimeOffset.UtcNow;

    public static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();
}
