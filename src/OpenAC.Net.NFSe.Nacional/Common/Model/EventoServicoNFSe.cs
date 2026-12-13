// ***********************************************************************
// Assembly         : OpenAC.Net.NFSe.Nacional
// Author           : RFTD
// Created          : 09-09-2023
//
// Last Modified By : RFTD
// Last Modified On : 09-09-2023
// ***********************************************************************
// <copyright file="EventoServicoNFSe.cs" company="OpenAC .Net">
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

using System;
using OpenAC.Net.Core.Extensions;
using OpenAC.Net.DFe.Core.Attributes;
using OpenAC.Net.DFe.Core.Serializer;
using OpenAC.Net.DFe.Core.Collection;

namespace OpenAC.Net.NFSe.Nacional.Common.Model;

/// <summary>
/// Representa um evento de serviço para NFSe.
/// </summary>
public sealed partial class EventoServicoNFSe : DFeParentItem<EventoServicoNFSe, InfDps>
{
    #region Properties

    /// <summary>
    /// Descrição do evento.
    /// </summary>
    [DFeElement(TipoCampo.Str, "xNome", Min = 1, Max = 255, Ocorrencia = Ocorrencia.Obrigatoria)]
    public string Descricao { get; set; } = string.Empty;
    
    /// <summary>
    /// Data de início do evento.
    /// </summary>
    [DFeElement(TipoCampo.Dat, "dtIni", Min = 1, Max = 255, Ocorrencia = Ocorrencia.Obrigatoria)]
    public DateTime DataInicio { get; set; } = DateTime.Today;
    
    /// <summary>
    /// Data de término do evento.
    /// </summary>
    [DFeElement(TipoCampo.Dat, "dtFim", Min = 1, Max = 255, Ocorrencia = Ocorrencia.Obrigatoria)]
    public DateTime DataFim { get; set; } = DateTime.Today;
    
    /// <summary>
    /// Código IBGE do município do evento para os subitens 12.13 e 17.10.
    /// </summary>
    [DFeElement(TipoCampo.StrNumber, "cMun", Min = 7, Max = 7, Ocorrencia = Ocorrencia.NaoObrigatoria)]
    public string? CodigoMunicipio { get; set; }

    /// <summary>
    /// Identificador do evento.
    /// </summary>
    [DFeElement(TipoCampo.Str, "idAtvEvt", Min = 1, Max = 30, Ocorrencia = Ocorrencia.NaoObrigatoria)]
    public string IdEvento { get; set; } = string.Empty;

    /// <summary>
    /// Endereço relacionado ao evento.
    /// </summary>
    [DFeElement("end", Ocorrencia = Ocorrencia.NaoObrigatoria)]
    public EnderecoSimplesNFSe? Endereco { get; set; }

    #endregion Properties
    
    #region Methods

    /// <summary>
    /// Indica se a propriedade IdEvento deve ser serializada.
    /// </summary>
    public bool ShouldSerializeIdEvento() => Endereco == null;
    
    /// <summary>
    /// Indica se a propriedade Endereco deve ser serializada.
    /// </summary>
    public bool ShouldSerializeEndereco() => IdEvento.IsEmpty();

    internal bool ShouldSerializeCodigoMunicipio() => Parent?.UsarLeiauteNacionalNt009 ?? true;
    
    #endregion Methods
}