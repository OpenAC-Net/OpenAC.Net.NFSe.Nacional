// <copyright file="RTCInfoCondominios.cs" company="OpenAC .Net">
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

using System;
using System.Collections.Generic;
using OpenAC.Net.DFe.Core.Attributes;
using OpenAC.Net.DFe.Core.Collection;
using OpenAC.Net.DFe.Core.Serializer;

namespace OpenAC.Net.NFSe.Nacional.Common.Model;

/// <summary>
/// Informações de operações condominiais (TCRTCInfoCondominios).
/// </summary>
public sealed partial class RTCInfoCondominios : DFeParentItem<RTCInfoCondominios, InfDps>
{
    /// <summary>Data de vencimento original dos valores condominiais.</summary>
    [DFeElement(TipoCampo.Dat, "dVencOrig", Ocorrencia = Ocorrencia.Obrigatoria, Ordem = 1)]
    public DateTime DataVencimentoOriginal { get; set; }

    /// <summary>Cobranças das taxas e demais valores condominiais.</summary>
    [DFeCollection("gCobranca", MinSize = 1, MaxSize = 20, Ocorrencia = Ocorrencia.Obrigatoria, Ordem = 2)]
    public List<RTCCobrancaCondominio> Cobrancas { get; set; } = new();

    /// <summary>Descontos concedidos nas cobranças condominiais.</summary>
    [DFeIgnore]
    public List<RTCDescontoCondominio> Descontos { get; set; } = new();

    [DFeCollection("gDesconto", MinSize = 0, MaxSize = 10, Ocorrencia = Ocorrencia.NaoObrigatoria, Ordem = 3)]
    internal List<RTCDescontoCondominio> DescontosXml
    {
        get
        {
            foreach (var desconto in Descontos)
                desconto.Parent = Parent;

            return Descontos;
        }
        set => Descontos = value;
    }
}
