using System.Reflection;
using System.Text;
using OpenAC.Net.NFSe.Nacional.Common.Model;
using OpenAC.Net.NFSe.Nacional.Common.Types;
using OpenAC.Net.NFSe.Nacional.DANFSe.PDFSharp;
using OpenAC.Net.NFSe.Nacional.DANFSe.PDFSharp.Common;
using OpenAC.Net.NFSe.Nacional.DANFSe.PDFSharp.Configuracao;

namespace OpenAC.Net.NFSe.Nacional.Test;

public class TestDANFSePDF
{
    [Test]
    public async Task GerarPDF_ComDadosCompletos_GeraPdfValido()
    {
        var nota = CriarNotaExemplo();
        var config = new DANFSeNacionalConfig
        {
            Homologacao = true,
            ExibirCanhoto = true,
            ExibirQRCode = true
        };

        using var ms = new MemoryStream();
        OpenDANFSeNacional.GerarPDF(nota, ms, config);

        var pdfBytes = ms.ToArray();

        await Assert.That(pdfBytes).IsNotNull();
        await Assert.That(pdfBytes.Length).IsGreaterThan(1000);

        // O cabeçalho de um arquivo PDF válido inicia com %PDF
        var header = Encoding.ASCII.GetString(pdfBytes, 0, 4);
        await Assert.That(header).IsEqualTo("%PDF");
    }

    [Test]
    public async Task GerarPDF_ComReformaTributariaIBSCBS_GeraPdfValido()
    {
        var nota = CriarNotaExemplo();
        nota.Informacoes.IBSCBS = new RTCIBSCBS
        {
            CodigoLocalidadeIncidencia = "3550308",
            DescricaoLocalidadeIncidencia = "São Paulo",
            Valores = new RTCValoresIBSCBS
            {
                ValorBaseCalculo = 1500m,
                ValorCalcReeRepRes = 0m,
                Estado = new RTCValoresIBSCBSUf
                {
                    PercentualIBSUf = 0.10m,
                    PercentualAliquotaEfetivaUf = 0.10m
                },
                Municipio = new RTCValoresIBSCBSMunicipio
                {
                    PercentualIBSMunicipal = 0.05m,
                    PercentualAliquotaEfetivaMunicipal = 0.05m
                },
                Federal = new RTCValoresIBSCBSFederal
                {
                    PercentualCBS = 0.90m,
                    PercentualAliquotaEfetivaCBS = 0.90m
                }
            },
            Totais = new RTCTotalCIBS
            {
                TotalIBS = new RTCTotalIBS
                {
                    ValorTotalIBS = 2.25m
                },
                TotalCBS = new RTCTotalCBS
                {
                    ValorCBS = 13.50m
                },
                ValorTotalNF = 1500m
            }
        };

        nota.Informacoes.Dps.Informacoes.IBSCBS = new RTCInfoIBSCBS
        {
            FinalidadeNFSe = RTCFinNFSe.Regular,
            Valores = new RTCInfoValoresIBSCBS
            {
                Tributos = new RTCInfoTributosIBSCBS
                {
                    GrupoIBSCBS = new RTCInfoTributosSitClas
                    {
                        CodigoSituacaoTributaria = "000",
                        CodigoClassificacaoTributaria = "000001"
                    }
                }
            }
        };

        var config = new DANFSeNacionalConfig
        {
            Homologacao = false,
            ExibirCanhoto = true,
            ExibirQRCode = true
        };

        var bytes = OpenDANFSeNacional.GerarPDF(nota, config);
        await Assert.That(bytes).IsNotNull();
        await Assert.That(bytes.Length).IsGreaterThan(1000);

        var header = Encoding.ASCII.GetString(bytes, 0, 4);
        await Assert.That(header).IsEqualTo("%PDF");
    }

    [Test]
    public async Task ReimpressaoXml_LayoutAntigoELayoutNovo101_CarregaEGeraPdfValido()
    {
        // 1. Nota no layout antigo 1.01 (Produção antes de 07/12/2026: vCalcDR, vCalcReeRepRes, finNFSe dentro de IBSCBS, gIBSCBS em trib)
        var notaAntiga = CriarNotaExemplo();
        notaAntiga.Versao = "1.01";
        notaAntiga.Informacoes.Dps.Versao = VersaoNFSe.Ve101;
        notaAntiga.Informacoes.Dps.Informacoes.TipoAmbiente = OpenAC.Net.DFe.Core.Common.DFeTipoAmbiente.Producao;
        notaAntiga.Informacoes.Dps.Informacoes.DhEmissao = new DateTimeOffset(2026, 10, 15, 10, 0, 0, TimeSpan.FromHours(-3));
        notaAntiga.Informacoes.Valores.ValorBcReducaoDeducao = 50.00m;
        notaAntiga.Informacoes.IBSCBS = new RTCIBSCBS
        {
            CodigoLocalidadeIncidencia = "3550308",
            DescricaoLocalidadeIncidencia = "São Paulo",
            Valores = new RTCValoresIBSCBS
            {
                ValorCalcReeRepRes = 10.00m,
                ValorBaseCalculo = 1440.00m,
                Estado = new RTCValoresIBSCBSUf { PercentualIBSUf = 0.10m, PercentualAliquotaEfetivaUf = 0.10m },
                Municipio = new RTCValoresIBSCBSMunicipio { PercentualIBSMunicipal = 0.05m, PercentualAliquotaEfetivaMunicipal = 0.05m },
                Federal = new RTCValoresIBSCBSFederal { PercentualCBS = 0.90m, PercentualAliquotaEfetivaCBS = 0.90m }
            },
            Totais = new RTCTotalCIBS
            {
                ValorTotalNF = 1500.00m,
                TotalIBS = new RTCTotalIBS { ValorTotalIBS = 2.16m },
                TotalCBS = new RTCTotalCBS { ValorCBS = 12.96m }
            }
        };
        notaAntiga.Informacoes.Dps.Informacoes.IBSCBS = new RTCInfoIBSCBS
        {
            FinalidadeNFSe = RTCFinNFSe.Regular,
            IndicadorUsoFinal = RTCIndFinal.Nao,
            CodigoIndicadorOperacao = "100301",
            IndicadorDestinatario = RTCIndDest.Outro,
            Destinatario = new RTCInfoDest { Nome = "Destinatário de teste", CPF = "12345678901" },
            Valores = new RTCInfoValoresIBSCBS
            {
                Tributos = new RTCInfoTributosIBSCBS
                {
                    GrupoIBSCBS = new RTCInfoTributosSitClas
                    {
                        CodigoSituacaoTributaria = "000",
                        CodigoClassificacaoTributaria = "000001"
                    }
                }
            }
        };

        var xmlAntigo = notaAntiga.GetXml();
        await Assert.That(xmlAntigo).Contains("<vCalcDR>50.00</vCalcDR>");
        await Assert.That(xmlAntigo).Contains("<vCalcReeRepRes>10.00</vCalcReeRepRes>");
        await Assert.That(xmlAntigo).Contains("<gIBSCBS>");

        var notaAntigaRecarregada = NotaFiscalServico.ReadFromXml(System.Xml.Linq.XElement.Parse(xmlAntigo))!;
        await Assert.That(notaAntigaRecarregada.Informacoes.Valores.ValorBcReducaoDeducao).IsEqualTo(50.00m);
        await Assert.That(notaAntigaRecarregada.Informacoes.IBSCBS!.Valores!.ValorCalcReeRepRes).IsEqualTo(10.00m);
        await Assert.That(notaAntigaRecarregada.Informacoes.Dps.Informacoes.FinalidadeNFSe).IsEqualTo(RTCFinNFSe.Regular);
        await Assert.That(notaAntigaRecarregada.Informacoes.Dps.Informacoes.IBSCBS!.Valores!.Tributos.CodigoSituacaoTributaria).IsEqualTo("000");

        await Assert.That(notaAntigaRecarregada.Informacoes.Dps.Informacoes.Destinatario?.Nome).IsEqualTo("Destinatário de teste");

        var pdfAntigo = OpenDANFSeNacional.GerarPDF(notaAntigaRecarregada);
        await Assert.That(Encoding.ASCII.GetString(pdfAntigo, 0, 4)).IsEqualTo("%PDF");

        // 2. Nota no layout novo 1.01 (Homologação ou Produção a partir de 07/12/2026: vCalcAjusteBCISSQN, vCalcAjusteBCIBSCBS, finNFSe em infDPS, CST direto em trib)
        var notaNova = CriarNotaExemplo();
        notaNova.Versao = "1.01";
        notaNova.Informacoes.Dps.Versao = VersaoNFSe.Ve101;
        notaNova.Informacoes.Dps.Informacoes.TipoAmbiente = OpenAC.Net.DFe.Core.Common.DFeTipoAmbiente.Producao;
        notaNova.Informacoes.Dps.Informacoes.DhEmissao = new DateTimeOffset(2026, 12, 7, 10, 0, 0, TimeSpan.FromHours(-3));
        notaNova.Informacoes.Valores.ValorCalcAjusteBCISSQN = 50.00m;
        notaNova.Informacoes.IBSCBS = new RTCIBSCBS
        {
            CodigoLocalidadeIncidencia = "3550308",
            DescricaoLocalidadeIncidencia = "São Paulo",
            Valores = new RTCValoresIBSCBS
            {
                ValorCalcAjusteBCIBSCBS = 10.00m,
                ValorBaseCalculo = 1440.00m,
                Estado = new RTCValoresIBSCBSUf { PercentualIBSUf = 0.10m, PercentualAliquotaEfetivaUf = 0.10m },
                Municipio = new RTCValoresIBSCBSMunicipio { PercentualIBSMunicipal = 0.05m, PercentualAliquotaEfetivaMunicipal = 0.05m },
                Federal = new RTCValoresIBSCBSFederal { PercentualCBS = 0.90m, PercentualAliquotaEfetivaCBS = 0.90m }
            },
            Totais = new RTCTotalCIBS
            {
                ValorTotalNF = 1500.00m,
                TotalIBS = new RTCTotalIBS { ValorTotalIBS = 2.16m },
                TotalCBS = new RTCTotalCBS { ValorCBS = 12.96m }
            }
        };
        notaNova.Informacoes.VersaoCalculadoraIBSCBS = "2.0";
        notaNova.Informacoes.Dps.Informacoes.FinalidadeNFSe = RTCFinNFSe.Regular;
        notaNova.Informacoes.Dps.Informacoes.IndicadorDestinatario = RTCIndDest.Outro;
        notaNova.Informacoes.Dps.Informacoes.Destinatario = new RTCInfoDest
        {
            Nome = "Destinatário de teste",
            CPF = "12345678901"
        };
        notaNova.Informacoes.Dps.Informacoes.IBSCBS = new RTCInfoIBSCBS
        {
            IndicadorUsoFinal = RTCIndFinal.Nao,
            CodigoIndicadorOperacao = "100301",
            Valores = new RTCInfoValoresIBSCBS
            {
                Tributos = new RTCInfoTributosIBSCBS
                {
                    CodigoSituacaoTributaria = "000",
                    CodigoClassificacaoTributaria = "000001"
                }
            }
        };

        var xmlNovo = notaNova.GetXml();
        await Assert.That(xmlNovo).Contains("<vCalcAjusteBCISSQN>50.00</vCalcAjusteBCISSQN>");
        await Assert.That(xmlNovo).Contains("<vCalcAjusteBCIBSCBS>10.00</vCalcAjusteBCIBSCBS>");
        await Assert.That(xmlNovo).DoesNotContain("<gIBSCBS>");

        var notaNovaRecarregada = NotaFiscalServico.ReadFromXml(System.Xml.Linq.XElement.Parse(xmlNovo))!;
        await Assert.That(notaNovaRecarregada.Informacoes.Valores.ValorCalcAjusteBCISSQN).IsEqualTo(50.00m);
        await Assert.That(notaNovaRecarregada.Informacoes.IBSCBS!.Valores!.ValorCalcAjusteBCIBSCBS).IsEqualTo(10.00m);
        await Assert.That(notaNovaRecarregada.Informacoes.Dps.Informacoes.FinalidadeNFSe).IsEqualTo(RTCFinNFSe.Regular);
        await Assert.That(notaNovaRecarregada.Informacoes.Dps.Informacoes.IBSCBS!.Valores!.Tributos.CodigoSituacaoTributaria).IsEqualTo("000");

        await Assert.That(notaNovaRecarregada.Informacoes.VersaoCalculadoraIBSCBS).IsEqualTo("2.0");
        await Assert.That(notaNovaRecarregada.Informacoes.Dps.Informacoes.Destinatario?.Nome).IsEqualTo("Destinatário de teste");

        var pdfNovo = OpenDANFSeNacional.GerarPDF(notaNovaRecarregada);
        await Assert.That(Encoding.ASCII.GetString(pdfNovo, 0, 4)).IsEqualTo("%PDF");
    }

    [Test]
    public async Task GerarPDF_MultiplasNotas_GeraPdfComMultiplasPaginas()
    {
        var nota1 = CriarNotaExemplo();
        var nota2 = CriarNotaExemplo();
        nota2.Informacoes.NumeroNFSe = 12346;

        var config = new DANFSeNacionalConfig();
        var danfse = new OpenDANFSeNacional(config);
        var bytes = danfse.GerarPDF([nota1, nota2]);

        await Assert.That(bytes).IsNotNull();
        await Assert.That(bytes.Length).IsGreaterThan(1000);

        var header = Encoding.ASCII.GetString(bytes, 0, 4);
        await Assert.That(header).IsEqualTo("%PDF");
    }

    [Test]
    public async Task GerarPDF_ComSenhaUsuario_CriptografaPdfComSucesso()
    {
        var nota = CriarNotaExemplo();
        var config = new DANFSeNacionalConfig
        {
            Seguranca = new DANFSeSegurancaConfig
            {
                SenhaUsuario = "123456",
                SenhaProprietario = "admin987",
                PermitirImpressao = true,
                PermitirModificacao = false,
                PermitirCopiarConteudo = false
            }
        };

        var bytes = OpenDANFSeNacional.GerarPDF(nota, config);

        await Assert.That(bytes).IsNotNull();
        await Assert.That(bytes.Length).IsGreaterThan(1000);

        // Validar abertura com a senha correta
        using var ms = new MemoryStream(bytes);
        using var docProtegido = PdfSharp.Pdf.IO.PdfReader.Open(ms, "123456", PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import);

        await Assert.That(docProtegido).IsNotNull();
        await Assert.That(docProtegido.PageCount).IsEqualTo(1);
        await Assert.That(docProtegido.SecuritySettings.PermitModifyDocument).IsFalse();
    }

    [Test]
    public async Task FontResolver_CarregaFontesEmbutidasCorretamente()
    {
        var resolver = DANFSeFontResolver.Instance;
        
        var regular = resolver.GetFont("LiberationSans-Regular");
        var bold = resolver.GetFont("LiberationSans-Bold");
        var italic = resolver.GetFont("LiberationSans-Italic");
        var boldItalic = resolver.GetFont("LiberationSans-BoldItalic");

        await Assert.That(regular).IsNotNull();
        await Assert.That(bold).IsNotNull();
        await Assert.That(italic).IsNotNull();
        await Assert.That(boldItalic).IsNotNull();

        await Assert.That(regular!.Length).IsGreaterThan(100000);
        await Assert.That(bold!.Length).IsGreaterThan(100000);
    }

    [Test]
    public async Task GerarArquivosExemplosPDF()
    {
        var outputDir = Path.Combine(AppContext.BaseDirectory, "../../../../../Exemplos_PDF");
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // 1. Exemplo Padrão (Produção com Canhoto e QR Code)
        var notaPadrao = CriarNotaExemplo();
        var configPadrao = new DANFSeNacionalConfig
        {
            Homologacao = false,
            ExibirCanhoto = true,
            ExibirQRCode = true
        };
        var pathPadrao = Path.Combine(outputDir, "Exemplo_DANFSe_Nacional_Padrao.pdf");
        OpenDANFSeNacional.GerarPDF(notaPadrao, pathPadrao, configPadrao);

        // 2. Exemplo com Reforma Tributária (IBS / CBS - RTC)
        var notaRTC = CriarNotaExemplo();
        notaRTC.Informacoes.IBSCBS = new RTCIBSCBS
        {
            CodigoLocalidadeIncidencia = "3550308",
            DescricaoLocalidadeIncidencia = "São Paulo",
            Valores = new RTCValoresIBSCBS
            {
                ValorBaseCalculo = 1500m,
                ValorCalcReeRepRes = 0m,
                Estado = new RTCValoresIBSCBSUf
                {
                    PercentualIBSUf = 0.10m,
                    PercentualAliquotaEfetivaUf = 0.10m
                },
                Municipio = new RTCValoresIBSCBSMunicipio
                {
                    PercentualIBSMunicipal = 0.05m,
                    PercentualAliquotaEfetivaMunicipal = 0.05m
                },
                Federal = new RTCValoresIBSCBSFederal
                {
                    PercentualCBS = 0.90m,
                    PercentualAliquotaEfetivaCBS = 0.90m
                }
            },
            Totais = new RTCTotalCIBS
            {
                TotalIBS = new RTCTotalIBS { ValorTotalIBS = 2.25m },
                TotalCBS = new RTCTotalCBS { ValorCBS = 13.50m },
                ValorTotalNF = 1500m
            }
        };
        notaRTC.Informacoes.Dps.Informacoes.IBSCBS = new RTCInfoIBSCBS
        {
            FinalidadeNFSe = RTCFinNFSe.Regular,
            Valores = new RTCInfoValoresIBSCBS
            {
                Tributos = new RTCInfoTributosIBSCBS
                {
                    GrupoIBSCBS = new RTCInfoTributosSitClas
                    {
                        CodigoSituacaoTributaria = "000",
                        CodigoClassificacaoTributaria = "000001"
                    }
                }
            }
        };
        var pathRTC = Path.Combine(outputDir, "Exemplo_DANFSe_ReformaTributaria_IBS_CBS.pdf");
        OpenDANFSeNacional.GerarPDF(notaRTC, pathRTC, configPadrao);

        // 3. Exemplo Homologação
        var notaHomologacao = CriarNotaExemplo();
        var configHomologacao = new DANFSeNacionalConfig
        {
            Homologacao = true,
            ExibirCanhoto = true,
            ExibirQRCode = true
        };
        var pathHomologacao = Path.Combine(outputDir, "Exemplo_DANFSe_Homologacao.pdf");
        OpenDANFSeNacional.GerarPDF(notaHomologacao, pathHomologacao, configHomologacao);

        // 4. Exemplo Cancelada
        var notaCancelada = CriarNotaExemplo();
        var configCancelada = new DANFSeNacionalConfig
        {
            Homologacao = false,
            Cancelada = true,
            ExibirCanhoto = false,
            ExibirQRCode = true
        };
        var pathCancelada = Path.Combine(outputDir, "Exemplo_DANFSe_Cancelada.pdf");
        OpenDANFSeNacional.GerarPDF(notaCancelada, pathCancelada, configCancelada);

        // 5. Exemplo Protegido com Senha
        var notaProtegida = CriarNotaExemplo();
        var configProtegida = new DANFSeNacionalConfig
        {
            Homologacao = false,
            ExibirCanhoto = true,
            ExibirQRCode = true,
            Seguranca = new DANFSeSegurancaConfig
            {
                SenhaUsuario = "123456",
                SenhaProprietario = "masterAdmin@2026",
                PermitirImpressao = true,
                PermitirModificacao = false,
                PermitirCopiarConteudo = false
            }
        };
        var pathProtegida = Path.Combine(outputDir, "Exemplo_DANFSe_ProtegidaComSenha.pdf");
        OpenDANFSeNacional.GerarPDF(notaProtegida, pathProtegida, configProtegida);

        // 6. Exemplo com Texto Longo (Folha de Continuação)
        var notaLonga = CriarNotaExemplo();
        var sbServico = new StringBuilder();
        for (var i = 1; i <= 25; i++)
        {
            sbServico.AppendLine($"Item {i:D2}: Prestação de serviços especializados de consultoria técnica, arquitetura de software em nuvem, implantação de pipelines CI/CD e suporte contínuo sob demanda.");
        }
        notaLonga.Informacoes.Dps.Informacoes.Servico.Informacoes.Descricao = sbServico.ToString();

        var sbCompl = new StringBuilder();
        for (var i = 1; i <= 30; i++)
        {
            sbCompl.AppendLine($"Observação contratual {i:D2}: Documento emitido em conformidade com o Termo de Cooperação Técnica nº {i * 100}/2026. Pagamento via chave Pix bancária vinculada.");
        }
        notaLonga.Informacoes.Valores.OutrasInformacoes = sbCompl.ToString();

        var pathLonga = Path.Combine(outputDir, "Exemplo_DANFSe_TextoLongo_PaginaUnica.pdf");
        OpenDANFSeNacional.GerarPDF(notaLonga, pathLonga, configPadrao);

        await Assert.That(File.Exists(pathPadrao)).IsTrue();
        await Assert.That(File.Exists(pathRTC)).IsTrue();
        await Assert.That(File.Exists(pathHomologacao)).IsTrue();
        await Assert.That(File.Exists(pathCancelada)).IsTrue();
        await Assert.That(File.Exists(pathProtegida)).IsTrue();
        await Assert.That(File.Exists(pathLonga)).IsTrue();
    }

    [Test]
    public async Task GerarPDF_ComTextoLongoServico_MantemPaginaUnica()
    {
        var nota = CriarNotaExemplo();
        var sb = new StringBuilder();
        for (var i = 1; i <= 30; i++)
        {
            sb.AppendLine($"Linha {i}: Descrição detalhada do serviço prestado para o cliente com escopo estendido.");
        }
        nota.Informacoes.Dps.Informacoes.Servico.Informacoes.Descricao = sb.ToString();

        using var ms = new MemoryStream();
        OpenDANFSeNacional.GerarPDF(nota, ms);

        using var readMs = new MemoryStream(ms.ToArray());
        using var pdfDoc = PdfSharp.Pdf.IO.PdfReader.Open(readMs, PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import);

        await Assert.That(pdfDoc.PageCount).IsEqualTo(1);
    }

    [Test]
    public async Task GerarPDF_ComTextoLongoInformacoesComplementares_MantemPaginaUnica()
    {
        var nota = CriarNotaExemplo();
        var sb = new StringBuilder();
        for (var i = 1; i <= 80; i++)
        {
            sb.AppendLine($"Cláusula {i}: Observações adicionais do contrato, retenções municipais, federais e regras específicas do convênio firmado com detalhamento extenso.");
        }
        nota.Informacoes.Valores.OutrasInformacoes = sb.ToString();

        using var ms = new MemoryStream();
        OpenDANFSeNacional.GerarPDF(nota, ms);

        using var readMs = new MemoryStream(ms.ToArray());
        using var pdfDoc = PdfSharp.Pdf.IO.PdfReader.Open(readMs, PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import);

        await Assert.That(pdfDoc.PageCount).IsEqualTo(1);
    }

    [Test]
    public async Task GerarPDF_ComTotaisTributosSimplesNacional_GeraPdfValido()
    {
        var nota = CriarNotaExemplo();
        nota.Informacoes.Dps.Informacoes.Valores.Tributos.Total = new TotalTributos
        {
            PercetualSimples = 17.42m
        };

        var bytes = OpenDANFSeNacional.GerarPDF(nota);

        await Assert.That(bytes).IsNotNull();
        await Assert.That(bytes.Length).IsGreaterThan(1000);
        await Assert.That(Encoding.ASCII.GetString(bytes, 0, 4)).IsEqualTo("%PDF");
    }

    [Test]
    public async Task GerarPDF_ComTotaisTributosSegregadosPercentual_GeraPdfValido()
    {
        var nota = CriarNotaExemplo();
        nota.Informacoes.Dps.Informacoes.Valores.Tributos.Total = new TotalTributos
        {
            PorcentagemTotal = new PorcentagemTotalTributos
            {
                TotalFederal = 13.45m,
                TotalEstadual = 0m,
                TotalMunicipal = 3.97m
            }
        };

        var bytes = OpenDANFSeNacional.GerarPDF(nota);

        await Assert.That(bytes).IsNotNull();
        await Assert.That(bytes.Length).IsGreaterThan(1000);
        await Assert.That(Encoding.ASCII.GetString(bytes, 0, 4)).IsEqualTo("%PDF");
    }

    [Test]
    public async Task GerarPDF_ComTotaisTributosSegregadosValor_GeraPdfValido()
    {
        var nota = CriarNotaExemplo();
        nota.Informacoes.Dps.Informacoes.Valores.Tributos.Total = new TotalTributos
        {
            ValorTotal = new ValorTotalTributos
            {
                TotalFederal = 201.75m,
                TotalEstadual = 0m,
                TotalMunicipal = 59.55m
            }
        };

        var bytes = OpenDANFSeNacional.GerarPDF(nota);

        await Assert.That(bytes).IsNotNull();
        await Assert.That(bytes.Length).IsGreaterThan(1000);
        await Assert.That(Encoding.ASCII.GetString(bytes, 0, 4)).IsEqualTo("%PDF");
    }

    [Test]
    public async Task ObterTotaisAproximadosTributos_ComPercentualSimplesNacional_InformaAliquotaDoSimples()
    {
        var total = new TotalTributos { PercetualSimples = 17.42m };

        var texto = ObterTotaisAproximadosTributos(total);

        await Assert.That(texto).IsEqualTo("Totais Aproximados dos Tributos cfe. Lei nº 12.741/2012: Alíquota no Simples Nacional: 17,42 %");
    }

    [Test]
    public async Task ObterTotaisAproximadosTributos_ComPercentualSimplesComUmaCasa_FormataComDuasCasas()
    {
        var total = new TotalTributos { PercetualSimples = 6m };

        var texto = ObterTotaisAproximadosTributos(total);

        await Assert.That(texto).IsEqualTo("Totais Aproximados dos Tributos cfe. Lei nº 12.741/2012: Alíquota no Simples Nacional: 6,00 %");
    }

    [Test]
    public async Task ObterTotaisAproximadosTributos_ComPorcentagemSegregada_ExibeFederalEstadualMunicipal()
    {
        var total = new TotalTributos
        {
            PorcentagemTotal = new PorcentagemTotalTributos { TotalFederal = 13.45m, TotalEstadual = 0m, TotalMunicipal = 3.97m }
        };

        var texto = ObterTotaisAproximadosTributos(total);

        await Assert.That(texto).IsEqualTo("Totais Aproximados dos Tributos cfe. Lei nº 12.741/2012: Federais: 13,45 %; Estaduais: 0,00 %; Municipais: 3,97 %;");
    }

    [Test]
    public async Task ObterTotaisAproximadosTributos_ComValorSegregado_ExibeFederalEstadualMunicipalEmReais()
    {
        var total = new TotalTributos
        {
            ValorTotal = new ValorTotalTributos { TotalFederal = 201.75m, TotalEstadual = 0m, TotalMunicipal = 59.55m }
        };

        var texto = ObterTotaisAproximadosTributos(total);

        await Assert.That(texto).IsEqualTo("Totais Aproximados dos Tributos cfe. Lei nº 12.741/2012: Federais: R$ 201,75; Estaduais: R$ 0,00; Municipais: R$ 59,55;");
    }

    [Test]
    public async Task ObterTotaisAproximadosTributos_SemNenhumTotal_ExibeTracos()
    {
        var texto = ObterTotaisAproximadosTributos(null);

        await Assert.That(texto).IsEqualTo("Totais Aproximados dos Tributos cfe. Lei nº 12.741/2012: Federais: -; Estaduais: -; Municipais: -;");
    }

    [Test]
    public async Task ObterTotaisAproximadosTributos_ComValorESimplesNacional_PriorizaValorSegregado()
    {
        var total = new TotalTributos
        {
            ValorTotal = new ValorTotalTributos { TotalFederal = 10m, TotalEstadual = 0m, TotalMunicipal = 2m },
            PercetualSimples = 17.42m
        };

        var texto = ObterTotaisAproximadosTributos(total);

        await Assert.That(texto).IsEqualTo("Totais Aproximados dos Tributos cfe. Lei nº 12.741/2012: Federais: R$ 10,00; Estaduais: R$ 0,00; Municipais: R$ 2,00;");
    }

    /// <summary>
    /// Chama o helper privado de texto dos totais aproximados (Lei 12.741/2012) do layout do DANFSe.
    /// Acesso por reflexão porque o tipo do layout é interno e o projeto de teste não é um assembly amigo
    /// (a biblioteca é strong-named). A geração do PDF continua sendo validada pelos testes públicos acima.
    /// </summary>
    private static string ObterTotaisAproximadosTributos(TotalTributos? total)
    {
        var tipo = typeof(OpenDANFSeNacional).Assembly.GetType(
            "OpenAC.Net.NFSe.Nacional.DANFSe.PDFSharp.Layout.DANFSeNacionalReport", throwOnError: true)!;
        var metodo = tipo.GetMethod("ObterTotaisAproximadosTributos", BindingFlags.NonPublic | BindingFlags.Static)!;
        return (string)metodo.Invoke(null, new object?[] { total })!;
    }

    private static NotaFiscalServico CriarNotaExemplo()
    {
        var nota = new NotaFiscalServico
        {
            Informacoes = new InfNFSe
            {
                Id = "NFS35503082200000000000000000000000000000000000000001",
                NumeroNFSe = 12345,
                DhProcessamento = DateTimeOffset.Now,
                LocalEmissao = "São Paulo",
                LocalPrestacao = "São Paulo",
                LocalIncidencia = "São Paulo",
                AmbienteGerador = AmbienteGerador.Nacional,
                SituacaoNFSe = StatusNFSe.Gerada,
                DescricaoTributoNacional = "Análise e desenvolvimento de sistemas",
                Emitente = new EmitenteNFSe
                {
                    CNPJ = "12345678000195",
                    RazaoSocial = "EMPRESA DE SERVICOS LTDA",
                    InscricaoMunicipal = "123456",
                    Telefone = "11999998888",
                    Email = "contato@empresa.com.br",
                    Endereco = new EnderecoEmitente
                    {
                        Logradouro = "Avenida Paulista",
                        Numero = "1000",
                        Complemento = "Conjunto 101",
                        Bairro = "Bela Vista",
                        CodMunicipio = "3550308",
                        UF = "SP",
                        CEP = "01310100"
                    }
                },
                Dps = new Dps
                {
                    Informacoes = new InfDps
                    {
                        NumeroDps = "100",
                        Serie = "1",
                        DhEmissao = DateTimeOffset.Now,
                        Competencia = DateTime.Now,
                        Prestador = new PrestadorDps
                        {
                            Regime = new RegimeTributario
                            {
                                OptanteSimplesNacional = OptanteSimplesNacional.OptanteMEEPP
                            }
                        },
                        Tomador = new InfoPessoaNFSe
                        {
                            Nome = "TOMADOR DE EXEMPLO LTDA",
                            CNPJ = "98765432000109",
                            InscricaoMunicipal = "654321",
                            Telefone = "1133334444",
                            Email = "financeiro@tomador.com.br",
                            Endereco = new EnderecoNFSe
                            {
                                Logradouro = "Rua Augusta",
                                Numero = "500",
                                Bairro = "Consolação",
                                Municipio = new MunicipioNacional
                                {
                                    CodMunicipio = "3550308",
                                    CEP = "01305000"
                                }
                            }
                        },
                        Servico = new ServicoNFSe
                        {
                            Informacoes = new InformacoesServico
                            {
                                CodTributacaoNacional = "010101",
                                CodTributacaoMunicipio = "101",
                                CodNBS = "1.0101.10.00",
                                Descricao = "Serviços prestados de desenvolvimento e manutenção de software customizado."
                            },
                            InformacoesComplementares = new InformacoesComplementares
                            {
                                Informacoes = "Documento emitido por ME ou EPP optante pelo Simples Nacional."
                            }
                        },
                        Valores = new ValoresDps
                        {
                            ValoresServico = new ValoresServico
                            {
                                Valor = 1500.00m
                            },
                            ValoresDesconto = new ValoresDesconto
                            {
                                ValorIncodicional = 0m,
                                ValorCondicional = 0m
                            },
                            Tributos = new TributosNFSe
                            {
                                Municipal = new TributoMunicipal
                                {
                                    ISSQN = TributoISSQN.OperacaoTributavel,
                                    Aliquota = 5.00m
                                },
                                Federal = new TributoFederal
                                {
                                    ValorIRRF = 22.50m,
                                    ValorCP = 0m,
                                    ValorCSLL = 15.00m,
                                    PisCofins = new PisCofins
                                    {
                                        ValorPis = 9.75m,
                                        ValorCofins = 45.00m
                                    }
                                }
                            }
                        }
                    }
                },
                Valores = new ValoresNFSe
                {
                    ValorBc = 1500.00m,
                    Aliquota = 5.00m,
                    ValorISSQN = 75.00m,
                    TotalRetido = 92.25m,
                    ValorLiquido = 1407.75m
                }
            }
        };

        return nota;
    }
}
