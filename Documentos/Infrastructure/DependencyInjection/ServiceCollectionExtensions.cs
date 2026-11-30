using Microsoft.Extensions.DependencyInjection;
using ValidaDocumento.Application.Interfaces;
using ValidaDocumento.Application.Services;

namespace ValidaDocumento.Infrastructure.DependencyInjection;

/// <summary>
/// Extensões de configuração de injeção de dependência para a biblioteca <c>ValidaDocumento</c>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registra os serviços da biblioteca <c>ValidaDocumento</c> no container de DI.
    /// </summary>
    /// <param name="services">Coleção de serviços.</param>
    /// <returns>A mesma instância de <see cref="IServiceCollection"/> para encadeamento.</returns>
    public static IServiceCollection AddValidaDocumento(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddSingleton<IDocumentoService, DocumentoService>();
        return services;
    }
}
