using System.Text.RegularExpressions;
using System.Xml.Linq;
using OpenAC.Net.DFe.Core;
using OpenAC.Net.DFe.Core.Common;
using OpenAC.Net.DFe.Core.Extensions;
using OpenAC.Net.NFSe.Nacional.Common.Model;
using OpenAC.Net.NFSe.Nacional.Common.Types;

namespace OpenAC.Net.NFSe.Nacional.Test;

/// <summary>
/// Testes de conformidade com o schema v1.01 que rodam offline: não exigem <c>.env</c>,
/// certificado digital nem acesso aos webservices.
/// </summary>
/// <remarks>
/// <c>TCDPS</c> declara <c>ds:Signature</c> com <c>minOccurs="0"</c>, então uma DPS não assinada
/// valida contra <c>DPS_v1.01.xsd</c>. Isso permite cobrir a serialização sem depender de
/// infraestrutura externa.
/// </remarks>
public class TestSchemaV101
{
    /// <summary>CNPJ alfanumérico, formato admitido pelo TSCNPJ a partir do layout v1.01.</summary>
    private const string CnpjAlfanumericoPrestador = "12ABC678000199";

    private const string CnpjAlfanumericoTomador = "98XYZ432000188";

    private const string CodMunicipio = "3550308";

    /// <summary>Padrão <c>TSIdDPS</c> do <c>tiposSimples_v1.01.xsd</c>.</summary>
    private static readonly Regex RegexIdDps =
        new(@"^DPS[0-9]{7}(1[0-9]{14}|2[0-9A-Z]{14})[0-9]{20}$", RegexOptions.CultureInvariant);

    private static string CaminhoSchemaDps =>
        Path.Combine(AppContext.BaseDirectory, "Schemas", VersaoNFSe.Ve101.GetDFeValue(), "Homologacao", "DPS_v1.01.xsd");

    private static string CaminhoSchemaDpsProducao =>
        Path.Combine(AppContext.BaseDirectory, "Schemas", VersaoNFSe.Ve101.GetDFeValue(), "Producao", "DPS_v1.01.xsd");

    [Test]
    public async Task DpsComCnpjAlfanumerico_PreservaLetrasNoXml()
    {
        var dps = MontarDps();
        dps.GerarId();

        var xml = dps.GetXml();

        await Assert.That(xml).Contains($"<CNPJ>{CnpjAlfanumericoPrestador}</CNPJ>");
        await Assert.That(xml).Contains($"<CNPJ>{CnpjAlfanumericoTomador}</CNPJ>");
    }

    [Test]
    public async Task DpsComCnpjAlfanumerico_ValidaContraSchemaV101()
    {
        var dps = MontarDps();
        dps.GerarId();

        var xml = dps.GetXml();

        await Assert.That(File.Exists(CaminhoSchemaDps)).IsTrue();

        var valido = XmlSchemaValidation.ValidarXml(XmlSemAssinatura(xml), CaminhoSchemaDps, out var erros, out _);

        await Assert.That(valido).IsTrue().Because(string.Join(" | ", erros));
    }

    [Test]
    public async Task DocDedRed_UsaNomesDeElementoDoTCDocDedRed()
    {
        var dps = MontarDps();
        dps.Informacoes.TipoAmbiente = DFeTipoAmbiente.Producao;
        dps.Informacoes.DhEmissao = new DateTimeOffset(2026, 10, 1, 12, 0, 0, TimeSpan.FromHours(-3));
        // TCInfoDedRed é um xs:choice: pDR, vDR ou documentos - preencher apenas um.
        dps.Informacoes.Valores.ValoresDeducaoReducao = new ValoresDeducaoReducao
        {
            Documentos = new()
            {
                new DocumentoDeducaoReducao
                {
                    ChaveNFe = new string('1', 6) + CnpjAlfanumericoTomador + new string('2', 24),
                    TipoDeducaoReducao = TipoDeducaoReducao.Materiais,
                    DataEmissao = DateTime.Today,
                    ValorDedutivelRedutivel = 10,
                    ValorReducaoDeducao = 10
                }
            }
        };
        dps.GerarId();

        var xml = dps.GetXml();

        await Assert.That(xml).Contains("<chNFe>");
        await Assert.That(xml).Contains("<tpDedRed>");

        var valido = XmlSchemaValidation.ValidarXml(XmlSemAssinatura(xml), CaminhoSchemaDpsProducao, out var erros, out _);

        await Assert.That(valido).IsTrue().Because(string.Join(" | ", erros));
    }

    [Test]
    public async Task ExigSusp_SerializaNaOrdemDoTCTribMunicipalEValidaNoSchema()
    {
        // TSNumProcExigSuspensa: exatamente 30 dígitos.
        const string numeroProcesso = "012345678901234567890123456789";

        var dps = MontarDps();
        dps.Informacoes.Valores.Tributos.Municipal.ISSQN = TributoISSQN.Imunidade;
        dps.Informacoes.Valores.Tributos.Municipal.TipoImunidade = TipoImunidade.CF88Art150VIb;
        dps.Informacoes.Valores.Tributos.Municipal.Suspensao = new ExigibilidadeSuspensa
        {
            TipoSuspensao = TipoSuspensao.PorDecisaoJudicial,
            NumeroProcesso = numeroProcesso
        };
        dps.GerarId();

        var xml = dps.GetXml();

        await Assert.That(xml).Contains("<exigSusp>");
        await Assert.That(xml).Contains("<tpSusp>1</tpSusp>");
        await Assert.That(xml).Contains($"<nProcesso>{numeroProcesso}</nProcesso>");

        // Ordem dos filhos conforme TCTribMunicipal: tribISSQN, cPaisResult?, tpImunidade?, exigSusp?, BM?, tpRetISSQN, pAliq?
        var tribMun = XElement.Parse(xml).Descendants().Single(e => e.Name.LocalName == "tribMun");
        var ordem = string.Join(",", tribMun.Elements().Select(e => e.Name.LocalName));
        await Assert.That(ordem).IsEqualTo("tribISSQN,tpImunidade,exigSusp,tpRetISSQN");

        var valido = XmlSchemaValidation.ValidarXml(XmlSemAssinatura(xml), CaminhoSchemaDps, out var erros, out _);
        await Assert.That(valido).IsTrue().Because(string.Join(" | ", erros));

        var lida = Dps.ReadFromXml(XElement.Parse(xml));
        var suspensao = lida?.Informacoes.Valores.Tributos?.Municipal.Suspensao;
        await Assert.That(suspensao).IsNotNull();
        await Assert.That(suspensao!.TipoSuspensao).IsEqualTo(TipoSuspensao.PorDecisaoJudicial);
        await Assert.That(suspensao.NumeroProcesso).IsEqualTo(numeroProcesso);
    }

    [Test]
    public async Task ExigSusp_NProcessoCurto_CompletaComZerosAEsquerdaEValidaNoSchema()
    {
        var dps = MontarDps();
        dps.Informacoes.Valores.Tributos.Municipal.Suspensao = new ExigibilidadeSuspensa
        {
            TipoSuspensao = TipoSuspensao.PorProcessoAdministrativo,
            NumeroProcesso = "12345"
        };
        dps.GerarId();

        var xml = dps.GetXml();

        await Assert.That(xml).Contains("<tpSusp>2</tpSusp>");
        await Assert.That(xml).Contains($"<nProcesso>{new string('0', 25)}12345</nProcesso>");

        var documento = XElement.Parse(xml);
        documento.Descendants().Where(e => e.Name.LocalName == "Signature").Remove();
        var valido = XmlSchemaValidation.ValidarXml(documento.ToString(), CaminhoSchemaDps, out var erros, out _);
        await Assert.That(valido).IsTrue().Because(string.Join(" | ", erros));
    }

    [Test]
    public async Task CnpjComFormatacao_EhNormalizadoParaAlfanumerico()
    {
        var pessoa = new InfoPessoaNFSe { CNPJ = "12.ABC.678/0001-99" };

        await Assert.That(pessoa.CNPJ).IsEqualTo(CnpjAlfanumericoPrestador);
    }

    [Test]
    public async Task GerarId_ComCnpj_MontaIdTipo2Com45Posicoes()
    {
        var dps = MontarDps();
        dps.Informacoes.Serie = "13";
        dps.Informacoes.NumeroDps = "7";

        dps.GerarId();

        var id = dps.Informacoes.Id;

        await Assert.That(id.Length).IsEqualTo(45);
        await Assert.That(id.Substring(0, 3)).IsEqualTo("DPS");
        await Assert.That(id.Substring(3, 7)).IsEqualTo(CodMunicipio);
        await Assert.That(id.Substring(10, 1)).IsEqualTo("2");
        await Assert.That(id.Substring(11, 14)).IsEqualTo(CnpjAlfanumericoPrestador);
        await Assert.That(id.Substring(25, 5)).IsEqualTo("00013");
        await Assert.That(id.Substring(30, 15)).IsEqualTo("000000000000007");
        await Assert.That(RegexIdDps.IsMatch(id)).IsTrue();
    }

    [Test]
    public async Task GerarId_ComCpf_MontaIdTipo1Com45Posicoes()
    {
        var dps = MontarDps();
        dps.Informacoes.Prestador.CNPJ = null;
        dps.Informacoes.Prestador.CPF = "12345678909";
        dps.Informacoes.Serie = "1";
        dps.Informacoes.NumeroDps = "1";

        dps.GerarId();

        var id = dps.Informacoes.Id;

        await Assert.That(id.Length).IsEqualTo(45);
        await Assert.That(id.Substring(10, 1)).IsEqualTo("1");
        await Assert.That(id.Substring(11, 14)).IsEqualTo("00012345678909");
        await Assert.That(id.Substring(25, 5)).IsEqualTo("00001");
        await Assert.That(id.Substring(30, 15)).IsEqualTo("000000000000001");
        await Assert.That(RegexIdDps.IsMatch(id)).IsTrue();
    }

    [Test]
    public async Task GerarId_ComIdJaInformado_NaoSobrescreve()
    {
        var dps = MontarDps();
        dps.Informacoes.Id = "DPS35503082" + CnpjAlfanumericoPrestador + "0001300000000000007";

        var original = dps.Informacoes.Id;
        dps.GerarId();

        await Assert.That(dps.Informacoes.Id).IsEqualTo(original);
    }

    [Test]
    public async Task DocAjusteBC_UsaNomesDeElementoDoTCDocAjusteBC_EValidaNoSchemaHomologacao()
    {
        var dps = MontarDps();
        dps.Informacoes.Valores.ValoresAjusteBC = new ValoresAjusteBC
        {
            Documentos = new()
            {
                new DocumentoAjusteBC
                {
                    TipoAjusteBC = RTCTpAjusteBC.ProfissionalParceiro,
                    ValorTotalDocumento = 150.00m,
                    ValorAjusteAplicado = 100.00m,
                    DataEmissaoDocumento = DateTime.Today,
                    DocumentoFeNacional = new RTCListaDocDFe
                    {
                        TipoChaveDFe = RTCTipoChaveDFe.NFe,
                        ChaveDFe = new string('1', 6) + CnpjAlfanumericoTomador + new string('2', 24)
                    }
                }
            }
        };
        dps.GerarId();

        var xml = dps.GetXml();

        await Assert.That(xml).Contains("<vAjusteBC>");
        await Assert.That(xml).Contains("<docAjusteBC>");
        await Assert.That(xml).Contains("<tpAjusteBC>9</tpAjusteBC>");
        await Assert.That(xml).Contains("<vTotDoc>150.00</vTotDoc>");
        await Assert.That(xml).Contains("<vAjusteAplic>100.00</vAjusteAplic>");

        var valido = XmlSchemaValidation.ValidarXml(XmlSemAssinatura(xml), CaminhoSchemaDps, out var erros, out _);
        await Assert.That(valido).IsTrue().Because(string.Join(" | ", erros));

        var lida = Dps.ReadFromXml(XElement.Parse(xml));
        var doc = lida?.Informacoes.Valores.ValoresAjusteBC?.Documentos?.SingleOrDefault();
        await Assert.That(doc).IsNotNull();
        await Assert.That(doc!.TipoAjusteBC).IsEqualTo(RTCTpAjusteBC.ProfissionalParceiro);
        await Assert.That(doc.ValorTotalDocumento).IsEqualTo(150.00m);
        await Assert.That(doc.ValorAjusteAplicado).IsEqualTo(100.00m);
    }

    [Test]
    public async Task DpsProducao_AntesEAPartirDe07Dez2026_AlternaLayoutAutomaticamente()
    {
        // 1. Produção antes de 07/12/2026 -> Layout Produção (xDescServ antes de cNBS, sem finNFSe em infDPS, gIBSCBS em trib)
        var dpsAntes = MontarDps();
        dpsAntes.Informacoes.TipoAmbiente = DFeTipoAmbiente.Producao;
        dpsAntes.Informacoes.DhEmissao = new DateTimeOffset(2026, 12, 6, 10, 0, 0, TimeSpan.FromHours(-3));
        dpsAntes.Informacoes.Servico.Informacoes.CodNBS = "101010000";
        dpsAntes.Informacoes.Servico.Informacoes.CodInterno = "INT01";
        dpsAntes.Informacoes.IBSCBS = new RTCInfoIBSCBS
        {
            FinalidadeNFSe = RTCFinNFSe.Regular,
            IndicadorUsoFinal = RTCIndFinal.Nao,
            CodigoIndicadorOperacao = "100301",
            IndicadorDestinatario = RTCIndDest.ProprioTomador,
            Valores = new RTCInfoValoresIBSCBS
            {
                Tributos = new RTCInfoTributosIBSCBS
                {
                    CodigoSituacaoTributaria = "001",
                    CodigoClassificacaoTributaria = "000001"
                }
            }
        };
        dpsAntes.GerarId();

        var xmlAntes = dpsAntes.GetXml();
        var cServAntes = XElement.Parse(xmlAntes).Descendants().Single(e => e.Name.LocalName == "cServ");
        var ordemAntes = string.Join(",", cServAntes.Elements().Select(e => e.Name.LocalName));
        await Assert.That(ordemAntes).IsEqualTo("cTribNac,cTribMun,xDescServ,cNBS,cIntContrib");
        await Assert.That(xmlAntes).Contains("<gIBSCBS>");

        var validoProducao = XmlSchemaValidation.ValidarXml(XmlSemAssinatura(xmlAntes), CaminhoSchemaDpsProducao, out var errosProd, out _);
        await Assert.That(validoProducao).IsTrue().Because(string.Join(" | ", errosProd));

        // 2. Produção a partir de 07/12/2026 -> Layout unificado com Homologação (xDescServ no fim de cServ, finNFSe em infDPS, CST/cClassTrib direto em trib)
        var dpsDepois = MontarDps();
        dpsDepois.Informacoes.TipoAmbiente = DFeTipoAmbiente.Producao;
        dpsDepois.Informacoes.DhEmissao = new DateTimeOffset(2026, 12, 7, 0, 0, 0, TimeSpan.FromHours(-3));
        dpsDepois.Informacoes.Servico.Informacoes.CodNBS = "101010000";
        dpsDepois.Informacoes.Servico.Informacoes.CodInterno = "INT01";
        dpsDepois.Informacoes.IBSCBS = new RTCInfoIBSCBS
        {
            FinalidadeNFSe = RTCFinNFSe.Regular,
            IndicadorUsoFinal = RTCIndFinal.Nao,
            CodigoIndicadorOperacao = "100301",
            IndicadorDestinatario = RTCIndDest.ProprioTomador,
            Valores = new RTCInfoValoresIBSCBS
            {
                Tributos = new RTCInfoTributosIBSCBS
                {
                    CodigoSituacaoTributaria = "001",
                    CodigoClassificacaoTributaria = "000001"
                }
            }
        };
        dpsDepois.GerarId();

        var xmlDepois = dpsDepois.GetXml();
        var cServDepois = XElement.Parse(xmlDepois).Descendants().Single(e => e.Name.LocalName == "cServ");
        var ordemDepois = string.Join(",", cServDepois.Elements().Select(e => e.Name.LocalName));
        await Assert.That(ordemDepois).IsEqualTo("cTribNac,cTribMun,cNBS,cIntContrib,xDescServ");
        await Assert.That(xmlDepois).DoesNotContain("<gIBSCBS>");

        var validoHomolog = XmlSchemaValidation.ValidarXml(XmlSemAssinatura(xmlDepois), CaminhoSchemaDps, out var errosHomolog, out _);
        await Assert.That(validoHomolog).IsTrue().Because(string.Join(" | ", errosHomolog));
    }

    [Test]
    public async Task IBSCBS_ComLocacaoImovel_UnidadesImobiliarias_EBensMoveis_ValidaNoSchemaHomologacao()
    {
        var dps = MontarDps();
        dps.Informacoes.IBSCBS = new RTCInfoIBSCBS
        {
            IndicadorUsoFinal = RTCIndFinal.Nao,
            CodigoIndicadorOperacao = "020101",
            IndicadorDestinatario = RTCIndDest.ProprioTomador,
            Imovel = new RTCInfoImovel
            {
                CodigoMunicipio = CodMunicipio,
                Locacao = new RTCLocacaoImovel
                {
                    PercentualCopropriedade = 100.00m,
                    ValorTotalOperacao = 2000.00m,
                    DataVencimentoOriginal = new DateTime(2026, 11, 10)
                },
                UnidadesImobiliarias = new()
                {
                    new RTCUnidadesImobiliarias
                    {
                        InscricaoImobiliariaFiscal = "INSC001",
                        Endereco = new EnderecoImovel
                        {
                            CEP = "01310100",
                            Logradouro = "Avenida Paulista",
                            Numero = "1000",
                            Bairro = "Bela Vista"
                        },
                        AjustesBCLocImoveis = new()
                        {
                            new RTCValoresBCImoveis
                            {
                                TipoAjusteBCLocImoveis = AjusteBCLocImoveis.TributosInclusosAluguel,
                                ValorAjusteBCLocImoveis = 50.00m
                            }
                        }
                    }
                }
            },
            BensMoveis = new()
            {
                new RTCInfoBensMoveis
                {
                    CodigoNCMBemMovel = "84713012",
                    DescricaoNCMBemMovel = "Notebook corporativo",
                    QuantidadeNCMBemMovel = 2
                }
            },
            Valores = new RTCInfoValoresIBSCBS
            {
                Tributos = new RTCInfoTributosIBSCBS
                {
                    CodigoSituacaoTributaria = "001",
                    CodigoClassificacaoTributaria = "000001"
                }
            }
        };
        dps.GerarId();

        var xml = dps.GetXml();

        var valido = XmlSchemaValidation.ValidarXml(XmlSemAssinatura(xml), CaminhoSchemaDps, out var erros, out _);
        await Assert.That(valido).IsTrue().Because(string.Join(" | ", erros));

        var lida = Dps.ReadFromXml(XElement.Parse(xml));
        var imovel = lida?.Informacoes.IBSCBS?.Imovel;
        await Assert.That(imovel).IsNotNull();
        await Assert.That(imovel!.CodigoMunicipio).IsEqualTo(CodMunicipio);
        await Assert.That(imovel.Locacao).IsNotNull();
        await Assert.That(imovel.Locacao!.PercentualCopropriedade).IsEqualTo(100.00m);
        await Assert.That(imovel.UnidadesImobiliarias).IsNotNull();
        await Assert.That(imovel.UnidadesImobiliarias!.Count).IsEqualTo(1);
        await Assert.That(imovel.UnidadesImobiliarias[0].InscricaoImobiliariaFiscal).IsEqualTo("INSC001");
        await Assert.That(imovel.UnidadesImobiliarias[0].AjustesBCLocImoveis!.Count).IsEqualTo(1);
        await Assert.That(lida!.Informacoes.IBSCBS!.BensMoveis!.Count).IsEqualTo(1);
        await Assert.That(lida.Informacoes.IBSCBS.BensMoveis[0].CodigoNCMBemMovel).IsEqualTo("84713012");
    }

    [Test]
    public async Task OperacaoCondominial_SerializaNaOrdemEValidaNoSchemaHomologacao()
    {
        var dps = MontarDpsCondominial();
        dps.Informacoes.IBSCBS!.Condominios = new RTCInfoCondominios
        {
            DataVencimentoOriginal = new DateTime(2026, 12, 10),
            Cobrancas = new()
            {
                new RTCCobrancaCondominio
                {
                    TipoCobranca = RTCTpCobranca.CondominioOrdinario,
                    ValorCobranca = 100.25m,
                    Detalhamentos = new()
                    {
                        new RTCDetalhamentoCobrancaCondominio
                        {
                            TipoDetalhamento = RTCTpDetCobranca.CondominioComumFixo,
                            ValorDetalhamento = 100.25m
                        }
                    }
                },
                new RTCCobrancaCondominio
                {
                    TipoCobranca = RTCTpCobranca.OutraCobranca,
                    DescricaoTipoCobranca = "Rateio extraordinário",
                    ValorCobranca = 25.75m,
                    Detalhamentos = new()
                    {
                        new RTCDetalhamentoCobrancaCondominio
                        {
                            TipoDetalhamento = RTCTpDetCobranca.Outro,
                            DescricaoTipoDetalhamento = "Reparo na área comum",
                            ValorDetalhamento = 25.75m
                        }
                    }
                }
            },
            Descontos = new()
            {
                new RTCDescontoCondominio
                {
                    TipoDesconto = RTCTpDesconto.Incondicionado,
                    ValorDesconto = 10.50m,
                    DescricaoTipoDesconto = "Desconto no rateio"
                }
            }
        };

        var xml = XmlSemAssinatura(dps.GetXml());
        var valido = XmlSchemaValidation.ValidarXml(xml, CaminhoSchemaDps, out var erros, out _);
        await Assert.That(valido).IsTrue().Because(string.Join(" | ", erros));

        var documento = XElement.Parse(xml);
        var grupo = documento.Descendants(documento.Name.Namespace + "condominios").Single();
        await Assert.That(XNode.DeepEquals(grupo, XmlCondominios(documento.Name.Namespace))).IsTrue();

        dps.Informacoes.TipoAmbiente = DFeTipoAmbiente.Producao;
        await Assert.That(dps.GetXml()).DoesNotContain("<condominios>");
    }

    [Test]
    public async Task OperacaoCondominial_LeCobrancasDetalhamentosEDescontosDoXml()
    {
        var documento = XElement.Parse(MontarDpsCondominial().GetXml());
        var ns = documento.Name.Namespace;
        documento.Descendants(ns + "IBSCBS").Single().Element(ns + "valores")!
            .AddBeforeSelf(XmlCondominios(ns));

        var grupo = Dps.Load(documento.ToString()).Informacoes.IBSCBS?.Condominios;
        await Assert.That(grupo).IsNotNull();
        await Assert.That(grupo!.DataVencimentoOriginal).IsEqualTo(new DateTime(2026, 12, 10));
        await Assert.That(grupo.Cobrancas.Count).IsEqualTo(2);

        var ordinaria = grupo.Cobrancas[0];
        await Assert.That(ordinaria.TipoCobranca).IsEqualTo(RTCTpCobranca.CondominioOrdinario);
        await Assert.That(ordinaria.ValorCobranca).IsEqualTo(100.25m);
        await Assert.That(ordinaria.Detalhamentos.Single().TipoDetalhamento).IsEqualTo(RTCTpDetCobranca.CondominioComumFixo);
        await Assert.That(ordinaria.Detalhamentos.Single().ValorDetalhamento).IsEqualTo(100.25m);

        var outra = grupo.Cobrancas[1];
        await Assert.That(outra.TipoCobranca).IsEqualTo(RTCTpCobranca.OutraCobranca);
        await Assert.That(outra.DescricaoTipoCobranca).IsEqualTo("Rateio extraordinário");
        await Assert.That(outra.ValorCobranca).IsEqualTo(25.75m);
        var detalhe = outra.Detalhamentos.Single();
        await Assert.That(detalhe.TipoDetalhamento).IsEqualTo(RTCTpDetCobranca.Outro);
        await Assert.That(detalhe.DescricaoTipoDetalhamento).IsEqualTo("Reparo na área comum");
        await Assert.That(detalhe.ValorDetalhamento).IsEqualTo(25.75m);

        var desconto = grupo.Descontos.Single();
        await Assert.That(desconto.TipoDesconto).IsEqualTo(RTCTpDesconto.Incondicionado);
        await Assert.That(desconto.ValorDesconto).IsEqualTo(10.50m);
        await Assert.That(desconto.DescricaoTipoDesconto).IsEqualTo("Desconto no rateio");
    }

    private static XElement XmlCondominios(XNamespace ns) => XElement.Parse($"""
        <grupo xmlns="{ns}">
          <condominios>
            <dVencOrig>2026-12-10</dVencOrig>
            <gCobranca>
              <tpCobranca>01</tpCobranca>
              <vCobranca>100.25</vCobranca>
              <gDetCobranca>
                <tpDetCobranca>003</tpDetCobranca>
                <vDetCobranca>100.25</vDetCobranca>
              </gDetCobranca>
            </gCobranca>
            <gCobranca>
              <tpCobranca>99</tpCobranca>
              <xTpCobranca>Rateio extraordinário</xTpCobranca>
              <vCobranca>25.75</vCobranca>
              <gDetCobranca>
                <tpDetCobranca>999</tpDetCobranca>
                <xTpDetCobranca>Reparo na área comum</xTpDetCobranca>
                <vDetCobranca>25.75</vDetCobranca>
              </gDetCobranca>
            </gCobranca>
            <gDesconto>
              <tpDesconto>1</tpDesconto>
              <vDesconto>10.50</vDesconto>
              <xTpDesconto>Desconto no rateio</xTpDesconto>
            </gDesconto>
          </condominios>
        </grupo>
        """).Element(ns + "condominios")!;

    private static Dps MontarDpsCondominial()
    {
        var dps = MontarDps();
        dps.Informacoes.Servico.Informacoes.CodTributacaoNacional = "990501";
        dps.Informacoes.Servico.Informacoes.Descricao = "Rateio condominial";
        dps.Informacoes.Valores.ValoresServico.Valor = 126.00m;
        dps.Informacoes.Valores.ValoresDesconto = new ValoresDesconto { ValorIncodicional = 10.50m };
        dps.Informacoes.Valores.Tributos.Municipal.ISSQN = TributoISSQN.NaoIncidencia;
        dps.Informacoes.IBSCBS = new RTCInfoIBSCBS
        {
            IndicadorDestinatario = RTCIndDest.ProprioTomador,
            Valores = new RTCInfoValoresIBSCBS
            {
                Tributos = new RTCInfoTributosIBSCBS
                {
                    CodigoSituacaoTributaria = "001",
                    CodigoClassificacaoTributaria = "000001"
                }
            }
        };
        dps.GerarId();
        return dps;
    }

    [Test]
    public async Task Release2_DpsSemIBSCBS_ValidaComIndDestNaRaiz()
    {
        var dps = MontarDps();
        dps.Informacoes.DhEmissao = new DateTimeOffset(2026, 11, 24, 0, 0, 0, TimeSpan.FromHours(-3));
        dps.GerarId();

        var xml = XmlSemAssinatura(dps.GetXml());
        var informacoes = XElement.Parse(xml).Elements().Single();
        var campos = informacoes.Elements().Select(c => c.Name.LocalName).ToArray();
        await Assert.That(campos[Array.IndexOf(campos, "toma") + 1]).IsEqualTo("indDest");
        await Assert.That(xml).Contains("<indDest>0</indDest>");
        var valido = XmlSchemaValidation.ValidarXml(xml, CaminhoSchemaDps, out var erros, out _);
        await Assert.That(valido).IsTrue().Because(string.Join(" | ", erros));
    }

    [Test]
    public async Task Release2_ImportacaoDoTomador_ValidaELeComercioExterior()
    {
        var dps = MontarDps();
        var inf = dps.Informacoes;
        inf.DhEmissao = new DateTimeOffset(2026, 11, 24, 12, 0, 0, TimeSpan.FromHours(-3));
        inf.TipoEmitente = EmitenteDps.Tomador;
        inf.MotivoEmissao = MotivoEmissaoTomadoIntermediario.ImportacaoServico;
        inf.Prestador.CNPJ = null;
        inf.Prestador.Nif = "FORNECEDOR01";
        inf.Servico.ServicoExterior = new ServicoExterior
        {
            Modo = ModoPrestacao.ConsumoBrasilExterior,
            Vinculo = VinculoPrestador.Desconhecido,
            CodMoeda = 8,
            ValorServico = 10m,
            NumeroDeclaracaoImportacao = "123",
            NumeroDuimp = "26BR00012345678",
            NumeroFatura = "0012",
            ValorFatura = 100m,
            NumeroContratoCambio = "0123"
        };
        inf.Valores.ValoresAjusteBC = new ValoresAjusteBC
        {
            ValorAjusteBCIBSCBSComercioExterior = -0.25m
        };
        dps.GerarId();
        var xml = XmlSemAssinatura(dps.GetXml());

        await Assert.That(inf.Id.Substring(11, 14)).IsEqualTo(CnpjAlfanumericoTomador);
        await Assert.That(xml).Contains("<cMotivoEmisTI>1</cMotivoEmisTI>");
        await Assert.That(xml).Contains("<mdPrestacao>5</mdPrestacao>");
        await Assert.That(xml).Contains("<vincPrest>9</vincPrest>");
        await Assert.That(xml).Contains("<tpMoeda>008</tpMoeda>");
        await Assert.That(xml).DoesNotContain("<vServMoeda>");
        await Assert.That(xml).DoesNotContain("<nDI>");
        var valido = XmlSchemaValidation.ValidarXml(xml, CaminhoSchemaDps, out var erros, out _);
        await Assert.That(valido).IsTrue().Because(string.Join(" | ", erros));

        var recarregada = Dps.Load(xml).Informacoes;
        await Assert.That(recarregada.Servico.ServicoExterior!.CodMoeda).IsEqualTo(8);
        await Assert.That(recarregada.Servico.ServicoExterior.Vinculo).IsEqualTo(VinculoPrestador.Desconhecido);
        await Assert.That(recarregada.Servico.ServicoExterior!.NumeroDuimp).IsEqualTo("26BR00012345678");
        await Assert.That(recarregada.Servico.ServicoExterior.NumeroFatura).IsEqualTo("0012");
        await Assert.That(recarregada.Valores.ValoresAjusteBC!.ValorAjusteBCIBSCBSComercioExterior).IsEqualTo(-0.25m);
    }

    [Test]
    [Arguments(DFeTipoAmbiente.Homologacao)]
    [Arguments(DFeTipoAmbiente.Producao)]
    public async Task Release4_SimplesNacional_SerializaELeCamposOpcionais(DFeTipoAmbiente ambiente)
    {
        var dps = MontarDps();
        var inf = dps.Informacoes;
        inf.TipoAmbiente = ambiente;
        inf.DhEmissao = new DateTimeOffset(2026, 12, 24, 12, 0, 0, TimeSpan.FromHours(-3));
        inf.Prestador.Regime.OptanteSimplesNacional = OptanteSimplesNacional.OptantePendente;
        inf.Prestador.Regime.RegimeApuracaoIBSCBSSN = 2;
        inf.Servico.Informacoes.CodigoAtividadeSimples = "07";
        dps.GerarId();

        var xml = dps.GetXml();
        var infXml = XDocument.Parse(xml).Root!.Elements().Single(x => x.Name.LocalName == "infDPS");
        var ns = infXml.Name.Namespace;
        var regime = infXml.Element(ns + "prest")!.Element(ns + "regTrib")!;
        await Assert.That(regime.Element(ns + "opSimpNac")!.Value).IsEqualTo("4");
        await Assert.That(regime.Element(ns + "regApIBSCBSSN")!.Value).IsEqualTo("2");
        var servico = infXml.Element(ns + "serv")!.Element(ns + "cServ")!;
        await Assert.That(servico.Element(ns + "cAtvSN")!.Value).IsEqualTo("07");
        await Assert.That(servico.Elements(ns + "xDescServ").Count()).IsEqualTo(1);
        var lida = Dps.Load(xml).Informacoes;
        await Assert.That(lida.Prestador.Regime.OptanteSimplesNacional).IsEqualTo(OptanteSimplesNacional.OptantePendente);
        await Assert.That(lida.Prestador.Regime.RegimeApuracaoIBSCBSSN).IsEqualTo(2);
        await Assert.That(lida.Servico.Informacoes.CodigoAtividadeSimples).IsEqualTo("07");
    }

    [Test]
    public async Task Release4_PreservaDpsAnteriorERecusaCamposNovosForaDaVigencia()
    {
        var dps = MontarDps();
        dps.Informacoes.DhEmissao = new DateTimeOffset(2026, 12, 23, 12, 0, 0, TimeSpan.FromHours(-3));
        dps.GerarId();
        var xml = XmlSemAssinatura(dps.GetXml());
        var valido = XmlSchemaValidation.ValidarXml(xml, CaminhoSchemaDps, out var erros, out _);
        await Assert.That(valido).IsTrue().Because(string.Join(" | ", erros));
        await Assert.That(xml).DoesNotContain("<regApIBSCBSSN>");
        await Assert.That(xml).DoesNotContain("<cAtvSN>");
        dps.Informacoes.Servico.Informacoes.CodigoAtividadeSimples = "10";
        await Assert.That(() => dps.GetXml()).Throws<InvalidOperationException>();
    }

    [Test]
    public async Task Release2_GerarId_UsaCpfDoIntermediario()
    {
        var dps = MontarDps();
        dps.Informacoes.TipoEmitente = EmitenteDps.Intermediário;
        dps.Informacoes.Intermediario = new InfoPessoaNFSe { CPF = "12345678909" };
        dps.GerarId();

        await Assert.That(dps.Informacoes.Id.Substring(10, 15)).IsEqualTo("100012345678909");
    }

    [Test]
    public async Task Release2_Evento_EscreveMunicipioEValidaContraXsd()
    {
        var dps = MontarDps();
        dps.Informacoes.DhEmissao = new DateTimeOffset(2026, 11, 24, 12, 0, 0, TimeSpan.FromHours(-3));
        dps.Informacoes.Servico.Informacoes.CodTributacaoNacional = "171001";
        dps.Informacoes.Servico.Evento = new EventoServicoNFSe
        {
            Descricao = "Evento de teste",
            CodigoMunicipio = "3304557",
            IdEvento = "EVENTO001",
            DataInicio = new DateTime(2026, 11, 24),
            DataFim = new DateTime(2026, 11, 25)
        };
        dps.GerarId();
        var xml = XmlSemAssinatura(dps.GetXml());

        var valido = XmlSchemaValidation.ValidarXml(xml, CaminhoSchemaDps, out var erros, out _);
        await Assert.That(valido).IsTrue().Because(string.Join(" | ", erros));
        await Assert.That(Dps.Load(xml).Informacoes.Servico.Evento!.CodigoMunicipio).IsEqualTo("3304557");
    }

    /// <summary>
    /// Monta uma DPS v1.01 mínima e completa o suficiente para passar no schema.
    /// </summary>
    private static string XmlSemAssinatura(string xml)
    {
        // As amostras são não assinadas. TCDPS permite omitir ds:Signature, mas não uma assinatura vazia.
        var documento = XElement.Parse(xml);
        documento.Elements(XName.Get("Signature", "http://www.w3.org/2000/09/xmldsig#")).Remove();
        return documento.ToString();
    }

    private static Dps MontarDps() => new()
    {
        Versao = VersaoNFSe.Ve101,
        Informacoes = new InfDps
        {
            TipoAmbiente = DFeTipoAmbiente.Homologacao,
            DhEmissao = new DateTimeOffset(2026, 11, 23, 12, 0, 0, TimeSpan.FromHours(-3)),
            LocalidadeEmitente = CodMunicipio,
            Serie = "13",
            NumeroDps = "7",
            Competencia = new DateTime(2026, 11, 23),
            TipoEmitente = EmitenteDps.Prestador,
            Prestador = new PrestadorDps
            {
                CNPJ = CnpjAlfanumericoPrestador,
                Email = "prestador@teste.com",
                Regime = new RegimeTributario
                {
                    OptanteSimplesNacional = OptanteSimplesNacional.NaoOptante,
                    RegimeEspecial = RegimeEspecial.Nenhum
                }
            },
            Tomador = new InfoPessoaNFSe
            {
                CNPJ = CnpjAlfanumericoTomador,
                Nome = "Tomador de Teste Ltda",
                Endereco = new EnderecoNFSe
                {
                    Logradouro = "Avenida Paulista",
                    Numero = "1000",
                    Bairro = "Bela Vista",
                    Municipio = new MunicipioNacional
                    {
                        CEP = "01310100",
                        CodMunicipio = CodMunicipio
                    }
                }
            },
            Servico = new ServicoNFSe
            {
                Localidade = new LocalidadeNFSe
                {
                    CodMunicipioPrestacao = CodMunicipio
                },
                Informacoes = new InformacoesServico
                {
                    CodTributacaoNacional = "010101",
                    CodTributacaoMunicipio = "002",
                    Descricao = "Servico de desenvolvimento de software"
                }
            },
            Valores = new ValoresDps
            {
                ValoresServico = new ValoresServico { Valor = 100 },
                Tributos = new TributosNFSe
                {
                    Municipal = new TributoMunicipal
                    {
                        ISSQN = TributoISSQN.OperacaoTributavel,
                        TipoRetencaoISSQN = TipoRetencaoISSQN.NaoRetido
                    },
                    Total = new TotalTributos
                    {
                        PorcentagemTotal = new PorcentagemTotalTributos
                        {
                            TotalEstadual = 0,
                            TotalFederal = 0,
                            TotalMunicipal = 0
                        }
                    }
                }
            },
            IBSCBS = null
        }
    };
}
