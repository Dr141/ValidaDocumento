using System.Text.RegularExpressions;
using ValidaDocumento.Domain.Exceptions;
using ValidaDocumento.Domain.Services;

namespace ValidaDocumento.Domain.ValueObjects;

/// <summary>
/// Value Object imutável que representa um CNPJ brasileiro válido.
/// </summary>
public sealed partial record Cnpj
{
    [GeneratedRegex(@"^\d{14}$")]
    private static partial Regex SomenteDigitosRegex();

    [GeneratedRegex(@"^\d{2}\.\d{3}\.\d{3}/\d{4}-\d{2}$")]
    private static partial Regex FormatoMascaraRegex();

    /// <summary>
    /// Valor normalizado do CNPJ contendo apenas os 14 dígitos numéricos.
    /// </summary>
    public string Valor { get; }

    /// <summary>
    /// Retorna o CNPJ sem formatação (<c>00000000000000</c>).
    /// </summary>
    public string SemFormatacao => Valor;

    /// <summary>
    /// Retorna o CNPJ formatado no padrão brasileiro (<c>00.000.000/0000-00</c>).
    /// </summary>
    public string Formatado => $"{Valor[..2]}.{Valor[2..5]}.{Valor[5..8]}/{Valor[8..12]}-{Valor[12..]}";

    private Cnpj(string valor)
    {
        Valor = valor;
    }

    /// <summary>
    /// Cria uma instância válida de <see cref="Cnpj"/> a partir de uma string com ou sem máscara.
    /// </summary>
    /// <param name="numeroCnpj">CNPJ no formato <c>00000000000000</c> ou <c>00.000.000/0000-00</c>.</param>
    /// <returns>Instância validada de <see cref="Cnpj"/>.</returns>
    /// <exception cref="DocumentoInvalidoException">Lançada quando o CNPJ é nulo, mal formatado ou possui dígitos verificadores inválidos.</exception>
    public static Cnpj Criar(string? numeroCnpj)
    {
        if (string.IsNullOrWhiteSpace(numeroCnpj))
        {
            throw new DocumentoInvalidoException("O CNPJ não pode ser nulo ou vazio.", numeroCnpj);
        }

        string valor = numeroCnpj.Trim();

        if (!SomenteDigitosRegex().IsMatch(valor))
        {
            if (!FormatoMascaraRegex().IsMatch(valor))
            {
                throw new DocumentoInvalidoException("O CNPJ deve conter 14 dígitos ou estar no formato 00.000.000/0000-00.", numeroCnpj);
            }

            valor = string.Concat(valor.Where(char.IsDigit));
        }

        if (!CalculadorDigitoVerificador.ValidarCnpj(valor))
        {
            throw new DocumentoInvalidoException("O CNPJ informado é inválido.", numeroCnpj);
        }

        return new Cnpj(valor);
    }

    /// <summary>
    /// Tenta criar uma instância válida de <see cref="Cnpj"/> sem lançar exceção.
    /// </summary>
    /// <param name="numeroCnpj">CNPJ no formato <c>00000000000000</c> ou <c>00.000.000/0000-00</c>.</param>
    /// <param name="cnpj">Instância criada quando válido, ou <see langword="null"/> quando inválido.</param>
    /// <returns><see langword="true"/> se o CNPJ for válido; caso contrário, <see langword="false"/>.</returns>
    public static bool TryCriar(string? numeroCnpj, out Cnpj? cnpj)
    {
        try
        {
            cnpj = Criar(numeroCnpj);
            return true;
        }
        catch (DocumentoInvalidoException)
        {
            cnpj = null;
            return false;
        }
    }

    /// <summary>
    /// Verifica se o CNPJ informado é válido.
    /// </summary>
    /// <param name="numeroCnpj">CNPJ no formato <c>00000000000000</c> ou <c>00.000.000/0000-00</c>.</param>
    /// <returns><see langword="true"/> se válido; caso contrário, <see langword="false"/>.</returns>
    public static bool EhValido(string? numeroCnpj) => TryCriar(numeroCnpj, out _);

    /// <summary>
    /// Retorna a representação formatada do CNPJ (<c>00.000.000/0000-00</c>).
    /// </summary>
    public override string ToString() => Formatado;
}
