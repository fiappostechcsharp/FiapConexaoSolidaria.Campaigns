namespace FiapConexaoSolidaria.Campaigns.Dominio;

public static class Cpf
{
    private const int Tamanho = 11;

    // Aceita "529.982.247-25" ou "52998224725" e devolve só os dígitos.
    public static bool TentarNormalizar(string? valor, out string digitos)
    {
        digitos = (valor ?? string.Empty).Trim();

        if (digitos.Length == 14 && digitos[3] == '.' && digitos[7] == '.' && digitos[11] == '-')
        {
            digitos = digitos.Replace(".", string.Empty).Replace("-", string.Empty);
        }

        return digitos.Length == Tamanho
            && digitos.All(char.IsAsciiDigit)
            && digitos.Distinct().Count() > 1 // 111.111.111-11 passa no cálculo, mas não existe
            && DigitoVerificador(digitos, 9) == digitos[9] - '0'
            && DigitoVerificador(digitos, 10) == digitos[10] - '0';
    }

    private static int DigitoVerificador(string digitos, int quantidade)
    {
        var soma = 0;
        for (var i = 0; i < quantidade; i++)
        {
            soma += (digitos[i] - '0') * (quantidade + 1 - i);
        }

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
