using FiapConexaoSolidaria.Campaigns.Configuracao;
using FiapConexaoSolidaria.Campaigns.Dominio;
using FiapConexaoSolidaria.Campaigns.Servicos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FiapConexaoSolidaria.Campaigns.Dados;

public static class InicializadorDoBanco
{
    public static async Task InicializarBancoAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CampanhasDbContext>();

        await db.Database.MigrateAsync();
        await CriarGestorInicialAsync(
            db, scope.ServiceProvider.GetRequiredService<IOptions<GestorInicialOptions>>().Value, app.Logger);
    }

    private static async Task CriarGestorInicialAsync(CampanhasDbContext db, GestorInicialOptions gestor, ILogger logger)
    {
        if (await db.Usuarios.AnyAsync(u => u.Perfil == Perfil.GestorONG))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(gestor.Email) || string.IsNullOrWhiteSpace(gestor.Senha))
        {
            logger.LogWarning("Nenhum gestor cadastrado: defina GestorInicial:Email e GestorInicial:Senha.");
            return;
        }

        db.Usuarios.Add(new Usuario
        {
            NomeCompleto = gestor.NomeCompleto,
            Email = Usuario.NormalizarEmail(gestor.Email),
            SenhaHash = SenhaHasher.Gerar(gestor.Senha),
            Perfil = Perfil.GestorONG
        });
        await db.SaveChangesAsync();
        logger.LogInformation("Gestor inicial criado.");
    }
}
