// <copyright file="RTCDescontoCondominio.cs" company="OpenAC .Net">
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

using OpenAC.Net.NFSe.Nacional.Common.Types;
using OpenAC.Net.DFe.Core.Attributes;
using OpenAC.Net.DFe.Core.Collection;
using OpenAC.Net.DFe.Core.Serializer;

namespace OpenAC.Net.NFSe.Nacional.Common.Model;

/// <summary>
/// Desconto concedido pelo condomínio (TCRTCDescontoCondominio).
/// </summary>
public sealed partial class RTCDescontoCondominio : DFeParentItem<RTCDescontoCondominio, InfDps>
{
    /// <summary>Tipo do desconto aplicado.</summary>
    [DFeElement(TipoCampo.Enum, "tpDesconto", Ocorrencia = Ocorrencia.Obrigatoria, Ordem = 1)]
    public RTCTpDesconto TipoDesconto { get; set; }

    /// <summary>Valor do desconto em reais.</summary>
    [DFeElement(TipoCampo.De2, "vDesconto", Min = 4, Max = 18, Ocorrencia = Ocorrencia.Obrigatoria, Ordem = 2)]
    public decimal ValorDesconto { get; set; }

    /// <summary>Descrição do tipo de desconto aplicado pelo condomínio.</summary>
    [DFeElement(TipoCampo.Str, "xTpDesconto", Min = 1, Max = 150, Ocorrencia = Ocorrencia.Obrigatoria, Ordem = 3)]
    public string DescricaoTipoDesconto { get; set; } = string.Empty;

    [DFeElement(TipoCampo.De2, "vDesconto", Min = 4, Max = 18, Ocorrencia = Ocorrencia.Obrigatoria, Ordem = 4)]
    internal decimal ValorDescontoV102
    {
        get => ValorDesconto;
        set => ValorDesconto = value;
    }

    internal bool ShouldSerializeValorDesconto() => !ShouldSerializeValorDescontoV102();

    internal bool ShouldSerializeValorDescontoV102() => Parent?.Parent?.Versao == VersaoNFSe.Ve102;
}
