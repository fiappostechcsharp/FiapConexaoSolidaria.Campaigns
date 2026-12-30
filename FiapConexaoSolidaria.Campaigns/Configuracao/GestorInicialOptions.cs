namespace FiapConexaoSolidaria.Campaigns.Configuracao;

public sealed class GestorInicialOptions
{
    public const string Secao = "GestorInicial";

    public string NomeCompleto { get; set; } = "Gestor da ONG";
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}
