# OpenAC.Net.NFSe.Nacional.DANFSe.PDFSharp

Biblioteca .NET para geração e impressão do **DANFSe (Documento Auxiliar da NFS-e) Padrão Nacional** em PDF utilizando **PDFsharp** (licença MIT).

Compatível com a **Nota Técnica 008, versão 1.02, de 14/07/2026**, do Sistema Nacional da NFS-e (DANFSe v2.0 com suporte à Reforma Tributária IBS/CBS).

## Instalação

```bash
dotnet add package OpenAC.Net.NFSe.Nacional.DANFSe.PDFSharp
```

Compatível com .NET Framework 4.6.2 e 4.8, .NET Standard 2.0 e .NET 8, 9, 10 e 11.

## Referência normativa

- [Nota Técnica SE/CGNFS-e nº 008, versão 1.02](https://www.gov.br/nfse/pt-br/biblioteca/documentacao-tecnica/rtc/nt-008-se-cgnfse-danfse-20260714-v1-02.pdf)
- [Documentação Técnica RTC do Sistema Nacional da NFS-e](https://www.gov.br/nfse/pt-br/biblioteca/documentacao-tecnica/rtc)

### Catálogo de municípios

Os nomes e as siglas das UFs dos municípios brasileiros são resolvidos localmente a partir de um catálogo incorporado ao pacote. O catálogo foi obtido em 01/09/2026 por meio da [API de Localidades do IBGE](https://servicodados.ibge.gov.br/api/v1/localidades/municipios?orderBy=nome) e contém somente código IBGE, nome e UF. A geração do DANFSe não realiza consultas externas.

## 🚀 Como usar

```csharp
using System.IO;
using OpenAC.Net.NFSe.Nacional.Common.Model;
using OpenAC.Net.NFSe.Nacional.DANFSe.PDFSharp;
using OpenAC.Net.NFSe.Nacional.DANFSe.PDFSharp.Configuracao;

using var arquivo = File.OpenRead("nfse.xml");
var nota = NotaFiscalServico.Load(arquivo);

var config = new DANFSeNacionalConfig
{
    Homologacao = false,
    ExibirQRCode = true,
    ExibirCanhoto = false
};

OpenDANFSeNacional.GerarPDF(nota, "danfse.pdf", config);
```

### 🔒 Criptografia e Proteção por Senha

Você pode proteger o PDF gerado contra edição, cópia ou exigir senha para abertura:

```csharp
var config = new DANFSeNacionalConfig
{
    Seguranca = new DANFSeSegurancaConfig
    {
        SenhaUsuario = "123456",            // Senha para abrir e visualizar o PDF
        SenhaProprietario = "adminMaster",  // Senha do proprietário / administrador
        PermitirImpressao = true,           // Permite imprimir
        PermitirModificacao = false,        // Bloqueia edição do PDF
        PermitirCopiarConteudo = false      // Bloqueia cópia de texto/gráficos
    }
};

OpenDANFSeNacional.GerarPDF(nota, "danfse_protegido.pdf", config);
```

## 📄 Licença
Distribuído sob a licença **MIT**.
