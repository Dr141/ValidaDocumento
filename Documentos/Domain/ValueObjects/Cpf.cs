using System.Text.RegularExpressions;
using ValidaDocumento.Domain.Exceptions;
using ValidaDocumento.Domain.Services;

namespace ValidaDocumento.Domain.ValueObjects;

/// <summary>
/// Value Object imutável que representa um CPF brasileiro válido.
/// </summary>
public sealed partial record Cpf
{
    [GeneratedRegex(@"^\d{11}$")]
    private static partial Regex SomenteDigitosRegex();

    [GeneratedRegex(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$")]
    private static partial Regex FormatoMascaraRegex();

    /// <summary>
    /// Valor normalizado do CPF contendo apenas os 11 dígitos numéricos.
    /// </summary>
    public string Valor { get; }

    /// <summary>
    /// Retorna o CPF sem formatação (<c>00000000000</c>).
    /// </summary>
    public string SemFormatacao => Valor;

    /// <summary>
    /// Retorna o CPF formatado no padrão brasileiro (<c>000.000.000-00</c>).
    /// </summary>
    public string Formatado => $"{Valor[..3]}.{Valor[3..6]}.{Valor[6..9]}-{Valor[9..]}";

    private Cpf(string valor)
    {
        Valor = valor;
    }

    /// <summary>
    /// Cria uma instância válida de <see cref="Cpf"/> a partir de uma string com ou sem máscara.
    /// </summary>
    /// <param name="numeroCpf">CPF no formato <c>00000000000</c> ou <c>000.000.000-00</c>.</param>
    /// <returns>Instância validada de <see cref="Cpf"/>.</returns>
    /// <exception cref="DocumentoInvalidoException">Lançada quando o CPF é nulo, mal formatado ou possui dígitos verificadores inválidos.</exception>
    public static Cpf Criar(string? numeroCpf)
    {
        if (string.IsNullOrWhiteSpace(numeroCpf))
        {
            throw new DocumentoInvalidoException("O CPF não pode ser nulo ou vazio.", numeroCpf);
        }

        string valor = numeroCpf.Trim();

        if (!SomenteDigitosRegex().IsMatch(valor))
        {
            if (!FormatoMascaraRegex().IsMatch(valor))
            {
                throw new DocumentoInvalidoException("O CPF deve conter 11 dígitos ou estar no formato 000.000.000-00.", numeroCpf);
            }

            valor = string.Concat(valor.Where(char.IsDigit));
        }

        if (!CalculadorDigitoVerificador.ValidarCpf(valor))
        {
            throw new DocumentoInvalidoException("O CPF informado é inválido.", numeroCpf);
        }

        return new Cpf(valor);
    }

    /// <summary>
    /// Tenta criar uma instância válida de <see cref="Cpf"/> sem lançar exceção.
    /// </summary>
    /// <param name="numeroCpf">CPF no formato <c>00000000000</c> ou <c>000.000.000-00</c>.</param>
    /// <param name="cpf">Instância criada quando válido, ou <see langword="null"/> quando inválido.</param>
    /// <returns><see langword="true"/> se o CPF for válido; caso contrário, <see langword="false"/>.</returns>
    public static bool TryCriar(string? numeroCpf, out Cpf? cpf)
    {
        try
        {
            cpf = Criar(numeroCpf);
            return true;
        }
        catch (DocumentoInvalidoException)
        {
            cpf = null;
            return false;
        }
    }

    /// <summary>
    /// Verifica se o CPF informado é válido.
    /// </summary>
    /// <param name="numeroCpf">CPF no formato <c>00000000000</c> ou <c>000.000.000-00</c>.</param>
    /// <returns><see langword="true"/> se válido; caso contrário, <see langword="false"/>.</returns>
    public static bool EhValido(string? numeroCpf) => TryCriar(numeroCpf, out _);

    /// <summary>
    /// Retorna a representação formatada do CPF (<c>000.000.000-00</c>).
    /// </summary>
    public override string ToString() => Formatado;
}
