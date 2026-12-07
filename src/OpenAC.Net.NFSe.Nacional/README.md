# OpenAC.Net.NFSe.Nacional

Biblioteca .NET para integrar aplicações ao Sistema Nacional da NFS-e e a provedores municipais. A biblioteca inclui os modelos XML da DPS, da NFS-e e dos eventos, além do cliente `OpenNFSeNacional` para emissão, consultas e registro de eventos.

## Instalação

```bash
dotnet add package OpenAC.Net.NFSe.Nacional
```

Compatível com .NET Framework 4.6.2 e 4.8, .NET Standard 2.0 e .NET 8, 9, 10 e 11.

## Emissão em homologação

Configure o município emissor e o certificado digital. Use um XML de DPS com os dados do prestador, do serviço e da tributação para o município escolhido. O ambiente e a versão do XML devem corresponder à configuração do cliente.

```csharp
using System;
using System.IO;
using OpenAC.Net.DFe.Core.Common;
using OpenAC.Net.NFSe.Nacional;
using OpenAC.Net.NFSe.Nacional.Common.Model;
using OpenAC.Net.NFSe.Nacional.Common.Types;

var cliente = new OpenNFSeNacional();
var config = cliente.Configuracoes;
config.WebServices.Ambiente = DFeTipoAmbiente.Homologacao;
config.WebServices.CodigoMunicipio = 3550308; // Substitua pelo código IBGE do município emissor.
config.Geral.Versao = VersaoNFSe.Ve101;
config.Geral.AssinarXml = true;
config.Certificados.CertificadoBytes = File.ReadAllBytes("certificado.pfx");
config.Certificados.Senha = Environment.GetEnvironmentVariable("NFSE_CERTIFICADO_SENHA")
    ?? throw new InvalidOperationException("Configure NFSE_CERTIFICADO_SENHA.");

using var arquivo = File.OpenRead("dps.xml");
var dps = Dps.Load(arquivo);
var resposta = await cliente.EnviarAsync(dps);

Console.WriteLine(resposta.Sucesso ? "DPS enviada com sucesso." : "Falha no envio da DPS.");
```

## Operações disponíveis

Em produção, os endereços nacionais atuais com `VersaoNFSe.Ve101` usam o leiaute da NT 004, independentemente da data de emissão. Para integrar um endpoint da NT 009 v1.02, já é possível cadastrar os endereços em `NFSeEnvironment.EnderecosV102` no ambiente correspondente e selecionar `VersaoNFSe.Ve102` em `Configuracoes.Geral.Versao` e no documento. A integração v1.02 depende dos endereços e XSDs oficiais. Quando `PathSchemas` estiver preenchido, indique a pasta de XSDs do contrato selecionado.

Consulte uma NFS-e por chave com `ConsultaChaveAsync` ou obtenha os documentos distribuídos pelo ADN com `ConsultaNsuAsync`. Para consultar os códigos de serviço parametrizados no município no Ambiente Nacional, use `ConsultarServicosMunicipaisAsync` com o código IBGE e a data de competência.

Use `EnviarEventoAsync` para transmitir um evento, como o cancelamento. O envio em lote e o download do DANFSe pelo webservice dependem do provedor configurado.

## Integrações

- [OpenAC.Net.NFSe.Nacional.Web](https://www.nuget.org/packages/OpenAC.Net.NFSe.Nacional.Web/) para registrar o cliente no ASP.NET Core e configurar o acesso por empresa.
- [OpenAC.Net.NFSe.Nacional.DANFSe.PDFSharp](https://www.nuget.org/packages/OpenAC.Net.NFSe.Nacional.DANFSe.PDFSharp/) para gerar o PDF do DANFSe a partir do XML de uma NFS-e.

O projeto é distribuído sob a [licença MIT](https://github.com/OpenAC-Net/OpenAC.Net.NFSe.Nacional/blob/main/LICENSE).
