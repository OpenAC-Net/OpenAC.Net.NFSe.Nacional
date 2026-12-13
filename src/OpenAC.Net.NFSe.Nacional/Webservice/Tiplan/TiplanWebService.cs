// ***********************************************************************
// Assembly         : OpenAC.Net.NFSe.Nacional
// Author           : RGG
// Created          : 14-01-2026
//
// Last Modified By : RGG
// Last Modified On : 14-01-2026
// ***********************************************************************
// <copyright file="TiplanWebService.cs" company="OpenAC .Net">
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
// <summary></summary>
// ***********************************************************************

using OpenAC.Net.DFe.Core.Http;
using OpenAC.Net.Core.Logging;
using OpenAC.Net.NFSe.Nacional.Common;
using OpenAC.Net.NFSe.Nacional.Common.Model;
using OpenAC.Net.NFSe.Nacional.Common.Types;
using OpenAC.Net.NFSe.Nacional.Webservice.Nacional;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace OpenAC.Net.NFSe.Nacional.Webservice.Tiplan;

/// <summary>
/// Classe de serviço web para integração com a Tiplan.
/// </summary>
public class TiplanWebService : NacionalWebservice
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>
    /// Construtor da classe TiplanWebService.
    /// </summary>
    /// <param name="configuracaoNFSe"></param>
    /// <param name="serviceInfo"></param>
    public TiplanWebService(ConfiguracaoNFSe configuracaoNFSe, NFSeServiceInfo serviceInfo) :
        base(configuracaoNFSe, serviceInfo)
    {
    }

    /// <summary>Inicializa o provedor com um transporte HTTP fornecido pelo host.</summary>
    public TiplanWebService(ConfiguracaoNFSe configuracaoNFSe, NFSeServiceInfo serviceInfo,
        IDFeHttpTransport httpTransport) : base(configuracaoNFSe, serviceInfo, httpTransport)
    {
    }

    /// <summary>
    /// Envio da DPS para geração da NFS-e de forma assíncrona.
    /// </summary>
    /// <param name="dps"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    /// <param name="cancellationToken">Token para cancelar a operação assíncrona.</param>
    public override async Task<NFSeResponse<RespostaEnvioDps>> EnviarAsync(Dps dps,
        CancellationToken cancellationToken = default)
    {
        dps.Assinar(Configuracao);

        ValidarSchema(SchemaNFSe.DPS, dps.Xml, dps.Versao);

        var documento = dps.Informacoes.Prestador.CPF ?? dps.Informacoes.Prestador.CNPJ ??
            throw new InvalidOperationException("CPF ou CNPJ do prestador deve ser informado.");

        await GravarDpsEmDiscoAsync(dps.Xml, $"{dps.Informacoes.NumeroDps:000000}_dps.xml",
            documento, dps.Informacoes.DhEmissao.DateTime, cancellationToken: cancellationToken);

        var envio = new DpsEnvio { XmlDps = dps.Xml };
        var content = JsonContent.Create(envio);
        var strEnvio = await content.ReadAsStringAsync();

        this.Log().Debug($"Tiplan: [Enviar][Envio] - {strEnvio}");

        await GravarArquivoEmDiscoAsync(strEnvio, $"Enviar-{dps.Informacoes.NumeroDps:000000}-env.json", documento,
            cancellationToken);

        var url = ServiceInfo[Configuracao.WebServices.Ambiente, Configuracao.Geral.Versao][TipoUrl.Enviar] ??
                  throw new InvalidOperationException("URL de envio não encontrada na configuração do serviço.");
        using var httpResponse = await SendAsync(content, HttpMethod.Post, $"{url}/adn/dps/recepcao",
            cancellationToken: cancellationToken);

        var strResponse = await LerRespostaAsync(httpResponse, cancellationToken);

        this.Log().Debug($"Tiplan: [Enviar][Resposta] - {strResponse}");

        await GravarArquivoEmDiscoAsync(strResponse, $"Enviar-{dps.Informacoes.NumeroDps:000000}-resp.json", documento,
            cancellationToken);

        return NFSeResponse<RespostaEnvioDps>.Create(dps.Xml, strEnvio, strResponse, httpResponse.IsSuccessStatusCode,
            httpResponse.StatusCode, JsonOptions);
    }

    /// <summary>
    /// Envio de evento assincrono.
    /// </summary>
    /// <param name="evento"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    /// <param name="cancellationToken">Token para cancelar a operação assíncrona.</param>
    public override async Task<NFSeResponse<RespostaEnvioEvento>> EnviarEventoAsync(PedidoRegistroEvento evento,
        CancellationToken cancellationToken = default)
    {
        evento.Assinar(Configuracao);
        ValidarSchema(SchemaNFSe.Evento, evento.Xml, evento.Versao);

        var documento = evento.Informacoes.CPFAutor ?? evento.Informacoes.CNPJAutor ??
            throw new InvalidOperationException("CPF ou CNPJ do autor do evento deve ser informado.");

        await GravarDpsEmDiscoAsync(evento.Xml, $"{evento.Informacoes.ChNFSe}{evento.Informacoes.Evento}_evento.xml",
            documento, evento.Informacoes.DhEvento.DateTime, cancellationToken: cancellationToken);

        var envio = new EventoEnvio { XmlEvento = evento.Xml };
        var content = JsonContent.Create(envio);
        var strEnvio = await content.ReadAsStringAsync();

        this.Log().Debug($"Tiplan: [Evento][Envio] - {strEnvio}");

        await GravarArquivoEmDiscoAsync(strEnvio,
            $"Evento-{evento.Informacoes.ChNFSe}{evento.Informacoes.Evento}-env.json", documento, cancellationToken);

        var url = ServiceInfo[Configuracao.WebServices.Ambiente, Configuracao.Geral.Versao][TipoUrl.EnviarEvento] ??
                  throw new InvalidOperationException("URL de envio não encontrada na configuração do serviço.");
        using var httpResponse = await SendAsync(content, HttpMethod.Post, $"{url}/adn/dps/evento",
            cancellationToken: cancellationToken);

        var strResponse = await LerRespostaAsync(httpResponse, cancellationToken);

        this.Log().Debug($"Tiplan: [Evento][Resposta] - {strResponse}");

        await GravarArquivoEmDiscoAsync(strResponse,
            $"Evento-{evento.Informacoes.ChNFSe}{evento.Informacoes.Evento}-resp.json", documento, cancellationToken);

        return NFSeResponse<RespostaEnvioEvento>.Create(evento.Xml, strEnvio, strResponse,
            httpResponse.IsSuccessStatusCode, httpResponse.StatusCode, JsonOptions);
    }
}