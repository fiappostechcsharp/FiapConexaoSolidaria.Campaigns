namespace FiapConexaoSolidaria.Campaigns.Erros;

public sealed class RegraDeNegocioException(int statusCode, string mensagem, Exception? causa = null)
    : Exception(mensagem, causa)
{
    public int StatusCode { get; } = statusCode;
}
