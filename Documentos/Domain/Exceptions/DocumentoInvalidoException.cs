namespace ValidaDocumento.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando um documento (CPF ou CNPJ) é inválido.
/// </summary>
public sealed class DocumentoInvalidoException : Exception
{
    /// <summary>
    /// Valor do documento informado que originou a falha.
    /// </summary>
    public string? Documento { get; }

    /// <summary>
    /// Inicializa uma nova instância de <see cref="DocumentoInvalidoException"/>.
    /// </summary>
    /// <param name="message">Mensagem descritiva do erro de validação.</param>
    /// <param name="documento">Documento informado (opcional).</param>
    public DocumentoInvalidoException(string message, string? documento = null)
        : base(message)
    {
        Documento = documento;
    }
}
