// <copyright file="RTCTpDesconto.cs" company="OpenAC .Net">
//       The MIT License (MIT)
//  Copyright (c) 2014-2026 Grupo OpenAC.Net
// </copyright>
// ***********************************************************************

using OpenAC.Net.DFe.Core.Attributes;

namespace OpenAC.Net.NFSe.Nacional.Common.Types;

/// <summary>Tipo do desconto condominial (TSRTCTpDesconto).</summary>
public enum RTCTpDesconto
{
    /// <summary>Desconto incondicionado.</summary>
    [DFeEnum("1")]
    Incondicionado = 1,

    /// <summary>Desconto condicionado.</summary>
    [DFeEnum("2")]
    Condicionado = 2
}
