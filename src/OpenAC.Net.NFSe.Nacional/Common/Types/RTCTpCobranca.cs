// <copyright file="RTCTpCobranca.cs" company="OpenAC .Net">
//       The MIT License (MIT)
//  Copyright (c) 2014-2026 Grupo OpenAC.Net
// </copyright>
// ***********************************************************************

using OpenAC.Net.DFe.Core.Attributes;

namespace OpenAC.Net.NFSe.Nacional.Common.Types;

/// <summary>Tipo da cobrança condominial (TSRTCTpCobranca).</summary>
public enum RTCTpCobranca
{
    /// <summary>Condomínio ordinário.</summary>
    [DFeEnum("01")]
    CondominioOrdinario = 1,

    /// <summary>Condomínio privativo.</summary>
    [DFeEnum("02")]
    CondominioPrivativo = 2,

    /// <summary>Fundo de promoção e propaganda.</summary>
    [DFeEnum("03")]
    FundoPromocaoPropaganda = 3,

    /// <summary>Impostos e taxas.</summary>
    [DFeEnum("04")]
    ImpostosTaxas = 4,

    /// <summary>Fundo de reserva.</summary>
    [DFeEnum("05")]
    FundoReserva = 5,

    /// <summary>Outra cobrança.</summary>
    [DFeEnum("99")]
    OutraCobranca = 99
}
