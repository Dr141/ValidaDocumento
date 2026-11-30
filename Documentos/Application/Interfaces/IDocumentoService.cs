using ValidaDocumento.Domain.ValueObjects;

namespace ValidaDocumento.Application.Interfaces;

/// <summary>
/// Serviço de aplicação para validação, criação e formatação de documentos brasileiros (CPF e CNPJ).
/// </summary>
public interface IDocumentoService
{
    /// <summary>
    /// Verifica se o CPF informado é válido.
    /// </summary>
    bool ValidarCpf(string? cpf);

    /// <summary>
    /// Verifica se o CNPJ informado é válido.
    /// </summary>
    bool ValidarCnpj(string? cnpj);

    /// <summary>
    /// Cria um Value Object <see cref="Cpf"/> validado.
    /// </summary>
    Cpf CriarCpf(string? cpf);

    /// <summary>
    /// Cria um Value Object <see cref="Cnpj"/> validado.
    /// </summary>
    Cnpj CriarCnpj(string? cnpj);

    /// <summary>
    /// Valida e formata um CPF no padrão <c>000.000.000-00</c>.
    /// </summary>
    string FormatarCpf(string? cpf);

    /// <summary>
    /// Valida e formata um CNPJ no padrão <c>00.000.000/0000-00</c>.
    /// </summary>
    string FormatarCnpj(string? cnpj);

    /// <summary>
    /// Valida e remove a formatação de um CPF (<c>00000000000</c>).
    /// </summary>
    string RemoverFormatacaoCpf(string? cpf);

    /// <summary>
    /// Valida e remove a formatação de um CNPJ (<c>00000000000000</c>).
    /// </summary>
    string RemoverFormatacaoCnpj(string? cnpj);
}
