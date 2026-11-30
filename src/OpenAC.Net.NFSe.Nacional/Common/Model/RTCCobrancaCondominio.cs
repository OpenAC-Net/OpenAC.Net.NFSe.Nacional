// <copyright file="RTCCobrancaCondominio.cs" company="OpenAC .Net">
//		        		   The MIT License (MIT)
//	     		    Copyright (c) 2014-2026 Grupo OpenAC.Net
//
//	 Permission is hereby granted, free of charge, to any person obtaining
// a copy of this software and associated documentation files (the "Software"),
// to deal in the Software without restriction, including without limitation
// the rights to use, copy, modify, merge, publish, distribute, sublicense,
// and/or sell copies of the Software, and to permit persons to whom the
// Software is furnished to do so, subject to the following conditions:
//	 The above copyright notice and this permission notice shall be
// included in all copies or substantial portions of the Software.
//	 THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
// MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.
// IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM,
// DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE,
// ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
// DEALINGS IN THE SOFTWARE.
// </copyright>

using System.Collections.Generic;
using OpenAC.Net.NFSe.Nacional.Common.Types;
using OpenAC.Net.DFe.Core.Attributes;
using OpenAC.Net.DFe.Core.Serializer;

namespace OpenAC.Net.NFSe.Nacional.Common.Model;

/// <summary>
/// Cobrança de taxas e demais valores condominiais (TCRTCCobrancaCondominio).
/// </summary>
public sealed partial class RTCCobrancaCondominio
{
    /// <summary>Tipo da cobrança condominial.</summary>
    [DFeElement(TipoCampo.Enum, "tpCobranca", Ocorrencia = Ocorrencia.Obrigatoria, Ordem = 1)]
    public RTCTpCobranca TipoCobranca { get; set; }

    /// <summary>Descrição informada quando o tipo é outra cobrança (99).</summary>
    [DFeElement(TipoCampo.Str, "xTpCobranca", Min = 1, Max = 150, Ocorrencia = Ocorrencia.NaoObrigatoria, Ordem = 2)]
    public string? DescricaoTipoCobranca { get; set; }

    /// <summary>Valor da cobrança em reais. Corresponde à soma dos valores dos detalhamentos quando informados.</summary>
    [DFeElement(TipoCampo.De2, "vCobranca", Min = 4, Max = 18, Ocorrencia = Ocorrencia.Obrigatoria, Ordem = 3)]
    public decimal ValorCobranca { get; set; }

    /// <summary>Detalhamentos da cobrança condominial.</summary>
    [DFeCollection("gDetCobranca", MinSize = 0, MaxSize = 20, Ocorrencia = Ocorrencia.NaoObrigatoria, Ordem = 4)]
    public List<RTCDetalhamentoCobrancaCondominio> Detalhamentos { get; set; } = new();
}
