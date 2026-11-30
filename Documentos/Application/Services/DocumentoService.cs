using ValidaDocumento.Application.Interfaces;
using ValidaDocumento.Domain.ValueObjects;

namespace ValidaDocumento.Application.Services;

/// <summary>
/// Implementação padrão de <see cref="IDocumentoService"/> delegando regras de domínio aos Value Objects.
/// </summary>
public sealed class DocumentoService : IDocumentoService
{
    /// <inheritdoc />
    public bool ValidarCpf(string? cpf) => Cpf.EhValido(cpf);

    /// <inheritdoc />
    public bool ValidarCnpj(string? cnpj) => Cnpj.EhValido(cnpj);

    /// <inheritdoc />
    public Cpf CriarCpf(string? cpf) => Cpf.Criar(cpf);

    /// <inheritdoc />
    public Cnpj CriarCnpj(string? cnpj) => Cnpj.Criar(cnpj);

    /// <inheritdoc />
    public string FormatarCpf(string? cpf) => Cpf.Criar(cpf).Formatado;

    /// <inheritdoc />
    public string FormatarCnpj(string? cnpj) => Cnpj.Criar(cnpj).Formatado;

    /// <inheritdoc />
    public string RemoverFormatacaoCpf(string? cpf) => Cpf.Criar(cpf).SemFormatacao;

    /// <inheritdoc />
    public string RemoverFormatacaoCnpj(string? cnpj) => Cnpj.Criar(cnpj).SemFormatacao;
}
