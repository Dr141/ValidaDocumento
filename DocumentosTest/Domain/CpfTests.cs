using ValidaDocumento.Domain.Exceptions;
using ValidaDocumento.Domain.ValueObjects;

namespace ValidaDocumento.Tests.Domain;

[TestFixture]
public class CpfTests
{
    private const string CpfValidoSemMascara = "52998224725";
    private const string CpfValidoComMascara = "529.982.247-25";

    [Test]
    public void Criar_ComCpfValidoSemMascara_DeveNormalizarEFormatarCorretamente()
    {
        var cpf = Cpf.Criar(CpfValidoSemMascara);

        Assert.Multiple(() =>
        {
            Assert.That(cpf.Valor, Is.EqualTo(CpfValidoSemMascara));
            Assert.That(cpf.SemFormatacao, Is.EqualTo(CpfValidoSemMascara));
            Assert.That(cpf.Formatado, Is.EqualTo(CpfValidoComMascara));
            Assert.That(cpf.ToString(), Is.EqualTo(CpfValidoComMascara));
        });
    }

    [Test]
    public void Criar_ComCpfValidoComMascaraEEspacos_DeveNormalizarCorretamente()
    {
        var cpf = Cpf.Criar($"  {CpfValidoComMascara}  ");

        Assert.Multiple(() =>
        {
            Assert.That(cpf.SemFormatacao, Is.EqualTo(CpfValidoSemMascara));
            Assert.That(cpf.Formatado, Is.EqualTo(CpfValidoComMascara));
        });
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Criar_ComCpfNuloOuVazio_DeveLancarDocumentoInvalidoException(string? input)
    {
        var ex = Assert.Throws<DocumentoInvalidoException>(() => Cpf.Criar(input));
        Assert.That(ex!.Documento, Is.EqualTo(input));
    }

    [TestCase("123456")]
    [TestCase("123456789012")]
    [TestCase("5299822472a")]
    [TestCase("529-982-247-25")]
    public void Criar_ComFormatoInvalido_DeveLancarDocumentoInvalidoException(string input)
    {
        Assert.Throws<DocumentoInvalidoException>(() => Cpf.Criar(input));
    }

    [TestCase("00000000000")]
    [TestCase("11111111111")]
    [TestCase("99999999999")]
    [TestCase("52998224724")]
    [TestCase("52998224715")]
    public void Criar_ComDigitosRepetidosOuVerificadorInvalido_DeveLancarDocumentoInvalidoException(string input)
    {
        Assert.Throws<DocumentoInvalidoException>(() => Cpf.Criar(input));
    }

    [Test]
    public void TryCriar_ComCpfValido_DeveRetornarTrueEInstancia()
    {
        bool criado = Cpf.TryCriar(CpfValidoComMascara, out var cpf);

        Assert.Multiple(() =>
        {
            Assert.That(criado, Is.True);
            Assert.That(cpf, Is.Not.Null);
            Assert.That(cpf!.SemFormatacao, Is.EqualTo(CpfValidoSemMascara));
        });
    }

    [Test]
    public void TryCriar_ComCpfInvalido_DeveRetornarFalseENull()
    {
        bool criado = Cpf.TryCriar("11111111111", out var cpf);

        Assert.Multiple(() =>
        {
            Assert.That(criado, Is.False);
            Assert.That(cpf, Is.Null);
        });
    }

    [Test]
    public void EhValido_DeveRefletirValidadeDoCpf()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Cpf.EhValido(CpfValidoSemMascara), Is.True);
            Assert.That(Cpf.EhValido(CpfValidoComMascara), Is.True);
            Assert.That(Cpf.EhValido("00000000000"), Is.False);
            Assert.That(Cpf.EhValido(null), Is.False);
        });
    }

    [Test]
    public void IgualdadePorValor_ComMesmoCpfComESemMascara_DeveSerIgual()
    {
        var cpf1 = Cpf.Criar(CpfValidoSemMascara);
        var cpf2 = Cpf.Criar(CpfValidoComMascara);

        Assert.That(cpf1, Is.EqualTo(cpf2));
        Assert.That(cpf1.GetHashCode(), Is.EqualTo(cpf2.GetHashCode()));
    }
}
