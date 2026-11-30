using ValidaDocumento.Domain.Exceptions;
using ValidaDocumento.Domain.ValueObjects;

namespace ValidaDocumento.Tests.Domain;

[TestFixture]
public class CnpjTests
{
    private const string CnpjValidoSemMascara = "11222333000181";
    private const string CnpjValidoComMascara = "11.222.333/0001-81";

    [Test]
    public void Criar_ComCnpjValidoSemMascara_DeveNormalizarEFormatarCorretamente()
    {
        var cnpj = Cnpj.Criar(CnpjValidoSemMascara);

        Assert.Multiple(() =>
        {
            Assert.That(cnpj.Valor, Is.EqualTo(CnpjValidoSemMascara));
            Assert.That(cnpj.SemFormatacao, Is.EqualTo(CnpjValidoSemMascara));
            Assert.That(cnpj.Formatado, Is.EqualTo(CnpjValidoComMascara));
            Assert.That(cnpj.ToString(), Is.EqualTo(CnpjValidoComMascara));
        });
    }

    [Test]
    public void Criar_ComCnpjValidoComMascaraEEspacos_DeveNormalizarCorretamente()
    {
        var cnpj = Cnpj.Criar($"  {CnpjValidoComMascara}  ");

        Assert.Multiple(() =>
        {
            Assert.That(cnpj.SemFormatacao, Is.EqualTo(CnpjValidoSemMascara));
            Assert.That(cnpj.Formatado, Is.EqualTo(CnpjValidoComMascara));
        });
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Criar_ComCnpjNuloOuVazio_DeveLancarDocumentoInvalidoException(string? input)
    {
        var ex = Assert.Throws<DocumentoInvalidoException>(() => Cnpj.Criar(input));
        Assert.That(ex!.Documento, Is.EqualTo(input));
    }

    [TestCase("123456")]
    [TestCase("112223330001819")]
    [TestCase("1122233300018a")]
    [TestCase("11.222.333-0001-81")]
    public void Criar_ComFormatoInvalido_DeveLancarDocumentoInvalidoException(string input)
    {
        Assert.Throws<DocumentoInvalidoException>(() => Cnpj.Criar(input));
    }

    [TestCase("00000000000000")]
    [TestCase("11111111111111")]
    [TestCase("11222333000180")]
    [TestCase("11222333000191")]
    public void Criar_ComDigitosRepetidosOuVerificadorInvalido_DeveLancarDocumentoInvalidoException(string input)
    {
        Assert.Throws<DocumentoInvalidoException>(() => Cnpj.Criar(input));
    }

    [Test]
    public void TryCriar_ComCnpjValido_DeveRetornarTrueEInstancia()
    {
        bool criado = Cnpj.TryCriar(CnpjValidoComMascara, out var cnpj);

        Assert.Multiple(() =>
        {
            Assert.That(criado, Is.True);
            Assert.That(cnpj, Is.Not.Null);
            Assert.That(cnpj!.SemFormatacao, Is.EqualTo(CnpjValidoSemMascara));
        });
    }

    [Test]
    public void TryCriar_ComCnpjInvalido_DeveRetornarFalseENull()
    {
        bool criado = Cnpj.TryCriar("00000000000000", out var cnpj);

        Assert.Multiple(() =>
        {
            Assert.That(criado, Is.False);
            Assert.That(cnpj, Is.Null);
        });
    }

    [Test]
    public void EhValido_DeveRefletirValidadeDoCnpj()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Cnpj.EhValido(CnpjValidoSemMascara), Is.True);
            Assert.That(Cnpj.EhValido(CnpjValidoComMascara), Is.True);
            Assert.That(Cnpj.EhValido("00000000000000"), Is.False);
            Assert.That(Cnpj.EhValido(null), Is.False);
        });
    }

    [Test]
    public void IgualdadePorValor_ComMesmoCnpjComESemMascara_DeveSerIgual()
    {
        var cnpj1 = Cnpj.Criar(CnpjValidoSemMascara);
        var cnpj2 = Cnpj.Criar(CnpjValidoComMascara);

        Assert.That(cnpj1, Is.EqualTo(cnpj2));
        Assert.That(cnpj1.GetHashCode(), Is.EqualTo(cnpj2.GetHashCode()));
    }
}
