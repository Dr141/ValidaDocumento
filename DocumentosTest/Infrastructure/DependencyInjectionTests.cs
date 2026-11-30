using Microsoft.Extensions.DependencyInjection;
using ValidaDocumento.Application.Interfaces;
using ValidaDocumento.Infrastructure.DependencyInjection;

namespace ValidaDocumento.Tests.Infrastructure;

[TestFixture]
public class DependencyInjectionTests
{
    [Test]
    public void AddValidaDocumento_DeveRegistrarEResolverIDocumentoService()
    {
        var services = new ServiceCollection();
        services.AddValidaDocumento();

        using var provider = services.BuildServiceProvider();
        var documentoService = provider.GetService<IDocumentoService>();

        Assert.That(documentoService, Is.Not.Null);
        Assert.That(documentoService!.ValidarCpf("52998224725"), Is.True);
    }

    [Test]
    public void AddValidaDocumento_ComServicesNulo_DeveLancarArgumentNullException()
    {
        IServiceCollection? services = null;
        Assert.Throws<ArgumentNullException>(() => services!.AddValidaDocumento());
    }
}
