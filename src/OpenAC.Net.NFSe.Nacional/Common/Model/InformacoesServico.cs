// ***********************************************************************
// Assembly         : OpenAC.Net.NFSe.Nacional
// Author           : RFTD
// Created          : 09-09-2023
//
// Last Modified By : RFTD
// Last Modified On : 09-09-2023
// ***********************************************************************
// <copyright file="ServicoNFSe.cs" company="OpenAC .Net">
//		        		   The MIT License (MIT)
//	     		    Copyright (c) 2014-2023 Grupo OpenAC.Net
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
// <summary></summary>
// ***********************************************************************

using OpenAC.Net.DFe.Core.Attributes;
using OpenAC.Net.DFe.Core.Collection;
using OpenAC.Net.DFe.Core.Serializer;

namespace OpenAC.Net.NFSe.Nacional.Common.Model;

/// <summary>
/// Representa as informações do serviço para a NFSe.
/// </summary>
public sealed partial class InformacoesServico : DFeParentItem<InformacoesServico, InfDps>
{
    /// <summary>
    /// Código de Tributação Nacional (cTribNac).
    /// </summary>
    [DFeElement(TipoCampo.StrNumberFill, "cTribNac", Min = 6, Max = 6, Ocorrencia = Ocorrencia.Obrigatoria, Ordem = 1)]
    public string CodTributacaoNacional { get; set; } = string.Empty;
    
    /// <summary>
    /// Código de Tributação do Município (cTribMun).
    /// </summary>
    [DFeElement(TipoCampo.Str, "cTribMun", Min = 3, Max = 3, Ocorrencia = Ocorrencia.NaoObrigatoria, Ordem = 2)]
    public string? CodTributacaoMunicipio { get; set; }

    /// <summary>
    /// Projeta <see cref="Descricao"/> na posição anterior a <c>cNBS</c> quando o layout anterior (1.00 ou Produção 1.01 antes de 07/12/2026) estiver ativo.
    /// </summary>
    [DFeElement(TipoCampo.Str, "xDescServ", Min = 1, Max = 2000, Ocorrencia = Ocorrencia.Obrigatoria, Ordem = 3)]
    internal string DescricaoLayoutAnterior
    {
        get => Descricao;
        set => Descricao = value;
    }
    
    /// <summary>
    /// Código NBS (cNBS).
    /// </summary>
    [DFeElement(TipoCampo.Str, "cNBS", Min = 9, Max = 9, Ocorrencia = Ocorrencia.NaoObrigatoria, Ordem = 4)]
    public string? CodNBS { get; set; }

    /// <summary>Atividade do Simples Nacional segundo a NT 009, inclusive para opção pendente.</summary>
    [DFeElement(TipoCampo.StrNumberFill, "cAtvSN", Min = 2, Max = 2, Ocorrencia = Ocorrencia.NaoObrigatoria, Ordem = 5)]
    public string? CodigoAtividadeSimples { get; set; }
    
    /// <summary>
    /// Código Interno do Contribuinte (cIntContrib).
    /// </summary>
    [DFeElement(TipoCampo.Str, "cIntContrib", Min = 1, Max = 20, Ocorrencia = Ocorrencia.NaoObrigatoria, Ordem = 6)]
    public string? CodInterno { get; set; }

    /// <summary>
    /// Descrição do serviço (xDescServ).
    /// </summary>
    [DFeElement(TipoCampo.Str, "xDescServ", Min = 1, Max = 2000, Ocorrencia = Ocorrencia.Obrigatoria, Ordem = 7)]
    public string Descricao { get; set; } = string.Empty;

    internal bool ShouldSerializeDescricaoLayoutAnterior() => !(Parent?.UsarLayoutNovo101 ?? false);

    internal bool ShouldSerializeDescricao() => Parent?.UsarLayoutNovo101 ?? false;
}
