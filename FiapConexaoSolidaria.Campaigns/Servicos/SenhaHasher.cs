namespace FiapConexaoSolidaria.Campaigns.Servicos;

// Versão "Enhanced": o BCrypt puro ignora tudo depois do byte 72 da senha.
public static class SenhaHasher
{
    private static readonly string HashDescartavel = Gerar(Guid.NewGuid().ToString());

    public static string Gerar(string senha) => BCrypt.Net.BCrypt.EnhancedHashPassword(senha);

    // Sem hash (e-mail inexistente) verifica mesmo assim, para o tempo não revelar quem tem conta.
    public static bool Conferir(string senha, string? hash) =>
        BCrypt.Net.BCrypt.EnhancedVerify(senha, hash ?? HashDescartavel) && hash is not null;
}
