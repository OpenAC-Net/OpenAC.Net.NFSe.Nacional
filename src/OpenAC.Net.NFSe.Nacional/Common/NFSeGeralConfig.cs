// ***********************************************************************
// Assembly         : OpenAC.Net.NFSe.Nacional
// Author           : RFTD
// Created          : 09-09-2023
//
// Last Modified By : RFTD
// Last Modified On : 09-09-2023
// ***********************************************************************
// <copyright file="NFSeGeralConfig.cs" company="OpenAC .Net">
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

using OpenAC.Net.DFe.Core.Common;
using OpenAC.Net.NFSe.Nacional.Common.Types;
using OpenAC.Net.NFSe.Nacional.Webservice;

namespace OpenAC.Net.NFSe.Nacional.Common;

/// <summary>
/// Representa a configuração geral para NFSe.
/// </summary>
public sealed class NFSeGeralConfig : DFeGeralConfigBase
{
    private readonly NFSeWebserviceConfig? webServices;
    private VersaoNFSe? versao;

    /// <summary>Inicializa uma configuração geral independente.</summary>
    public NFSeGeralConfig()
    {
    }

    internal NFSeGeralConfig(NFSeWebserviceConfig webServices)
    {
        this.webServices = webServices;
    }

    #region Properties

    /// <summary>
    /// Obtém ou define a versão da NFSe.
    /// </summary>
    /// <value>
    /// No provedor Nacional, o padrão é 1.01 em Produção e Homologação.
    /// Para usar 1.02, defina explicitamente <see cref="VersaoNFSe.Ve102"/>.
    /// Nos provedores municipais, o padrão é 1.00.
    /// </value>
    public VersaoNFSe Versao
    {
        get => versao ?? (webServices != null && webServices.Provedor != NFSeProvider.Nacional
            ? VersaoNFSe.Ve100
            : VersaoNFSe.Ve101);
        set => versao = value;
    }

    /// <summary>
    /// Define se deve assinar o xml ou se sera recebido assinado.
    /// </summary>
    public bool AssinarXml { get; set; } = true;

    #endregion Properties
}
