// <copyright file="RTCTpDetCobranca.cs" company="OpenAC .Net">
//       The MIT License (MIT)
//  Copyright (c) 2014-2026 Grupo OpenAC.Net
// </copyright>
// ***********************************************************************

using OpenAC.Net.DFe.Core.Attributes;

namespace OpenAC.Net.NFSe.Nacional.Common.Types;

/// <summary>Tipo de detalhamento da cobrança condominial (TSRTCTpDetCobranca).</summary>
public enum RTCTpDetCobranca
{
    /// <summary>Condomínio comum CRD.</summary>
    [DFeEnum("001")]
    CondominioComumCRD = 1,

    /// <summary>Condomínio comum por metro quadrado.</summary>
    [DFeEnum("002")]
    CondominioComumM2 = 2,

    /// <summary>Condomínio comum fixo.</summary>
    [DFeEnum("003")]
    CondominioComumFixo = 3,

    /// <summary>Condomínio comum por fração.</summary>
    [DFeEnum("004")]
    CondominioComumFracao = 4,

    /// <summary>Condomínio comum percentual.</summary>
    [DFeEnum("005")]
    CondominioComumPercentual = 5,

    /// <summary>Condomínio CMM.</summary>
    [DFeEnum("006")]
    CondominioCMM = 6,

    /// <summary>Energia elétrica.</summary>
    [DFeEnum("007")]
    EnergiaEletrica = 7,

    /// <summary>Água.</summary>
    [DFeEnum("008")]
    Agua = 8,

    /// <summary>Ar condicionado.</summary>
    [DFeEnum("009")]
    ArCondicionado = 9,

    /// <summary>Telefone.</summary>
    [DFeEnum("010")]
    Telefone = 10,

    /// <summary>Internet.</summary>
    [DFeEnum("011")]
    Internet = 11,

    /// <summary>Controle de pragas.</summary>
    [DFeEnum("012")]
    ControlePragas = 12,

    /// <summary>Exaustão.</summary>
    [DFeEnum("013")]
    Exaustao = 13,

    /// <summary>Gás.</summary>
    [DFeEnum("014")]
    Gas = 14,

    /// <summary>IPTU.</summary>
    [DFeEnum("015")]
    IPTU = 15,

    /// <summary>Taxa de área.</summary>
    [DFeEnum("016")]
    TaxaArea = 16,

    /// <summary>Manutenção.</summary>
    [DFeEnum("017")]
    Manutencao = 17,

    /// <summary>Multa.</summary>
    [DFeEnum("018")]
    Multa = 18,

    /// <summary>Seguro.</summary>
    [DFeEnum("019")]
    Seguro = 19,

    /// <summary>Taxa de bombeiro.</summary>
    [DFeEnum("020")]
    TaxaBombeiro = 20,

    /// <summary>Taxa de administração.</summary>
    [DFeEnum("021")]
    TaxaAdministracao = 21,

    /// <summary>Taxa de foro.</summary>
    [DFeEnum("022")]
    TaxaForo = 22,

    /// <summary>Limpeza.</summary>
    [DFeEnum("023")]
    Limpeza = 23,

    /// <summary>Taxa de lixo.</summary>
    [DFeEnum("024")]
    TaxaLixo = 24,

    /// <summary>Tapume.</summary>
    [DFeEnum("025")]
    Tapume = 25,

    /// <summary>Instalação de alarme.</summary>
    [DFeEnum("026")]
    InstalacaoAlarme = 26,

    /// <summary>Segurança.</summary>
    [DFeEnum("027")]
    Seguranca = 27,

    /// <summary>Fundo de promoção e propaganda.</summary>
    [DFeEnum("028")]
    FundoPromocaoPropaganda = 28,

    /// <summary>Análise de projeto.</summary>
    [DFeEnum("029")]
    AnaliseProjeto = 29,

    /// <summary>Fundo de reserva.</summary>
    [DFeEnum("030")]
    FundoReserva = 30,

    /// <summary>Laudos e vistorias.</summary>
    [DFeEnum("031")]
    LaudosVistorias = 31,

    /// <summary>Detecção de fumaça.</summary>
    [DFeEnum("032")]
    DeteccaoFumaca = 32,

    /// <summary>Reanálise de projeto.</summary>
    [DFeEnum("033")]
    ReanaliseProjeto = 33,

    /// <summary>Taxa extra.</summary>
    [DFeEnum("034")]
    TaxaExtra = 34,

    /// <summary>Área vaga.</summary>
    [DFeEnum("035")]
    AreaVaga = 35,

    /// <summary>Condomínio irrecuperável.</summary>
    [DFeEnum("036")]
    CondominioIrrecuperavel = 36,

    /// <summary>Outro detalhamento.</summary>
    [DFeEnum("999")]
    Outro = 999
}
