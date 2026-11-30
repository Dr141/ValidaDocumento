using ValidaDocumento.Application.Services;
using ValidaDocumento.Domain.Exceptions;

namespace ValidaDocumento.Tests.Application;

[TestFixture]
public class DocumentoServiceTests
{
    private DocumentoService _service = null!;

    private const string CpfSemMascara = "52998224725";
    private const string CpfComMascara = "529.982.247-25";
    private const string CnpjSemMascara = "11222333000181";
    private const string CnpjComMascara = "11.222.333/0001-81";

    [SetUp]
    public void SetUp()
    {
        _service = new DocumentoService();
    }

    [Test]
    public void ValidarCpf_DeveRetornarTrueParaValidoEFalseParaInvalido()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_service.ValidarCpf(CpfComMascara), Is.True);
            Assert.That(_service.ValidarCpf("11111111111"), Is.False);
        });
    }

    [Test]
    public void ValidarCnpj_DeveRetornarTrueParaValidoEFalseParaInvalido()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_service.ValidarCnpj(CnpjComMascara), Is.True);
            Assert.That(_service.ValidarCnpj("00000000000000"), Is.False);
        });
    }

    [Test]
    public void FormatarCpf_E_RemoverFormatacaoCpf_DevemFuncionarComAmbosOsFormatos()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_service.FormatarCpf(CpfSemMascara), Is.EqualTo(CpfComMascara));
            Assert.That(_service.FormatarCpf(CpfComMascara), Is.EqualTo(CpfComMascara));
            Assert.That(_service.RemoverFormatacaoCpf(CpfComMascara), Is.EqualTo(CpfSemMascara));
        });
    }

    [Test]
    public void FormatarCnpj_E_RemoverFormatacaoCnpj_DevemFuncionarComAmbosOsFormatos()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_service.FormatarCnpj(CnpjSemMascara), Is.EqualTo(CnpjComMascara));
            Assert.That(_service.FormatarCnpj(CnpjComMascara), Is.EqualTo(CnpjComMascara));
            Assert.That(_service.RemoverFormatacaoCnpj(CnpjComMascara), Is.EqualTo(CnpjSemMascara));
        });
    }

    [Test]
    public void CriarCpf_E_CriarCnpj_ComDocumentosInvalidos_DevemLancarDocumentoInvalidoException()
    {
        Assert.Throws<DocumentoInvalidoException>(() => _service.CriarCpf("123"));
        Assert.Throws<DocumentoInvalidoException>(() => _service.CriarCnpj("123"));
    }
}
