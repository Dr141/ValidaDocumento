# ValidaDocumento

Biblioteca **.NET 10** estruturada em **Domain-Driven Design (DDD)** e desenvolvida com **Test-Driven Development (TDD)** para validação, formatação e manipulação de documentos brasileiros (**CPF** e **CNPJ**).

Distribuída como pacote NuGet via **GitHub Packages** (`ValidaDocumento`).

---

## Arquitetura (DDD)

```
ValidaDocumento
├── Domain
│   ├── ValueObjects/   # Cpf e Cnpj (imutáveis, validação de formato e dígitos verificadores)
│   ├── Services/       # CalculadorDigitoVerificador (cálculo módulo 11)
│   └── Exceptions/     # DocumentoInvalidoException
├── Application
│   ├── Interfaces/     # IDocumentoService
│   └── Services/       # DocumentoService
└── Infrastructure
    └── DependencyInjection/ # AddValidaDocumento() para Microsoft.Extensions.DependencyInjection
```

---

## Instalação (GitHub Packages)

Adicione a fonte do GitHub Packages (caso ainda não tenha configurado):

```bash
dotnet nuget add source https://nuget.pkg.github.com/Dr141/index.json \
  --name github-dr141 \
  --username <SEU_USUARIO_GITHUB> \
  --password <SEU_PERSONAL_ACCESS_TOKEN> \
  --store-password-in-clear-text
```

Instale o pacote no seu projeto:

```bash
dotnet add package ValidaDocumento
```

---

## Exemplos de Uso

### 1. Usando Injeção de Dependência (`AddValidaDocumento` + `IDocumentoService`)

```csharp
using Microsoft.Extensions.DependencyInjection;
using ValidaDocumento.Application.Interfaces;
using ValidaDocumento.Infrastructure.DependencyInjection;

var services = new ServiceCollection();
services.AddValidaDocumento();

using var provider = services.BuildServiceProvider();
var documentoService = provider.GetRequiredService<IDocumentoService>();

bool cpfValido = documentoService.ValidarCpf("529.982.247-25");
bool cnpjValido = documentoService.ValidarCnpj("11.222.333/0001-81");

string cpfFormatado = documentoService.FormatarCpf("52998224725");         // 529.982.247-25
string cnpjLimpo = documentoService.RemoverFormatacaoCnpj("11.222.333/0001-81"); // 11222333000181
```

### 2. Usando os Value Objects de Domínio (`Cpf` e `Cnpj`)

```csharp
using ValidaDocumento.Domain.ValueObjects;

var cpf = Cpf.Criar("52998224725");
Console.WriteLine(cpf.Formatado);     // 529.982.247-25
Console.WriteLine(cpf.SemFormatacao); // 52998224725

if (Cnpj.TryCriar("11.222.333/0001-81", out var cnpj))
{
    Console.WriteLine(cnpj!.Formatado);     // 11.222.333/0001-81
    Console.WriteLine(cnpj.SemFormatacao);  // 11222333000181
}
```

---

## Build, Testes e Empacotamento

```bash
# Compilar e executar todos os testes unitários
dotnet test -c Release --verbosity normal

# Gerar pacote NuGet (.nupkg e .snupkg)
dotnet pack Documentos/Documentos.csproj -c Release -o ./artifacts
```

### Publicação no GitHub Packages

O workflow [.github/workflows/publish-nuget.yml](.github/workflows/publish-nuget.yml) executa restore, build, testes, empacotamento e publicação automática no GitHub Packages ao enviar uma tag `v*` (ex.: `git tag v2.0.0 && git push origin v2.0.0`) ou via execução manual (`workflow_dispatch`).
