namespace ValidaDocumento.Domain.Services;

/// <summary>
/// Serviço interno de domínio para cálculo de dígitos verificadores de CPF e CNPJ.
/// </summary>
internal static class CalculadorDigitoVerificador
{
    private static readonly int[] MultiplicadoresCnpj1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] MultiplicadoresCnpj2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    internal static bool TodosDigitosIguais(string digitos)
    {
        for (int i = 1; i < digitos.Length; i++)
        {
            if (digitos[i] != digitos[0])
            {
                return false;
            }
        }

        return true;
    }

    internal static bool ValidarCpf(string digitos)
    {
        if (digitos.Length != 11 || TodosDigitosIguais(digitos))
        {
            return false;
        }

        int soma1 = 0;
        for (int i = 0; i < 9; i++)
        {
            soma1 += (digitos[i] - '0') * (10 - i);
        }

        int dv1 = CalcularModulo11(soma1);
        if ((digitos[9] - '0') != dv1)
        {
            return false;
        }

        int soma2 = 0;
        for (int i = 0; i < 10; i++)
        {
            soma2 += (digitos[i] - '0') * (11 - i);
        }

        int dv2 = CalcularModulo11(soma2);
        return (digitos[10] - '0') == dv2;
    }

    internal static bool ValidarCnpj(string digitos)
    {
        if (digitos.Length != 14 || TodosDigitosIguais(digitos))
        {
            return false;
        }

        int soma1 = 0;
        for (int i = 0; i < 12; i++)
        {
            soma1 += (digitos[i] - '0') * MultiplicadoresCnpj1[i];
        }

        int dv1 = CalcularModulo11(soma1);
        if ((digitos[12] - '0') != dv1)
        {
            return false;
        }

        int soma2 = 0;
        for (int i = 0; i < 13; i++)
        {
            soma2 += (digitos[i] - '0') * MultiplicadoresCnpj2[i];
        }

        int dv2 = CalcularModulo11(soma2);
        return (digitos[13] - '0') == dv2;
    }

    private static int CalcularModulo11(int soma)
    {
        int resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
