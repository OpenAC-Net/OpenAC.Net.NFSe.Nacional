// ***********************************************************************
// Assembly         : OpenAC.Net.NFSe.Nacional
// Author           : RFTD
// Created          : 09-09-2023
//
// Last Modified By : RFTD
// Last Modified On : 09-09-2023
// ***********************************************************************
// <copyright file="RegimeTributario.cs" company="OpenAC .Net">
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
using OpenAC.Net.DFe.Core.Serializer;
using OpenAC.Net.NFSe.Nacional.Common.Types;

namespace OpenAC.Net.NFSe.Nacional.Common.Model;

/// <summary>
/// Representa o regime tributário de um prestador de serviço.
/// </summary>
public sealed partial class RegimeTributario
{
    #region Properties

    /// <summary>
    /// Indica se o prestador é optante pelo Simples Nacional.
    /// </summary>
    [DFeElement(TipoCampo.Enum, "opSimpNac", Ocorrencia = Ocorrencia.Obrigatoria)]
    public OptanteSimplesNacional OptanteSimplesNacional { get; set; } = OptanteSimplesNacional.NaoOptante;

    /// <summary>
    /// Regime de apuração do Simples Nacional, se aplicável.
    /// </summary>
    [DFeElement(TipoCampo.Enum, "regApTribSN", Ocorrencia = Ocorrencia.NaoObrigatoria)]
    public RegimeApuracao? RegimeApuracao { get; set; }

    /// <summary>Apuração do IBS e da CBS para optante do Simples ou com opção pendente, conforme a NT 009.</summary>
    [DFeElement(TipoCampo.Int, "regApIBSCBSSN", Min = 1, Max = 1, Ocorrencia = Ocorrencia.NaoObrigatoria)]
    public int? RegimeApuracaoIBSCBSSN { get; set; }

    /// <summary>
    /// Regime especial tributário do prestador.
    /// </summary>
    [DFeElement(TipoCampo.Enum, "regEspTrib", Ocorrencia = Ocorrencia.Obrigatoria)]
    public RegimeEspecial RegimeEspecial { get; set; } = RegimeEspecial.Nenhum;

    #endregion Properties
}
